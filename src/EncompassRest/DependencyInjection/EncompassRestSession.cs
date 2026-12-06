using System;
using System.Threading;
using System.Threading.Tasks;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Shared token and retry state for the DI-registered Encompass HTTP pipeline.
    /// </summary>
    internal sealed class EncompassRestSession
    {
        private readonly SemaphoreSlim _refreshGate = new SemaphoreSlim(1, 1);

        public string Token { get; set; } = string.Empty;

        public string TokenType { get; set; } = "Bearer";

        public int TimeoutRetryCount { get; set; }

        public Func<CancellationToken, Task<string>>? RefreshAsync { get; set; }

        public EncompassRestClient? Client { get; set; }

        public async Task<string> RefreshTokenAsync(CancellationToken cancellationToken)
        {
            var refresh = RefreshAsync ?? throw new InvalidOperationException("Encompass token refresh is not configured.");
            await _refreshGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var token = await refresh(cancellationToken).ConfigureAwait(false);
                Token = token;
                if (Client != null)
                {
                    Client.AccessToken.Token = token;
                }
                return token;
            }
            finally
            {
                _refreshGate.Release();
            }
        }
    }
}
