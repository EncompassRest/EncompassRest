using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.DependencyInjection;
using EncompassRest.Loans.V3;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EncompassRest.Tests
{
    [TestClass]
    public class AttachmentUploadTests
    {
        private const string CloudAuthorization = "elli-signature cloud-token";

        [TestMethod]
        public void AttachmentUploadLimits_MatchDeveloperConnect()
        {
            Assert.AreEqual(60L * 1024L * 1024L, AttachmentUploadLimits.MultiChunkThresholdBytes);
            Assert.AreEqual(20 * 1024 * 1024, AttachmentUploadLimits.ChunkSizeBytes);
        }

        [TestMethod]
        public async Task Upload_SmallFile_PutsOnceWithoutBearerToken()
        {
            var upload = new UploadLog();
            var client = CreateClient(SingleResponse("https://files.test/single"), upload);
            var progress = new SyncProgress();

            var id = await client.LoansV3.GetLoanApis("loan-1").Attachments.UploadAttachmentAsync(
                Request(),
                Encoding.UTF8.GetBytes("hello"),
                progress);

            Assert.AreEqual("att-1", id);
            Assert.AreEqual(1, upload.Calls.Count);
            Assert.AreEqual(HttpMethod.Put, upload.Calls[0].Method);
            Assert.AreEqual("https://files.test/single", upload.Calls[0].Url);
            Assert.AreEqual("hello", upload.Calls[0].Body);
            AssertCloudAuthorization(upload.Calls[0]);
            CollectionAssert.AreEqual(new[] { 5L }, progress.Values.ToArray());
        }

        [TestMethod]
        public async Task Upload_MultiChunk_ExactAndPartialBoundaries()
        {
            await AssertChunksAsync(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, new[] { 4, 4 }, seekable: true);
            await AssertChunksAsync(new byte[] { 1, 2, 3, 4, 5, 6 }, new[] { 4, 2 }, seekable: true);
        }

        [TestMethod]
        public async Task Upload_MultiChunk_NonSeekableStream()
        {
            await AssertChunksAsync(new byte[] { 9, 8, 7, 6, 5 }, new[] { 3, 2 }, seekable: false);
        }

        [TestMethod]
        public async Task Upload_ChunkFailure_RetriesPutOnly()
        {
            var upload = new UploadLog { FailuresRemaining = 1 };
            var client = CreateClient(ChunkResponse(new[] { 4, 4 }), upload);
            var id = await client.LoansV3.GetLoanApis("loan-1").Attachments.UploadAttachmentAsync(Request(8), new MemoryStream(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }));

            Assert.AreEqual("att-1", id);
            Assert.AreEqual(4, upload.Calls.Count);
            Assert.AreEqual("https://files.test/chunk/1", upload.Calls[0].Url);
            Assert.AreEqual("https://files.test/chunk/1", upload.Calls[1].Url);
            Assert.AreEqual(HttpMethod.Put, upload.Calls[1].Method);
            Assert.AreEqual("https://files.test/chunk/2", upload.Calls[2].Url);
            Assert.AreEqual(HttpMethod.Post, upload.Calls[3].Method);
            Assert.AreEqual("https://files.test/commit", upload.Calls[3].Url);
            foreach (var call in upload.Calls)
            {
                AssertCloudAuthorization(call);
            }
        }

        [TestMethod]
        public async Task Upload_Cancellation_StopsBeforeCommit()
        {
            var upload = new UploadLog { CancelOnCall = 2 };
            var client = CreateClient(ChunkResponse(new[] { 2, 2 }), upload);
            using (var cts = new CancellationTokenSource())
            {
                upload.Cancellation = cts;
                var exception = await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => client.LoansV3.GetLoanApis("loan-1").Attachments.UploadAttachmentAsync(
                    Request(4),
                    new MemoryStream(new byte[] { 1, 2, 3, 4 }),
                    cts.Token));
                Assert.IsNotNull(exception);
            }

            Assert.IsFalse(upload.Calls.Exists(call => call.Method == HttpMethod.Post));
        }

        [TestMethod]
        public async Task Upload_DependencyInjection_UsesUploadClientWithoutBearerToken()
        {
            var apiAuthorization = new List<string>();
            var upload = new UploadLog();
            var services = new ServiceCollection();
            services.AddEncompassRest(options =>
            {
                options.ApiClientId = "id";
                options.ApiClientSecret = "secret";
                options.InstanceId = "BE11111111";
                options.UserId = "user";
                options.Password = "password";
                options.BaseAddress = "https://example.test/";
            }).ConfigurePrimaryHttpMessageHandler(() => new CallbackHandler(request =>
            {
                apiAuthorization.Add(Header(request, "Authorization"));
                return Json(SingleResponse("https://files.test/single"));
            }));
            services.AddHttpClient(EncompassRestOptions.TokenHttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => new CallbackHandler(_ => Json("{\"access_token\":\"encompass-token\"}")));
            services.AddHttpClient(EncompassRestOptions.UploadHttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => upload);

            using (var provider = services.BuildServiceProvider())
            {
                var client = provider.GetRequiredService<IEncompassRestClient>();
                var id = await client.LoansV3.GetLoanApis("loan-1").Attachments.UploadAttachmentAsync(Request(), Encoding.UTF8.GetBytes("hello"));
                Assert.AreEqual("att-1", id);
            }

            Assert.IsTrue(apiAuthorization.Exists(value => value != null && value.StartsWith("Bearer ", StringComparison.Ordinal)));
            Assert.AreEqual(1, upload.Calls.Count);
            AssertCloudAuthorization(upload.Calls[0]);
        }

        private static async Task AssertChunksAsync(byte[] data, int[] sizes, bool seekable)
        {
            var upload = new UploadLog();
            var client = CreateClient(ChunkResponse(sizes), upload);
            Stream stream = seekable ? new MemoryStream(data) : new NonSeekableStream(data);
            var request = Request(data.Length);
            var progress = new SyncProgress();
            var id = await client.LoansV3.GetLoanApis("loan-1").Attachments.UploadAttachmentAsync(request, stream, null, progress);

            Assert.AreEqual("att-1", id);
            Assert.AreEqual(sizes.Length + 1, upload.Calls.Count);
            var offset = 0;
            long reported = 0;
            for (var i = 0; i < sizes.Length; i++)
            {
                var call = upload.Calls[i];
                Assert.AreEqual(HttpMethod.Put, call.Method);
                Assert.AreEqual("https://files.test/chunk/" + (i + 1), call.Url);
                CollectionAssert.AreEqual(Sub(data, offset, sizes[i]), call.Bytes);
                AssertCloudAuthorization(call);
                offset += sizes[i];
                reported += sizes[i];
                Assert.AreEqual(reported, progress.Values[i]);
            }
            Assert.AreEqual(HttpMethod.Post, upload.Calls[sizes.Length].Method);
            Assert.AreEqual("https://files.test/commit", upload.Calls[sizes.Length].Url);
            AssertCloudAuthorization(upload.Calls[sizes.Length]);
        }

        private static byte[] Sub(byte[] data, int offset, int count)
        {
            var slice = new byte[count];
            Buffer.BlockCopy(data, offset, slice, 0, count);
            return slice;
        }

        private static EncompassRestClient CreateClient(string createResponse, UploadLog upload)
        {
            var client = new EncompassRestClient(new ClientParameters("id", "secret") { BaseAddress = "https://example.test/" });
            client.AccessToken.Token = "encompass-token";
            client.SetPrimaryHandler(new CallbackHandler(_ => Json(createResponse)));
            client.SetUploadHandler(upload);
            return client;
        }

        private static AttachmentUploadRequest Request(long? size = null) => new AttachmentUploadRequest
        {
            Title = "Rate locks doc",
            File = new AttachmentFile
            {
                ContentType = "text/plain",
                Name = "note.txt",
                Size = size
            }
        };

        private static string SingleResponse(string uploadUrl) =>
            "[{\"multiChunkRequired\":false,\"attachmentId\":\"att-1\",\"authorizationHeader\":\"" + CloudAuthorization + "\",\"uploadUrl\":\"" + uploadUrl + "\"}]";

        private static string ChunkResponse(int[] sizes)
        {
            var chunks = new StringBuilder();
            for (var i = 0; i < sizes.Length; i++)
            {
                if (i > 0)
                {
                    chunks.Append(',');
                }
                chunks.Append("{\"uploadUrl\":\"https://files.test/chunk/").Append(i + 1).Append("\",\"size\":").Append(sizes[i]).Append('}');
            }
            return "[{\"multiChunkRequired\":true,\"attachmentId\":\"att-1\",\"authorizationHeader\":\"" + CloudAuthorization + "\",\"multiChunk\":{\"chunkList\":[" + chunks + "],\"commitUrl\":\"https://files.test/commit\"}}]";
        }

        private static void AssertCloudAuthorization(UploadCall call)
        {
            Assert.AreEqual(CloudAuthorization, call.Authorization);
            Assert.IsFalse(call.Authorization != null && call.Authorization.IndexOf("Bearer", StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.IsFalse(call.Authorization != null && call.Authorization.IndexOf("encompass-token", StringComparison.Ordinal) >= 0);
        }

        private static string Header(HttpRequestMessage request, string name) => request.Headers.TryGetValues(name, out var values) ? string.Join(" ", values) : null;

        private static HttpResponseMessage Json(string json) => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        private sealed class UploadLog : HttpMessageHandler
        {
            public List<UploadCall> Calls { get; } = new List<UploadCall>();

            public int FailuresRemaining { get; set; }

            public int CancelOnCall { get; set; }

            public CancellationTokenSource Cancellation { get; set; }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var bytes = request.Content == null ? new byte[0] : await request.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                var call = new UploadCall
                {
                    Method = request.Method,
                    Url = request.RequestUri.AbsoluteUri,
                    Body = Encoding.UTF8.GetString(bytes),
                    Bytes = bytes,
                    Authorization = Header(request, "Authorization")
                };
                Calls.Add(call);
                if (CancelOnCall > 0 && Calls.Count == CancelOnCall)
                {
                    Cancellation.Cancel();
                    throw new OperationCanceledException(Cancellation.Token);
                }
                if (FailuresRemaining > 0 && request.Method == HttpMethod.Put)
                {
                    FailuresRemaining--;
                    return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                    {
                        Content = new StringContent("try again")
                    };
                }
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        }

        private sealed class UploadCall
        {
            public HttpMethod Method { get; set; }

            public string Url { get; set; }

            public string Body { get; set; }

            public byte[] Bytes { get; set; }

            public string Authorization { get; set; }
        }

        private sealed class SyncProgress : IProgress<long>
        {
            public List<long> Values { get; } = new List<long>();

            public void Report(long value) => Values.Add(value);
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

        private sealed class NonSeekableStream : Stream
        {
            private readonly byte[] _data;
            private int _position;

            public NonSeekableStream(byte[] data)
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
