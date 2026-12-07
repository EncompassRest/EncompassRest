using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Utilities;
using Microsoft.Extensions.Logging;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Adds the bearer token, refreshes it once after a 401, and retries gateway timeouts for idempotent methods.
    /// Registered on the <see cref="EncompassRestOptions.HttpClientName"/> client. Token requests use a separate client.
    /// </summary>
    internal sealed class EncompassRestDelegatingHandler : DelegatingHandler
    {
        private readonly EncompassRestSession _session;
        private readonly ILogger<EncompassRestDelegatingHandler> _logger;

        public EncompassRestDelegatingHandler(EncompassRestSession session, ILogger<EncompassRestDelegatingHandler> logger)
        {
            _session = session;
            _logger = logger;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!EncompassRestPipelineScope.IsActive)
            {
                await _session.EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
            }

            await EnsureReplayableContentAsync(request, cancellationToken).ConfigureAwait(false);
            ApplyAuthorization(request);
            var response = await SendAndTraceAsync(request, cancellationToken).ConfigureAwait(false);
            response = await RetryUnauthorizedAsync(request, response, cancellationToken).ConfigureAwait(false);
            response = await RetryGatewayTimeoutAsync(request, response, cancellationToken).ConfigureAwait(false);
            return response;
        }

        private async Task<HttpResponseMessage> RetryUnauthorizedAsync(HttpRequestMessage request, HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.StatusCode != HttpStatusCode.Unauthorized || _session.RefreshAsync == null)
            {
                return response;
            }

            var sentToken = request.Headers.Authorization?.Parameter;
            await _session.RefreshIfCurrentAsync(sentToken, cancellationToken).ConfigureAwait(false);
            if (string.Equals(sentToken, _session.Token, StringComparison.Ordinal))
            {
                return response;
            }

            _logger.LogWarning("Encompass API returned 401. Retrying once with a refreshed access token.");
            ApplyAuthorization(request);
            response.Dispose();
            return await SendAndTraceAsync(request, cancellationToken).ConfigureAwait(false);
        }

        private async Task<HttpResponseMessage> RetryGatewayTimeoutAsync(HttpRequestMessage request, HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.StatusCode != HttpStatusCode.GatewayTimeout || !IsIdempotent(request.Method))
            {
                return response;
            }

            var retryLimit = _session.Client?.TimeoutRetryCount ?? 0;
            var retryCount = 0;
            while (response.StatusCode == HttpStatusCode.GatewayTimeout && retryCount < retryLimit)
            {
                ++retryCount;
                _logger.LogWarning("Encompass API gateway timeout. Retry {RetryCount} of {RetryLimit}.", retryCount, retryLimit);
                _session.Client?.InvokeTimeoutRetry(request, response, retryCount);
                response.Dispose();
                response = await SendAndTraceAsync(request, cancellationToken).ConfigureAwait(false);
            }
            return response;
        }

        private void ApplyAuthorization(HttpRequestMessage request)
        {
            var token = _session.Token;
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue(_session.TokenType, token);
            }
        }

        private async Task<HttpResponseMessage> SendAndTraceAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            _logger.LogDebug("Encompass {Method} {Path} -> {StatusCode}", request.Method, GetPath(request), (int)response.StatusCode);
            _session.Client?.InvokeApiResponse(response);
            return response;
        }

        private static string GetPath(HttpRequestMessage request)
        {
            var uri = request.RequestUri;
            if (uri == null)
            {
                return string.Empty;
            }
            if (!uri.IsAbsoluteUri)
            {
                var text = uri.OriginalString;
                var query = text.IndexOf('?');
                return query >= 0 ? text.Substring(0, query) : text;
            }
            return uri.GetLeftPart(UriPartial.Path);
        }

        private static bool IsIdempotent(HttpMethod method) =>
            method == HttpMethod.Get ||
            method == HttpMethod.Head ||
            method == HttpMethod.Options ||
            method == HttpMethod.Put ||
            method == HttpMethod.Delete ||
            method == HttpMethod.Trace;

        private static async Task EnsureReplayableContentAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var content = request.Content;
            if (content == null || content is ByteArrayContent || content is JsonStreamContent)
            {
                return;
            }

#if NET8_0_OR_GREATER
            var bytes = await content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
#else
            cancellationToken.ThrowIfCancellationRequested();
            var bytes = await content.ReadAsByteArrayAsync().ConfigureAwait(false);
#endif
            var buffered = new ByteArrayContent(bytes);
            foreach (var header in content.Headers)
            {
                buffered.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
            request.Content = buffered;
            content.Dispose();
        }
    }
}
