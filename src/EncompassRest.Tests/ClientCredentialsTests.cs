using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EncompassRest.Tests
{
    [TestClass]
    public class ClientCredentialsTests
    {
        private const string ClientId = "client-id";
        private const string ClientSecret = "client-secret-value";
        private const string InstanceId = "BE1111234";

        [TestMethod]
        public void AddEncompassRest_BindsClientCredentialsFromConfiguration()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["EncompassRest:ApiClientId"] = ClientId,
                    ["EncompassRest:ApiClientSecret"] = ClientSecret,
                    ["EncompassRest:InstanceId"] = InstanceId,
                    ["EncompassRest:AuthenticationFlow"] = "ClientCredentials",
                    ["EncompassRest:ClientCredentialsScope"] = "lp"
                })
                .Build();
            var services = new ServiceCollection();
            services.AddEncompassRest(configuration.GetSection(EncompassRestOptions.DefaultSectionName));
            using (var provider = services.BuildServiceProvider())
            {
                var options = provider.GetRequiredService<IOptions<EncompassRestOptions>>().Value;
                Assert.AreEqual(EncompassAuthenticationFlow.ClientCredentials, options.AuthenticationFlow);
                Assert.AreEqual("lp", options.ClientCredentialsScope);
                Assert.AreEqual(InstanceId, options.InstanceId);
                options.Validate();
            }
        }

        [TestMethod]
        public void AddEncompassRest_PasswordConfiguration_StaysOnPasswordGrant()
        {
            var services = new ServiceCollection();
            services.AddEncompassRest(options =>
            {
                options.ApiClientId = ClientId;
                options.ApiClientSecret = ClientSecret;
                options.InstanceId = InstanceId;
                options.UserId = "user";
                options.Password = "password";
            });
            using (var provider = services.BuildServiceProvider())
            {
                var options = provider.GetRequiredService<IOptions<EncompassRestOptions>>().Value;
                Assert.IsNull(options.AuthenticationFlow);
                Assert.AreEqual(EncompassAuthenticationFlow.ResourceOwnerPassword, options.ResolveAuthenticationFlow());
            }
        }

        [TestMethod]
        public void ClientCredentials_MissingInstanceId_FailsValidation()
        {
            var services = new ServiceCollection();
            services.AddEncompassRest(options =>
            {
                options.ApiClientId = ClientId;
                options.ApiClientSecret = ClientSecret;
                options.AuthenticationFlow = EncompassAuthenticationFlow.ClientCredentials;
            });
            using (var provider = services.BuildServiceProvider())
            {
                var exception = Assert.ThrowsExactly<OptionsValidationException>(() => provider.GetRequiredService<IOptions<EncompassRestOptions>>().Value);
                StringAssert.Contains(exception.Message, "InstanceId");
            }
        }

        [TestMethod]
        public void ClientCredentials_MissingScope_FailsValidation()
        {
            var services = new ServiceCollection();
            services.AddEncompassRest(options =>
            {
                options.ApiClientId = ClientId;
                options.ApiClientSecret = ClientSecret;
                options.InstanceId = InstanceId;
                options.AuthenticationFlow = EncompassAuthenticationFlow.ClientCredentials;
                options.ClientCredentialsScope = " ";
            });
            using (var provider = services.BuildServiceProvider())
            {
                var exception = Assert.ThrowsExactly<OptionsValidationException>(() => provider.GetRequiredService<IOptions<EncompassRestOptions>>().Value);
                StringAssert.Contains(exception.Message, "ClientCredentialsScope");
            }
        }

        [TestMethod]
        public async Task ClientCredentials_TokenRequest_UsesDocumentedForm()
        {
            var token = new TokenLog();
            using (var provider = BuildClientCredentials(token, _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") }, null))
            {
                var client = await provider.GetRequiredService<IEncompassRestClientProvider>().GetClientAsync();
                Assert.AreEqual("token-1", client.AccessToken.Token);
            }

            Assert.AreEqual(1, token.Bodies.Count);
            AssertForm(token.Bodies[0]);
            StringAssert.StartsWith(token.Authorizations[0], "Basic ");
            Assert.IsFalse(token.Authorizations[0].IndexOf(ClientSecret, StringComparison.Ordinal) >= 0);
        }

        [TestMethod]
        public async Task ClientCredentials_Concurrent401_AcquiresOneReplacementToken()
        {
            var token = new TokenLog();
            var logs = new ListLogger();
            using (var provider = BuildClientCredentials(token, request =>
            {
                var bearer = request.Headers.Authorization?.Parameter;
                if (bearer == "token-1")
                {
                    return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                }
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };
            }, logs))
            {
                var client = await provider.GetRequiredService<IEncompassRestClientProvider>().GetClientAsync();
                var first = client.LoansV3.GetLoanRawAsync("loan-a");
                var second = client.LoansV3.GetLoanRawAsync("loan-b");
                await Task.WhenAll(first, second);
            }

            Assert.AreEqual(2, token.Bodies.Count);
            AssertForm(token.Bodies[0]);
            AssertForm(token.Bodies[1]);
            foreach (var body in token.Bodies)
            {
                Assert.IsFalse(body.IndexOf("refresh_token", StringComparison.OrdinalIgnoreCase) >= 0);
            }
            Assert.IsTrue(logs.Messages.Count > 0);
            foreach (var message in logs.Messages)
            {
                Assert.IsFalse(message.Contains(ClientSecret));
                Assert.IsFalse(message.Contains("token-1"));
                Assert.IsFalse(message.Contains("token-2"));
            }
        }

        private static void AssertForm(string body)
        {
            var fields = ParseForm(body);
            Assert.AreEqual("client_credentials", fields["grant_type"]);
            Assert.AreEqual(InstanceId, fields["instance_id"]);
            Assert.AreEqual("lp", fields["scope"]);
            Assert.IsFalse(fields.ContainsKey("refresh_token"));
            Assert.IsFalse(fields.ContainsKey("password"));
            Assert.IsFalse(fields.ContainsKey("client_secret"));
        }

        private static Dictionary<string, string> ParseForm(string body)
        {
            var fields = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var pair in body.Split('&'))
            {
                var parts = pair.Split(new[] { '=' }, 2);
                fields[Uri.UnescapeDataString(parts[0])] = parts.Length == 2 ? Uri.UnescapeDataString(parts[1].Replace("+", " ")) : string.Empty;
            }
            return fields;
        }

        private static ServiceProvider BuildClientCredentials(TokenLog token, Func<HttpRequestMessage, HttpResponseMessage> api, ILogger<EncompassRestDelegatingHandler> logger)
        {
            var services = new ServiceCollection();
            if (logger != null)
            {
                services.AddSingleton(logger);
            }
            var apiRespond = api;
            services.AddEncompassRest(options =>
            {
                options.ApiClientId = ClientId;
                options.ApiClientSecret = ClientSecret;
                options.InstanceId = InstanceId;
                options.AuthenticationFlow = EncompassAuthenticationFlow.ClientCredentials;
                options.ClientCredentialsScope = "lp";
                options.BaseAddress = "https://example.test/";
            }).ConfigurePrimaryHttpMessageHandler(() => new CallbackHandler(apiRespond));
            services.AddHttpClient(EncompassRestOptions.TokenHttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => token);
            return services.BuildServiceProvider();
        }

        private sealed class TokenLog : HttpMessageHandler
        {
            private int _calls;

            public List<string> Bodies { get; } = new List<string>();

            public List<string> Authorizations { get; } = new List<string>();

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var call = Interlocked.Increment(ref _calls);
                Bodies.Add(request.Content == null ? string.Empty : await request.Content.ReadAsStringAsync().ConfigureAwait(false));
                Authorizations.Add(request.Headers.Authorization == null ? string.Empty : request.Headers.Authorization.ToString());
                if (call > 1)
                {
                    await Task.Delay(40, cancellationToken).ConfigureAwait(false);
                }
                var token = call == 1 ? "token-1" : "token-2";
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"access_token\":\"" + token + "\"}")
                };
            }
        }

        private sealed class ListLogger : ILogger<EncompassRestDelegatingHandler>
        {
            public List<string> Messages { get; } = new List<string>();

            public IDisposable BeginScope<TState>(TState state) => NullScope.Instance;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                Messages.Add(formatter(state, exception));
            }

            private sealed class NullScope : IDisposable
            {
                public static readonly NullScope Instance = new NullScope();

                public void Dispose()
                {
                }
            }
        }

        private sealed class CallbackHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;

            public CallbackHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
            {
                _respond = respond;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(_respond(request));
        }
    }
}
