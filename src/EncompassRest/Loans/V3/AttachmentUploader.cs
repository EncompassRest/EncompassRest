using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EncompassRest.Loans.V3
{
    internal static class AttachmentUploader
    {
        internal const int MaxChunkAttempts = 3;

        public static async Task<string> UploadAsync(LoanAttachmentsV3 attachments, AttachmentUploadRequest request, Stream content, string? lockId, IProgress<long>? progress, CancellationToken cancellationToken)
        {
            Preconditions.NotNull(attachments, nameof(attachments));
            Preconditions.NotNull(request, nameof(request));
            Preconditions.NotNull(content, nameof(content));
            if (!content.CanRead)
            {
                throw new ArgumentException("The attachment stream must be readable.", nameof(content));
            }

            EnsureFileSize(request, content);
            var upload = await attachments.CreateUploadUrlAsync(request, lockId, cancellationToken).ConfigureAwait(false);
            return await UploadPreparedAsync(attachments.Client, request, content, upload, progress, cancellationToken).ConfigureAwait(false);
        }

        internal static async Task<string> UploadPreparedAsync(EncompassRestClient client, AttachmentUploadRequest request, Stream content, AttachmentUploadResponse upload, IProgress<long>? progress, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(upload.AttachmentId))
            {
                throw new InvalidOperationException("V3 Create Attachment URL did not return an attachment id.");
            }

            var httpClient = client.UploadHttpClient;
            if (upload.MultiChunkRequired == true)
            {
                await UploadChunksAsync(httpClient, request, content, upload, progress, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await UploadSingleAsync(httpClient, request, content, upload, progress, cancellationToken).ConfigureAwait(false);
            }
            return upload.AttachmentId;
        }

        private static void EnsureFileSize(AttachmentUploadRequest request, Stream content)
        {
            if (request.File == null)
            {
                request.File = new AttachmentFile();
            }
            if (request.File.Size.HasValue)
            {
                return;
            }
            if (!content.CanSeek)
            {
                throw new ArgumentException($"{nameof(AttachmentFile.Size)} is required when the attachment stream cannot seek.", nameof(request));
            }
            request.File.Size = content.Length - content.Position;
        }

        private static async Task UploadSingleAsync(HttpClient httpClient, AttachmentUploadRequest request, Stream content, AttachmentUploadResponse upload, IProgress<long>? progress, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(upload.UploadUrl))
            {
                throw new InvalidOperationException("V3 Create Attachment URL did not return an upload URL.");
            }

            var start = content.CanSeek ? content.Position : 0L;
            var size = request.File?.Size ?? (content.CanSeek ? content.Length - content.Position : 0L);
            for (var attempt = 1; ; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (content.CanSeek)
                {
                    content.Position = start;
                }
                using (var message = CreateUploadRequest(HttpMethod.Put, upload.UploadUrl, upload.AuthorizationHeader, new LeaveOpenStreamContent(content), request.File?.ContentType))
                {
                    try
                    {
                        using (var response = await httpClient.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                        {
                            if (response.IsSuccessStatusCode)
                            {
                                progress?.Report(size);
                                return;
                            }
                            if (attempt >= MaxChunkAttempts || !content.CanSeek)
                            {
                                throw await EncompassRestException.CreateAsync(nameof(LoanAttachmentsV3.UploadAttachmentAsync), response).ConfigureAwait(false);
                            }
                        }
                    }
                    catch (HttpRequestException) when (attempt < MaxChunkAttempts && content.CanSeek)
                    {
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                }
            }
        }

        private static async Task UploadChunksAsync(HttpClient httpClient, AttachmentUploadRequest request, Stream content, AttachmentUploadResponse upload, IProgress<long>? progress, CancellationToken cancellationToken)
        {
            var chunks = upload.MultiChunk?.ChunkList;
            if (chunks == null || chunks.Count == 0)
            {
                throw new InvalidOperationException("V3 Create Attachment URL required a multi-chunk upload but did not return chunk URLs.");
            }
            if (string.IsNullOrEmpty(upload.MultiChunk?.CommitUrl))
            {
                throw new InvalidOperationException("V3 Create Attachment URL required a multi-chunk upload but did not return a commit URL.");
            }

            long uploaded = 0;
            foreach (var chunk in chunks)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (string.IsNullOrEmpty(chunk.UploadUrl) || chunk.Size == null || chunk.Size <= 0 || chunk.Size > AttachmentUploadLimits.ChunkSizeBytes)
                {
                    throw new InvalidOperationException("V3 Create Attachment URL returned a chunk without a URL or with a size outside 1 through 20 MB.");
                }

                var size = (int)chunk.Size.Value;
                var buffer = await ReadChunkAsync(content, size, cancellationToken).ConfigureAwait(false);
                await PutChunkAsync(httpClient, chunk.UploadUrl, upload.AuthorizationHeader, buffer, request.File?.ContentType, cancellationToken).ConfigureAwait(false);
                uploaded += buffer.Length;
                progress?.Report(uploaded);
            }

            using (var commit = CreateUploadRequest(HttpMethod.Post, upload.MultiChunk.CommitUrl, upload.AuthorizationHeader, new ByteArrayContent(Array.Empty<byte>()), null))
            {
                using (var response = await httpClient.SendAsync(commit, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw await EncompassRestException.CreateAsync(nameof(LoanAttachmentsV3.UploadAttachmentAsync), response).ConfigureAwait(false);
                    }
                }
            }
        }

        private static async Task PutChunkAsync(HttpClient httpClient, string uploadUrl, string? authorizationHeader, byte[] buffer, string? contentType, CancellationToken cancellationToken)
        {
            for (var attempt = 1; ; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                using (var message = CreateUploadRequest(HttpMethod.Put, uploadUrl, authorizationHeader, new ByteArrayContent(buffer), contentType))
                {
                    try
                    {
                        using (var response = await httpClient.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
                        {
                            if (response.IsSuccessStatusCode)
                            {
                                return;
                            }
                            if (attempt >= MaxChunkAttempts)
                            {
                                throw await EncompassRestException.CreateAsync(nameof(LoanAttachmentsV3.UploadAttachmentAsync), response).ConfigureAwait(false);
                            }
                        }
                    }
                    catch (HttpRequestException) when (attempt < MaxChunkAttempts)
                    {
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                }
            }
        }

        private static HttpRequestMessage CreateUploadRequest(HttpMethod method, string url, string? authorizationHeader, HttpContent content, string? contentType)
        {
            var message = new HttpRequestMessage(method, url)
            {
                Content = content
            };
            if (!string.IsNullOrEmpty(contentType))
            {
                message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
            }
            if (!string.IsNullOrEmpty(authorizationHeader))
            {
                message.Headers.TryAddWithoutValidation("Authorization", authorizationHeader);
            }
            return message;
        }

        private sealed class LeaveOpenStreamContent : StreamContent
        {
            public LeaveOpenStreamContent(Stream content)
                : base(content)
            {
            }

            protected override void Dispose(bool disposing)
            {
            }
        }

        private static async Task<byte[]> ReadChunkAsync(Stream content, int size, CancellationToken cancellationToken)
        {
            var buffer = new byte[size];
            var read = 0;
            while (read < size)
            {
                var count = await content.ReadAsync(buffer, read, size - read, cancellationToken).ConfigureAwait(false);
                if (count == 0)
                {
                    throw new EndOfStreamException("The attachment stream ended before the next upload chunk was filled.");
                }
                read += count;
            }
            return buffer;
        }
    }

    internal static class AttachmentUploadResponseParser
    {
        public static async Task<AttachmentUploadResponse> ReadAsync(HttpResponseMessage response)
        {
            var json = response.Content == null ? null : await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(json))
            {
                throw new JsonSerializationException("V3 Create Attachment URL returned an empty body.");
            }
            return Parse(json!);
        }

        public static AttachmentUploadResponse Parse(string json)
        {
            var token = JToken.Parse(json);
            if (token.Type == JTokenType.Array)
            {
                token = ((JArray)token).First ?? throw new JsonSerializationException("V3 Create Attachment URL returned an empty array.");
            }
            var multiChunk = token["multiChunk"];
            if (multiChunk != null && multiChunk.Type == JTokenType.Array)
            {
                token["multiChunk"] = ((JArray)multiChunk).First;
            }
            return JsonHelper.FromJson<AttachmentUploadResponse>(token.ToString(Formatting.None));
        }
    }
}
