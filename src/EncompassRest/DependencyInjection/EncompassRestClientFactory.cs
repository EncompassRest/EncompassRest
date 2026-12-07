using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Token;
using Microsoft.Extensions.Options;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Builds the shared <see cref="EncompassRestClient"/> from options and <see cref="IHttpClientFactory"/>.
    /// </summary>
    internal sealed class EncompassRestClientFactory : IEncompassRestClientFactory
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IOptions<EncompassRestOptions> _options;
        private readonly EncompassRestSession _session;
        private readonly object _createGate = new object();
        private EncompassRestClient? _client;

        public EncompassRestClientFactory(IHttpClientFactory httpClientFactory, IOptions<EncompassRestOptions> options, EncompassRestSession session)
        {
            _httpClientFactory = httpClientFactory;
            _options = options;
            _session = session;
        }

        public async Task<IEncompassRestClient> CreateClientAsync(CancellationToken cancellationToken = default)
        {
            var client = CreateClient();
            await _session.EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
            return client;
        }

        internal EncompassRestClient CreateClient()
        {
            var existing = _client;
            if (existing != null)
            {
                return existing;
            }

            var options = _options.Value;
            options.Validate();
            var parameters = CreateParameters(options);
            var httpClient = _httpClientFactory.CreateClient(EncompassRestOptions.HttpClientName);
            var tokenClient = _httpClientFactory.CreateClient(EncompassRestOptions.TokenHttpClientName);
            var uploadClient = _httpClientFactory.CreateClient(EncompassRestOptions.UploadHttpClientName);
            var client = new EncompassRestClient(parameters, httpClient, tokenClient, uploadClient);
            lock (_createGate)
            {
                if (_client != null)
                {
                    return _client;
                }

                _session.Client = client;
                _session.RefreshAsync = cancellationToken => RetrieveTokenAsync(client, options, cancellationToken);
                _session.InitializeAsync = cancellationToken => parameters.TryInitializeAsync(client, client.CommonCache, cancellationToken);
                _client = client;
                return client;
            }
        }

        internal static ClientParameters CreateParameters(EncompassRestOptions options)
        {
            return new ClientParameters(options.ApiClientId, options.ApiClientSecret)
            {
                Timeout = options.Timeout,
                TimeoutRetryCount = options.TimeoutRetryCount,
                BaseAddress = options.BaseAddress,
                CustomFieldsCacheInitialization = options.CustomFieldsCacheInitialization,
                StandardFieldsCacheInitialization = options.StandardFieldsCacheInitialization,
                UndefinedCustomFieldHandling = options.UndefinedCustomFieldHandling
            };
        }

        private static Task<string> RetrieveTokenAsync(EncompassRestClient client, EncompassRestOptions options, CancellationToken cancellationToken)
        {
            var flow = options.ResolveAuthenticationFlow();
            if (flow == EncompassAuthenticationFlow.ResourceOwnerPassword)
            {
                return client.AccessToken.GetTokenFromUserCredentialsAsync(options.InstanceId!, options.UserId!, options.Password!, nameof(RetrieveTokenAsync), cancellationToken);
            }
            return client.AccessToken.GetTokenFromClientCredentialsAsync(options.InstanceId!, options.ClientCredentialsScope, nameof(RetrieveTokenAsync), cancellationToken);
        }
    }

    /// <summary>
    /// Returns the shared DI client. The client itself is resolved without calling Encompass.
    /// </summary>
    internal sealed class EncompassRestClientProvider : IEncompassRestClientProvider
    {
        private readonly IEncompassRestClientFactory _factory;

        public EncompassRestClientProvider(IEncompassRestClientFactory factory)
        {
            _factory = factory;
        }

        public Task<IEncompassRestClient> GetClientAsync(CancellationToken cancellationToken = default) => _factory.CreateClientAsync(cancellationToken);
    }
}
