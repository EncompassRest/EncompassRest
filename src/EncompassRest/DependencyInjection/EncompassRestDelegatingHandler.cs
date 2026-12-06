using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Adds the bearer token, refreshes it after a 401, and retries gateway timeouts.
    /// Registered on the <see cref="EncompassRestOptions.HttpClientName"/> client.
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
            ApplyAuthorization(request);
            var response = await SendAndTraceAsync(request, cancellationToken).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.Unauthorized && _session.RefreshAsync != null)
            {
                var sentToken = request.Headers.Authorization?.Parameter;
                if (string.Equals(sentToken, _session.Token, StringComparison.Ordinal))
                {
                    _logger.LogWarning("Encompass API returned 401. Refreshing the access token and retrying once.");
                    await _session.RefreshTokenAsync(cancellationToken).ConfigureAwait(false);
                    ApplyAuthorization(request);
                    response.Dispose();
                    response = await SendAndTraceAsync(request, cancellationToken).ConfigureAwait(false);
                }
            }
            else if (response.StatusCode == HttpStatusCode.GatewayTimeout)
            {
                var retryCount = 0;
                while (response.StatusCode == HttpStatusCode.GatewayTimeout && retryCount < _session.TimeoutRetryCount)
                {
                    ++retryCount;
                    _logger.LogWarning("Encompass API gateway timeout. Retry {RetryCount} of {RetryLimit}.", retryCount, _session.TimeoutRetryCount);
                    _session.Client?.InvokeTimeoutRetry(request, response, retryCount);
                    response.Dispose();
                    response = await SendAndTraceAsync(request, cancellationToken).ConfigureAwait(false);
                }
            }
            return response;
        }

        private void ApplyAuthorization(HttpRequestMessage request)
        {
            if (!string.IsNullOrEmpty(_session.Token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue(_session.TokenType, _session.Token);
            }
        }

        private async Task<HttpResponseMessage> SendAndTraceAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var path = request.RequestUri?.GetLeftPart(UriPartial.Path);
            _logger.LogDebug("Encompass {Method} {Path} -> {StatusCode}", request.Method, path, (int)response.StatusCode);
            _session.Client?.InvokeApiResponse(response);
            return response;
        }
    }
}
