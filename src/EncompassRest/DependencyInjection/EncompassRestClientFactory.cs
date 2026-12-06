using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Loans;
using EncompassRest.Token;
using Microsoft.Extensions.Options;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Builds an <see cref="EncompassRestClient"/> from options and <see cref="IHttpClientFactory"/>.
    /// </summary>
    internal sealed class EncompassRestClientFactory : IEncompassRestClientFactory
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IOptions<EncompassRestOptions> _options;
        private readonly EncompassRestSession _session;

        public EncompassRestClientFactory(IHttpClientFactory httpClientFactory, IOptions<EncompassRestOptions> options, EncompassRestSession session)
        {
            _httpClientFactory = httpClientFactory;
            _options = options;
            _session = session;
        }

        public async Task<IEncompassRestClient> CreateClientAsync(CancellationToken cancellationToken = default)
        {
            var options = _options.Value;
            options.Validate();
            var parameters = CreateParameters(options);
            var httpClient = _httpClientFactory.CreateClient(EncompassRestOptions.HttpClientName);
            var tokenClient = _httpClientFactory.CreateClient(EncompassRestOptions.TokenHttpClientName);
            var client = new EncompassRestClient(parameters, httpClient, tokenClient);
            _session.Client = client;
            _session.TimeoutRetryCount = options.TimeoutRetryCount;
            _session.RefreshAsync = cancellation => RetrieveTokenAsync(client, options, cancellation);
            var accessToken = await _session.RefreshTokenAsync(cancellationToken).ConfigureAwait(false);
            client.AccessToken.Token = accessToken;
            _session.Token = accessToken;
            await parameters.TryInitializeAsync(client, client.CommonCache, cancellationToken).ConfigureAwait(false);
            return client;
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
    /// Lazily creates and then reuses the DI client. Resolving <see cref="IEncompassRestClient"/> blocks until the first token request finishes.
    /// Prefer <see cref="GetClientAsync"/> when the caller is already asynchronous.
    /// </summary>
    internal sealed class EncompassRestClientProvider : IEncompassRestClientProvider, IEncompassRestClient
    {
        private readonly IEncompassRestClientFactory _factory;
        private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
        private IEncompassRestClient? _client;
        private EventHandler<IApiResponseEventArgs>? _apiResponse;
        private EventHandler<ITimeoutRetryEventArgs>? _timeoutRetry;

        public EncompassRestClientProvider(IEncompassRestClientFactory factory)
        {
            _factory = factory;
        }

        public async Task<IEncompassRestClient> GetClientAsync(CancellationToken cancellationToken = default)
        {
            if (_client != null)
            {
                return _client;
            }
            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (_client == null)
                {
                    var client = await _factory.CreateClientAsync(cancellationToken).ConfigureAwait(false);
                    if (_apiResponse != null)
                    {
                        client.ApiResponse += _apiResponse;
                    }
                    if (_timeoutRetry != null)
                    {
                        client.TimeoutRetry += _timeoutRetry;
                    }
                    _client = client;
                }
                return _client;
            }
            finally
            {
                _gate.Release();
            }
        }

        private IEncompassRestClient Client => GetClientAsync().GetAwaiter().GetResult();

        public IAccessToken AccessToken => Client.AccessToken;

        public IBaseApiClient BaseApiClient => Client.BaseApiClient;

        public LoanBatch.IBatchUpdate BatchUpdate => Client.BatchUpdate;

        public Calculators.ICalculators Calculators => Client.Calculators;

        public Company.ICompany Company => Client.Company;

        public Contacts.IContacts Contacts => Client.Contacts;

        public EFolder.IEFolder EFolder => Client.EFolder;

        public LoanFolders.ILoanFolders LoanFolders => Client.LoanFolders;

        public Loans.ILoans Loans => Client.Loans;

        public Loans.V3.ILoansV3 LoansV3 => Client.LoansV3;

        public Organizations.IOrganizations Organizations => Client.Organizations;

        public LoanPipeline.IPipeline Pipeline => Client.Pipeline;

        public ResourceLocks.IResourceLocks ResourceLocks => Client.ResourceLocks;

        public Schema.ISchema Schema => Client.Schema;

        public Services.IServices Services => Client.Services;

        public Settings.ISettings Settings => Client.Settings;

        public TimeSpan Timeout => Client.Timeout;

        public int TimeoutRetryCount
        {
            get => Client.TimeoutRetryCount;
            set => Client.TimeoutRetryCount = value;
        }

        public Token.TokenExpirationHandling TokenExpirationHandling => Client.TokenExpirationHandling;

        public UndefinedCustomFieldHandling UndefinedCustomFieldHandling
        {
            get => Client.UndefinedCustomFieldHandling;
            set => Client.UndefinedCustomFieldHandling = value;
        }

        public Webhook.IWebhook Webhook => Client.Webhook;

        public CommonCache CommonCache => Client.CommonCache;

        public string BaseAddress
        {
            get => Client.BaseAddress;
            set => Client.BaseAddress = value;
        }

        public event EventHandler<IApiResponseEventArgs>? ApiResponse
        {
            add
            {
                _apiResponse += value;
                if (_client != null && value != null)
                {
                    _client.ApiResponse += value;
                }
            }
            remove
            {
                _apiResponse -= value;
                if (_client != null && value != null)
                {
                    _client.ApiResponse -= value;
                }
            }
        }

        public event EventHandler<ITimeoutRetryEventArgs>? TimeoutRetry
        {
            add
            {
                _timeoutRetry += value;
                if (_client != null && value != null)
                {
                    _client.TimeoutRetry += value;
                }
            }
            remove
            {
                _timeoutRetry -= value;
                if (_client != null && value != null)
                {
                    _client.TimeoutRetry -= value;
                }
            }
        }

        public void Dispose() => _client?.Dispose();

#if IASYNC_DISPOSABLE
        public ValueTask DisposeAsync() => _client?.DisposeAsync() ?? default;
#endif
    }
}
