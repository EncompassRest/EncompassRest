using System;
using System.Threading;
using System.Threading.Tasks;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Shared token and initialization state for the DI HTTP pipeline.
    /// One session exists per <c>AddEncompassRest</c> registration.
    /// </summary>
    internal sealed class EncompassRestSession : IDisposable
    {
        private readonly SemaphoreSlim _refreshGate = new SemaphoreSlim(1, 1);
        private readonly SemaphoreSlim _initGate = new SemaphoreSlim(1, 1);
        private string _token = string.Empty;
        private int _initialized;

        public string Token
        {
            get => Volatile.Read(ref _token);
            set => Volatile.Write(ref _token, value ?? string.Empty);
        }

        public string TokenType { get; set; } = "Bearer";

        public Func<CancellationToken, Task<string>>? RefreshAsync { get; set; }

        public Func<CancellationToken, Task>? InitializeAsync { get; set; }

        public EncompassRestClient? Client { get; set; }

        /// <summary>
        /// Retrieves a token when <paramref name="sentToken"/> is still the current token.
        /// Concurrent callers share one refresh.
        /// </summary>
        public async Task<string> RefreshIfCurrentAsync(string? sentToken, CancellationToken cancellationToken)
        {
            await _refreshGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var current = Token;
                if (!string.IsNullOrEmpty(current) && !string.Equals(sentToken, current, StringComparison.Ordinal))
                {
                    return current;
                }

                var refresh = RefreshAsync ?? throw new InvalidOperationException("Encompass token refresh is not configured.");
                var token = await refresh(cancellationToken).ConfigureAwait(false);
                if (string.IsNullOrEmpty(token))
                {
                    throw new InvalidOperationException("Encompass token refresh returned an empty token.");
                }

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

        public async Task EnsureInitializedAsync(CancellationToken cancellationToken)
        {
            if (Volatile.Read(ref _initialized) == 1)
            {
                return;
            }

            await _initGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (_initialized == 1)
                {
                    return;
                }

                using (EncompassRestPipelineScope.Enter())
                {
                    if (string.IsNullOrEmpty(Token))
                    {
                        await RefreshIfCurrentAsync(null, cancellationToken).ConfigureAwait(false);
                    }
                    if (InitializeAsync != null)
                    {
                        await InitializeAsync(cancellationToken).ConfigureAwait(false);
                    }
                }

                Volatile.Write(ref _initialized, 1);
            }
            finally
            {
                _initGate.Release();
            }
        }

        public void Dispose()
        {
            _refreshGate.Dispose();
            _initGate.Dispose();
        }
    }

    /// <summary>
    /// Marks the logical call that is already inside token initialization so nested API calls do not re-enter it.
    /// </summary>
    internal static class EncompassRestPipelineScope
    {
        private static readonly AsyncLocal<bool> s_active = new AsyncLocal<bool>();

        public static bool IsActive => s_active.Value;

        public static IDisposable Enter()
        {
            s_active.Value = true;
            return new Scope();
        }

        private sealed class Scope : IDisposable
        {
            public void Dispose() => s_active.Value = false;
        }
    }
}
