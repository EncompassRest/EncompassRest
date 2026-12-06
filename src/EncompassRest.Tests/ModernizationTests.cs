using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Company.Users;
using EncompassRest.Contacts;
using EncompassRest.DependencyInjection;
using EncompassRest.Loans;
using EncompassRest.Loans.Enums;
using EncompassRest.LoanPipeline;
using EncompassRest.Schema;
using EncompassRest.Utilities;
using EncompassRest.Webhook;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace EncompassRest.Tests
{
    [TestClass]
    public class ModernizationTests
    {
        [TestMethod]
        public void AddEncompassRest_BindsOptionsAndRegistersClients()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["EncompassRest:ApiClientId"] = "client-id",
                    ["EncompassRest:ApiClientSecret"] = "client-secret",
                    ["EncompassRest:InstanceId"] = "BE11111111",
                    ["EncompassRest:UserId"] = "user",
                    ["EncompassRest:Password"] = "password",
                    ["EncompassRest:Timeout"] = "00:00:30",
                    ["EncompassRest:TimeoutRetryCount"] = "2"
                })
                .Build();

            var services = new ServiceCollection();
            services.AddEncompassRest(configuration.GetSection(EncompassRestOptions.DefaultSectionName));
            using (var provider = services.BuildServiceProvider())
            {
                var options = provider.GetRequiredService<IOptions<EncompassRestOptions>>().Value;
                Assert.AreEqual("client-id", options.ApiClientId);
                Assert.AreEqual("BE11111111", options.InstanceId);
                Assert.AreEqual(TimeSpan.FromSeconds(30), options.Timeout);
                Assert.AreEqual(2, options.TimeoutRetryCount);
                Assert.AreEqual(EncompassAuthenticationFlow.ResourceOwnerPassword, options.ResolveAuthenticationFlow());

                Assert.IsNotNull(provider.GetRequiredService<IEncompassRestClientFactory>());
                Assert.IsNotNull(provider.GetRequiredService<IEncompassRestClientProvider>());
                Assert.IsInstanceOfType(provider.GetRequiredService<IEncompassRestClient>(), typeof(IEncompassRestClient));

                var httpClient = provider.GetRequiredService<IHttpClientFactory>().CreateClient(EncompassRestOptions.HttpClientName);
                Assert.AreEqual("https://api.elliemae.com/", httpClient.BaseAddress.AbsoluteUri);
                Assert.AreEqual(TimeSpan.FromSeconds(30), httpClient.Timeout);
            }
        }

        [TestMethod]
        public void AddEncompassRest_ActionConfiguresClientCredentials()
        {
            var services = new ServiceCollection();
            services.AddEncompassRest(options =>
            {
                options.ApiClientId = "id";
                options.ApiClientSecret = "secret";
                options.InstanceId = "BE11111111";
                options.AuthenticationFlow = EncompassAuthenticationFlow.ClientCredentials;
                options.ClientCredentialsScope = "lp";
            });
            using (var provider = services.BuildServiceProvider())
            {
                var options = provider.GetRequiredService<IOptions<EncompassRestOptions>>().Value;
                Assert.AreEqual(EncompassAuthenticationFlow.ClientCredentials, options.ResolveAuthenticationFlow());
                options.Validate();
            }
        }

        [TestMethod]
        public async Task LoansV3_GetEnhancedConditions_UsesV3Route()
        {
            HttpRequestMessage request = null;
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test/" });
            client.AccessToken.Token = "token";
            client.SetPrimaryHandler(new RecordingHandler(message =>
            {
                request = message;
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("[]")
                };
            }));

            var json = await client.LoansV3.GetLoanApis("loan-1").EnhancedConditions.GetConditionsRawAsync();

            Assert.AreEqual("[]", json);
            Assert.AreEqual(HttpMethod.Get, request.Method);
            Assert.AreEqual("https://example.test/encompass/v3/loans/loan-1/conditions", request.RequestUri.GetLeftPart(UriPartial.Path));
            Assert.AreEqual("Bearer", request.Headers.Authorization.Scheme);
            Assert.AreEqual("token", request.Headers.Authorization.Parameter);
        }

        [TestMethod]
        public async Task LoansV3_FieldWriter_PostsFieldWriterRoute()
        {
            HttpRequestMessage request = null;
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test/" });
            client.AccessToken.Token = "token";
            client.SetPrimaryHandler(new RecordingHandler(message =>
            {
                request = message;
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }));

            await client.LoansV3.GetLoanApis("loan-9").FieldWriter.UpdateFieldsAsync(new[]
            {
                new EncompassRest.Loans.V3.FieldWriterItem { Id = "4000", Value = "Alice" }
            }, "lock-1");

            Assert.AreEqual(HttpMethod.Post, request.Method);
            Assert.AreEqual("https://example.test/encompass/v3/loans/loan-9/fieldWriter", request.RequestUri.GetLeftPart(UriPartial.Path));
            Assert.IsTrue(request.RequestUri.Query.Contains("lockId=lock-1"));
        }

        [TestMethod]
        public void ModelPath_AcceptsWildcardBrackets()
        {
            var path = LoanFieldDescriptors.CreateModelPath("Loan.CurrentApplication.Assets[%].HolderName");
            Assert.IsNotNull(path);
            Assert.AreEqual("Loan.CurrentApplication.Assets[%].HolderName", path.ToString());
        }

        [TestMethod]
        public void ElliUcdFields_ReadObjectOrString()
        {
            var detail = JsonHelper.FromJson<ElliUCDDetail>("{\"leFields\":{\"borrower\":1},\"cdFields\":\"plain\"}");
            Assert.AreEqual("plain", detail.cdFields);
            var fields = JObject.Parse(detail.leFields);
            Assert.AreEqual(1, (int)fields["borrower"]);
        }

        [TestMethod]
        public void WebhookEventTime_OmitsFractionalSeconds()
        {
            var utc = new DateTime(2021, 3, 8, 16, 12, 55, 808, DateTimeKind.Utc);
            Assert.AreEqual("2021-03-08T16:12:55Z", WebhookEventOptions.FormatTime(utc));
        }

        [TestMethod]
        public void PipelineParameters_SerializeIncludeArchivedLoans()
        {
            var parameters = new PipelineParameters(new[] { "11111111-1111-1111-1111-111111111111" }, includeArchivedLoans: true);
            var json = JsonHelper.ToJson(parameters);
            Assert.IsTrue(json.Contains("\"includeArchivedLoans\":true"));
        }

        [TestMethod]
        public void BusinessContactCategory_AcceptsEnumAndCustomId()
        {
            var contact = new BusinessContact("Ada", "ada@example.com")
            {
                CategoryId = BusinessContactCategory.Appraiser
            };
            var json = JsonHelper.ToJson(contact);
            Assert.IsTrue(json.Contains("\"categoryId\":0"));

            var custom = JsonHelper.FromJson<BusinessContact>("{\"firstName\":\"Ada\",\"personalEmail\":\"ada@example.com\",\"categoryId\":\"42\"}");
            Assert.AreEqual("42", custom.CategoryId.Value);
            Assert.IsNull(custom.CategoryId.EnumValue);
        }

        [TestMethod]
        public void LoanAssociateType_GroupReplacesUserGroup()
        {
#pragma warning disable CS0618
            Assert.AreEqual(LoanAssociateType.Group, LoanAssociateType.UserGroup);
#pragma warning restore CS0618
            Assert.AreEqual("Group", LoanAssociateType.Group.ToString());
        }

        [TestMethod]
        public void UserLicenseDetail_ReadsAddedProperties()
        {
            var license = JsonHelper.FromJson<UserLicenseDetail>("{\"state\":\"CA\",\"enabled\":true,\"license\":\"123\",\"startDate\":\"2020-01-02\",\"licenseStatus\":\"Active\",\"statusDate\":\"2020-02-03\",\"lastCheckedDate\":\"2020-03-04\"}");
            Assert.AreEqual(new DateTime(2020, 1, 2), license.StartDate);
            Assert.AreEqual("Active", license.LicenseStatus);
            Assert.AreEqual(new DateTime(2020, 2, 3), license.StatusDate);
            Assert.AreEqual(new DateTime(2020, 3, 4), license.LastCheckedDate);
        }

        [TestMethod]
        public void CustomStringField_IgnoresEchoedDateValue()
        {
            var loan = new Loan(new EncompassRestClient(new ClientParameters("id", "secret")));
            var descriptor = new NonStandardFieldDescriptor("CUST01FV", LoanFieldDescriptors.CreateModelPath("Loan.CustomFields"), "Loan.CustomFields", "Custom", LoanFieldFormat.STRING, null, false);
            var field = new CustomLoanField(descriptor, loan);
            var custom = new CustomField
            {
                Id = "CUST01FV",
                FieldName = "CUST01FV",
                StringValue = "2020-01-01",
                DateValue = new DateTime(2020, 1, 1)
            };
            custom.Dirty = false;
            loan.CustomFields.Add(custom);

            Assert.AreEqual("2020-01-01", field.Value);
            BusinessContactCategory? category = new BusinessContact("Ada", "ada@example.com") { CategoryId = BusinessContactCategory.Appraiser }.CategoryId;
            Assert.AreEqual(BusinessContactCategory.Appraiser, category);

            field.Value = "2024-05-06";
            Assert.AreEqual("2024-05-06", custom.StringValue);
            Assert.IsTrue(custom._stringValue.Dirty);
            Assert.IsFalse(custom._dateValue.Dirty);
        }

        [TestMethod]
        public async Task LoansV3_CreateLoan_RequiresLoanFolder()
        {
            var client = new EncompassRestClient(new ClientParameters("id", "secret"));
            var exception = await Assert.ThrowsExactlyAsync<ArgumentException>(() => client.LoansV3.CreateLoanAsync(new Loan(client)));
            StringAssert.Contains(exception.Message, "LoanFolder");
        }

        [TestMethod]
        public async Task LoansV3_ViewPipeline_SendsLoanIds()
        {
            string body = null;
            Uri requestUri = null;
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test" });
            client.AccessToken.Token = "token";
            client.SetPrimaryHandler(new RecordingHandler(message =>
            {
                requestUri = message.RequestUri;
                body = message.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("[{\"loanId\":\"abc\",\"fields\":{}}]")
                };
            }));

            var page = await client.Pipeline.ViewPipelineV3Async(new PipelineParameters(new[] { "11111111-1111-1111-1111-111111111111" }, includeArchivedLoans: true), 0, 25, calculateTotalCount: "NoCount");

            Assert.AreEqual(1, page.Count);
            Assert.AreEqual("abc", page[0].LoanGuid);
            StringAssert.Contains(body, "\"loanIds\"");
            Assert.IsFalse(body.Contains("loanGuids"));
            StringAssert.Contains(body, "\"includeArchivedLoans\":true");
            Assert.AreEqual("https://example.test/encompass/v3/loanPipeline?start=0&limit=25&calculateTotalCount=NoCount", requestUri.AbsoluteUri);
        }

        [TestMethod]
        public async Task LoansV3_ViewPipeline_UsesV3Route()
        {
            HttpRequestMessage request = null;
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test" });
            client.AccessToken.Token = "token";
            client.SetPrimaryHandler(new RecordingHandler(message =>
            {
                request = message;
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[]") };
            }));

            await client.Pipeline.ViewPipelineV3Async(new PipelineParameters(new EncompassRest.Filters.StringFieldFilter("Loan.LoanFolder", EncompassRest.Filters.StringFieldMatchType.Exact, "My Pipeline"), new[] { "Loan.LoanNumber" }), 0, 10);

            Assert.AreEqual(HttpMethod.Post, request.Method);
            Assert.AreEqual("https://example.test/encompass/v3/loanPipeline", request.RequestUri.GetLeftPart(UriPartial.Path));
            Assert.IsTrue(request.RequestUri.Query.Contains("start=0"));
            Assert.IsTrue(request.RequestUri.Query.Contains("limit=10"));
        }

        [TestMethod]
        public async Task LoansV3_UpdateFundingBalances_UsesFundingBalancesRoute()
        {
            HttpRequestMessage request = null;
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test/" });
            client.AccessToken.Token = "token";
            client.SetPrimaryHandler(new RecordingHandler(message =>
            {
                request = message;
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }));

            await client.LoansV3.GetLoanApis("loan-1").Funding.UpdateFundingBalancesRawAsync("{\"fundingFeeLineItems\":[]}", "lock-1");

            Assert.AreEqual(new HttpMethod("PATCH"), request.Method);
            Assert.AreEqual("https://example.test/encompass/v3/loans/loan-1/fundingBalances", request.RequestUri.GetLeftPart(UriPartial.Path));
            Assert.IsTrue(request.RequestUri.Query.Contains("lockId=lock-1"));
        }

        [TestMethod]
        public async Task Schema_GetVirtualFieldsV3Raw_UsesV3Route()
        {
            HttpRequestMessage request = null;
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test/" });
            client.AccessToken.Token = "token";
            client.SetPrimaryHandler(new RecordingHandler(message =>
            {
                request = message;
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[{\"id\":\"FICO\"}]") };
            }));

            var json = await client.Schema.GetVirtualFieldsV3RawAsync("instanceSpecifierType=None");

            Assert.AreEqual(HttpMethod.Get, request.Method);
            Assert.AreEqual("https://example.test/encompass/v3/schemas/loan/virtualFields?instanceSpecifierType=None", request.RequestUri.AbsoluteUri);
            Assert.AreEqual("[{\"id\":\"FICO\"}]", json);
        }

        [TestMethod]
        public void LoanFieldDescriptors_GetFieldIdPattern_UsesLastInstanceSpecifier()
        {
            Assert.AreEqual("IR{0:00}64", LoanFieldDescriptors.GetFieldIdPattern("IRNN64"));
            Assert.AreEqual("NBOC{0:00}01", LoanFieldDescriptors.GetFieldIdPattern("NBOCNB01"));
            Assert.AreEqual("FANNIEIC{0:00}01", LoanFieldDescriptors.GetFieldIdPattern("FANNIEICNN01"));
            Assert.AreEqual("INVESTORCONN{0:00}04", LoanFieldDescriptors.GetFieldIdPattern("INVESTORCONNNN04"));
        }

        [TestMethod]
        public void LoanFieldDescriptors_EmbeddedPatternsHaveOneInstanceSpecifier()
        {
            foreach (var fieldId in new[] { "FANNIEIC0101", "INVESTORCONN0104", "IR0164" })
            {
                Assert.IsNotNull(LoanFieldDescriptors.StandardFields[fieldId], fieldId);
            }
        }

        [TestMethod]
        public async Task Webhook_GetEvents_EmptyWhenNoEventsFound()
        {
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test/" });
            client.AccessToken.Token = "token";
            client.SetPrimaryHandler(new RecordingHandler(message => new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent("{\"message\":\"No Events found with the search criteria!\"}")
            }));

            var events = await client.Webhook.GetEventsAsync();

            Assert.AreEqual(0, events.Count);
        }

        [TestMethod]
        public void LoanPipelineData_ReadsLoanIdOrLoanGuid()
        {
            var fromV3 = JsonHelper.FromJson<EncompassRest.LoanPipeline.LoanPipelineData>("{\"loanId\":\"abc\",\"fields\":{\"Loan.LoanNumber\":\"1\"}}");
            Assert.AreEqual("abc", fromV3.LoanGuid);
            Assert.AreEqual("1", fromV3.Fields["Loan.LoanNumber"]);

            var fromV1 = JsonHelper.FromJson<EncompassRest.LoanPipeline.LoanPipelineData>("{\"loanGuid\":\"def\"}");
            Assert.AreEqual("def", fromV1.LoanGuid);
            Assert.ThrowsExactly<Newtonsoft.Json.JsonSerializationException>(() => JsonHelper.FromJson<EncompassRest.LoanPipeline.LoanPipelineData>("{\"fields\":{}}"));
        }

        private sealed class RecordingHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;

            public RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
            {
                _respond = respond;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(_respond(request));
        }
    }
}
