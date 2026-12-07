using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EncompassRest.Tests
{
    [TestClass]
    public class HttpPipelineTests
    {
        [TestMethod]
        public void AddEncompassRest_InvalidOptions_FailOnResolve()
        {
            var services = new ServiceCollection();
            services.AddEncompassRest(options =>
            {
                options.ApiClientSecret = "secret";
                options.InstanceId = "BE11111111";
            });
            using (var provider = services.BuildServiceProvider())
            {
                var exception = Assert.ThrowsExactly<OptionsValidationException>(() => provider.GetRequiredService<IOptions<EncompassRestOptions>>().Value);
                StringAssert.Contains(exception.Message, "ApiClientId");
            }
        }

        [TestMethod]
        public void AddEncompassRest_SecondRegistration_Throws()
        {
            var services = new ServiceCollection();
            services.AddEncompassRest(ValidOptions);
            var exception = Assert.ThrowsExactly<InvalidOperationException>(() => services.AddEncompassRest(ValidOptions));
            StringAssert.Contains(exception.Message, "already been called");
        }

        [TestMethod]
        public void ResolvingClient_DoesNotCallEncompass()
        {
            var sent = 0;
            using (var provider = BuildProvider(() => Interlocked.Increment(ref sent)))
            {
                var client = provider.GetRequiredService<IEncompassRestClient>();
                Assert.IsNotNull(client);
                Assert.AreEqual(0, sent);
            }
        }

        [TestMethod]
        public async Task GetClientAsync_RetrievesTokenOnce()
        {
            var tokenSends = 0;
            var apiSends = 0;
            using (var provider = BuildProvider(
                () => Interlocked.Increment(ref apiSends),
                () =>
                {
                    Interlocked.Increment(ref tokenSends);
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{\"access_token\":\"issued-token\"}")
                    };
                }))
            {
                var client = await provider.GetRequiredService<IEncompassRestClientProvider>().GetClientAsync();
                Assert.AreEqual("issued-token", client.AccessToken.Token);
                Assert.AreEqual(1, tokenSends);
                Assert.AreEqual(0, apiSends);
            }
        }

        [TestMethod]
        public async Task Handler_Concurrent401_RefreshesOnceAndRetries()
        {
            var refreshCount = 0;
            var session = new EncompassRestSession
            {
                Token = "stale",
                RefreshAsync = async cancellationToken =>
                {
                    await Task.Delay(40, cancellationToken).ConfigureAwait(false);
                    return "token-" + Interlocked.Increment(ref refreshCount);
                }
            };
            var logger = new ListLogger();
            var handler = new EncompassRestDelegatingHandler(session, logger)
            {
                InnerHandler = new UnauthorizedThenOkHandler()
            };
            using (var invoker = new HttpMessageInvoker(handler))
            {
                var first = invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "https://example.test/encompass/v1/loans/1?token=stale"), CancellationToken.None);
                var second = invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "https://example.test/encompass/v1/loans/2"), CancellationToken.None);
                var responses = await Task.WhenAll(first, second);
                Assert.AreEqual(HttpStatusCode.OK, responses[0].StatusCode);
                Assert.AreEqual(HttpStatusCode.OK, responses[1].StatusCode);
            }

            Assert.AreEqual(1, refreshCount);
            Assert.AreEqual("token-1", session.Token);
            Assert.IsTrue(logger.Messages.Count > 0);
            foreach (var message in logger.Messages)
            {
                Assert.IsFalse(message.Contains("stale"));
                Assert.IsFalse(message.Contains("token-1"));
            }
        }

        [TestMethod]
        public async Task Handler_GatewayTimeout_RetriesIdempotentMethodsOnly()
        {
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { TimeoutRetryCount = 2 });
            var session = new EncompassRestSession
            {
                Token = "token",
                Client = client,
                RefreshAsync = _ => Task.FromResult("token")
            };
            var getCalls = 0;
            var postCalls = 0;
            using (var getInvoker = new HttpMessageInvoker(new EncompassRestDelegatingHandler(session, new ListLogger())
            {
                InnerHandler = new StatusHandler(HttpStatusCode.GatewayTimeout, () => Interlocked.Increment(ref getCalls))
            }))
            using (var postInvoker = new HttpMessageInvoker(new EncompassRestDelegatingHandler(session, new ListLogger())
            {
                InnerHandler = new StatusHandler(HttpStatusCode.GatewayTimeout, () => Interlocked.Increment(ref postCalls))
            }))
            {
                var getResponse = await getInvoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "https://example.test/a"), CancellationToken.None);
                var postResponse = await postInvoker.SendAsync(new HttpRequestMessage(HttpMethod.Post, "https://example.test/a")
                {
                    Content = new StringContent("{\"a\":1}")
                }, CancellationToken.None);
                Assert.AreEqual(HttpStatusCode.GatewayTimeout, getResponse.StatusCode);
                Assert.AreEqual(HttpStatusCode.GatewayTimeout, postResponse.StatusCode);
            }

            Assert.AreEqual(3, getCalls);
            Assert.AreEqual(1, postCalls);
        }

        [TestMethod]
        public async Task Handler_UnauthorizedPost_ResendsBufferedBody()
        {
            var session = new EncompassRestSession
            {
                Token = "stale",
                RefreshAsync = _ => Task.FromResult("fresh")
            };
            var bodies = new List<string>();
            var handler = new EncompassRestDelegatingHandler(session, new ListLogger())
            {
                InnerHandler = new BodyCaptureHandler(bodies)
            };
            using (var invoker = new HttpMessageInvoker(handler))
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "https://example.test/encompass/v3/loans")
                {
                    Content = new StreamContent(new OneShotStream(System.Text.Encoding.UTF8.GetBytes("{\"loanFolder\":\"My Pipeline\"}")))
                };
                request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                var response = await invoker.SendAsync(request, CancellationToken.None);
                Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            }

            Assert.AreEqual(2, bodies.Count);
            Assert.AreEqual("{\"loanFolder\":\"My Pipeline\"}", bodies[0]);
            Assert.AreEqual(bodies[0], bodies[1]);
        }

        private static void ValidOptions(EncompassRestOptions options)
        {
            options.ApiClientId = "id";
            options.ApiClientSecret = "secret";
            options.InstanceId = "BE11111111";
            options.UserId = "user";
            options.Password = "password";
        }

        private static ServiceProvider BuildProvider(Action onApiSend, Func<HttpResponseMessage> onTokenSend = null)
        {
            var services = new ServiceCollection();
            services.AddEncompassRest(ValidOptions)
                .ConfigurePrimaryHttpMessageHandler(() => new CallbackHandler(_ =>
                {
                    onApiSend();
                    return new HttpResponseMessage(HttpStatusCode.OK);
                }));
            services.AddHttpClient(EncompassRestOptions.TokenHttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => new CallbackHandler(_ =>
                {
                    if (onTokenSend != null)
                    {
                        return onTokenSend();
                    }
                    onApiSend();
                    return new HttpResponseMessage(HttpStatusCode.OK);
                }));
            return services.BuildServiceProvider();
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

        private sealed class StatusHandler : HttpMessageHandler
        {
            private readonly HttpStatusCode _statusCode;
            private readonly Action _onSend;

            public StatusHandler(HttpStatusCode statusCode, Action onSend)
            {
                _statusCode = statusCode;
                _onSend = onSend;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                _onSend();
                return Task.FromResult(new HttpResponseMessage(_statusCode));
            }
        }

        private sealed class UnauthorizedThenOkHandler : HttpMessageHandler
        {
            private int _unauthorizedArrivals;
            private readonly TaskCompletionSource<bool> _bothArrived = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                if (request.Headers.Authorization?.Parameter == "stale")
                {
                    if (Interlocked.Increment(ref _unauthorizedArrivals) >= 2)
                    {
                        _bothArrived.TrySetResult(true);
                    }
                    await _bothArrived.Task.ConfigureAwait(false);
                    return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                }
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        }

        private sealed class BodyCaptureHandler : HttpMessageHandler
        {
            private readonly List<string> _bodies;
            private int _calls;

            public BodyCaptureHandler(List<string> bodies)
            {
                _bodies = bodies;
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                _bodies.Add(request.Content == null ? null : await request.Content.ReadAsStringAsync().ConfigureAwait(false));
                var call = Interlocked.Increment(ref _calls);
                return new HttpResponseMessage(call == 1 ? HttpStatusCode.Unauthorized : HttpStatusCode.Created);
            }
        }

        private sealed class OneShotStream : Stream
        {
            private readonly byte[] _data;
            private int _position;

            public OneShotStream(byte[] data)
            {
                _data = data;
            }

            public override bool CanRead => true;

            public override bool CanSeek => false;

            public override bool CanWrite => false;

            public override long Length => throw new NotSupportedException();

            public override long Position
            {
                get => throw new NotSupportedException();
                set => throw new NotSupportedException();
            }

            public override void Flush()
            {
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                var remaining = _data.Length - _position;
                if (remaining <= 0)
                {
                    return 0;
                }
                var n = Math.Min(count, remaining);
                Buffer.BlockCopy(_data, _position, buffer, offset, n);
                _position += n;
                return n;
            }

            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

            public override void SetLength(long value) => throw new NotSupportedException();

            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        }
    }
}
