using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Calculators;
using EncompassRest.Company;
using EncompassRest.Contacts;
using EncompassRest.EFolder;
using EncompassRest.LoanBatch;
using EncompassRest.LoanFolders;
using EncompassRest.LoanPipeline;
using EncompassRest.Loans;
using EncompassRest.Organizations;
using EncompassRest.Schema;
using EncompassRest.Services;
using EncompassRest.Settings;
using EncompassRest.Token;
using EncompassRest.Utilities;
using EncompassRest.Webhook;

namespace EncompassRest
{
    /// <summary>
    /// The client object to make calls to the Encompass Apis. Use the static factory Create* methods to create a client object.
    /// </summary>
    public interface IEncompassRestClient : IDisposable
#if IASYNC_DISPOSABLE
        , IAsyncDisposable
#endif
    {
        /// <summary>
        /// The access token and related Apis.
        /// </summary>
        IAccessToken AccessToken { get; }
        /// <summary>
        /// A base Api client for use when Apis aren't supported directly.
        /// </summary>
        IBaseApiClient BaseApiClient { get; }
        /// <summary>
        /// The Loan Batch Update Apis.
        /// </summary>
        IBatchUpdate BatchUpdate { get; }
        /// <summary>
        /// The Calculators Apis.
        /// </summary>
        ICalculators Calculators { get; }
        /// <summary>
        /// The Company Apis.
        /// </summary>
        ICompany Company { get; }
        /// <summary>
        /// The Contacts Apis.
        /// </summary>
        IContacts Contacts { get; }
        /// <summary>
        /// The EFolder Apis.
        /// </summary>
        IEFolder EFolder { get; }
        /// <summary>
        /// The Loan Folders Apis.
        /// </summary>
        ILoanFolders LoanFolders { get; }
        /// <summary>
        /// The Loans Apis.
        /// </summary>
        ILoans Loans { get; }
        /// <summary>
        /// The Organizations Apis.
        /// </summary>
        IOrganizations Organizations { get; }
        /// <summary>
        /// The Loan Pipeline Apis.
        /// </summary>
        IPipeline Pipeline { get; }
        /// <summary>
        /// The Schema Apis.
        /// </summary>
        ISchema Schema { get; }
        /// <summary>
        /// The Services Apis.
        /// </summary>
        IServices Services { get; }
        /// <summary>
        /// The Settings Apis.
        /// </summary>
        ISettings Settings { get; }
        /// <summary>
        /// The time span before Api requests are considered timed-out. Default is 100 seconds.
        /// </summary>
        TimeSpan Timeout { get; }
        /// <summary>
        /// The number of times to retry requests when there's a gateway timeout. Default is 0.
        /// </summary>
        int TimeoutRetryCount { get; set; }
        /// <summary>
        /// Indicates how an expired token is handled by the client.
        /// </summary>
        TokenExpirationHandling TokenExpirationHandling { get; }
        /// <summary>
        /// Specifies how the client should handle undefined custom fields.
        /// </summary>
        UndefinedCustomFieldHandling UndefinedCustomFieldHandling { get; set; }
        /// <summary>
        /// The Webhook Apis.
        /// </summary>
        IWebhook Webhook { get; }
        /// <summary>
        /// The Resource Lock Apis.
        /// </summary>
        ResourceLocks.IResourceLocks ResourceLocks { get; }
        /// <summary>
        /// V3 Loan Apis. Prefer these for new integrations. V1 loan routes remain available on <see cref="Loans"/>.
        /// </summary>
        Loans.V3.ILoansV3 LoansV3 { get; }
        /// <summary>
        /// Property for sharing common cache between multiple clients such as custom field descriptors.
        /// </summary>
        CommonCache CommonCache { get; }

        /// <summary>
        /// Set by ClientParameters.BaseAddress. The URL to call for API calls. Defaults to "https://api.elliemae.com/".
        /// </summary>
        string BaseAddress { get; set; }

        /// <summary>
        /// An event that occurs when an Api response is received.
        /// </summary>
        event EventHandler<IApiResponseEventArgs> ApiResponse;
        /// <summary>
        /// An event that occurs before attempting to retry a request when there's a gateway timeout.
        /// </summary>
        event EventHandler<ITimeoutRetryEventArgs> TimeoutRetry;
    }

    /// <summary>
    /// The client object to make calls to the Encompass Apis. Use the static factory Create* methods to create a client object.
    /// </summary>
    public sealed class EncompassRestClient : IEncompassRestClient
    {
#if NET45
        static EncompassRestClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }
#endif

        /// <summary>
        /// Creates a client object which will automatically invoke the tokenInitializer when making an Api call with an expired token.
        /// </summary>
        /// <param name="parameters">The parameters to initialize the client object with.</param>
        /// <param name="tokenInitializer">The function to retrieve a new token when making an Api call with an expired token.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        public static async Task<EncompassRestClient> CreateAsync(ClientParameters parameters, Func<TokenCreator, Task<string>> tokenInitializer, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(parameters, nameof(parameters));
            Preconditions.NotNull(tokenInitializer, nameof(tokenInitializer));

            var client = new EncompassRestClient(parameters, tokenInitializer);
            var accessToken = await tokenInitializer(new TokenCreator(client, cancellationToken)).ConfigureAwait(false);
            client.AccessToken.Token = accessToken;
            await parameters.TryInitializeAsync(client, client.CommonCache, cancellationToken).ConfigureAwait(false);
            return client;
        }

        /// <summary>
        /// Creates a client object from user credentials. It does not automatically retrieve a new token when the current one expires so most of the time you'll probably want to use the CreateAsync method instead.
        /// </summary>
        /// <param name="parameters">The parameters to initialize the client object with.</param>
        /// <param name="instanceId">The encompass instance id.</param>
        /// <param name="userId">The encompass user id.</param>
        /// <param name="password">The encompass user password.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        public static async Task<EncompassRestClient> CreateFromUserCredentialsAsync(ClientParameters parameters, string instanceId, string userId, string password, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(parameters, nameof(parameters));
            Preconditions.NotNullOrEmpty(instanceId, nameof(instanceId));
            Preconditions.NotNullOrEmpty(userId, nameof(userId));
            Preconditions.NotNullOrEmpty(password, nameof(password));

            var client = new EncompassRestClient(parameters);
            var accessToken = await client.AccessToken.GetTokenFromUserCredentialsAsync(instanceId, userId, password, nameof(CreateFromUserCredentialsAsync), cancellationToken).ConfigureAwait(false);
            client.AccessToken.Token = accessToken;
            await parameters.TryInitializeAsync(client, client.CommonCache, cancellationToken).ConfigureAwait(false);
            return client;
        }

        /// <summary>
        /// Creates a client object from an authorization code.
        /// </summary>
        /// <param name="parameters">The parameters to initialize the client object with.</param>
        /// <param name="redirectUri">The redirect uri associated with the authorization code.</param>
        /// <param name="authorizationCode">The authorization code to use.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        public static async Task<EncompassRestClient> CreateFromAuthorizationCodeAsync(ClientParameters parameters, string redirectUri, string authorizationCode, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(parameters, nameof(parameters));
            Preconditions.NotNullOrEmpty(redirectUri, nameof(redirectUri));
            Preconditions.NotNullOrEmpty(authorizationCode, nameof(authorizationCode));

            var client = new EncompassRestClient(parameters);
            var accessToken = await client.AccessToken.GetTokenFromAuthorizationCodeAsync(redirectUri, authorizationCode, nameof(CreateFromAuthorizationCodeAsync), cancellationToken).ConfigureAwait(false);
            client.AccessToken.Token = accessToken;
            await parameters.TryInitializeAsync(client, client.CommonCache, cancellationToken).ConfigureAwait(false);
            return client;
        }

        /// <summary>
        /// Creates a client object from an existing access token.
        /// </summary>
        /// <param name="parameters">The parameters to initialize the client object with.</param>
        /// <param name="accessToken">The access token to use.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        public static async Task<EncompassRestClient> CreateFromAccessTokenAsync(ClientParameters parameters, string accessToken, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(parameters, nameof(parameters));
            Preconditions.NotNullOrEmpty(accessToken, nameof(accessToken));

            var client = new EncompassRestClient(parameters);
            client.AccessToken.Token = accessToken;
            await parameters.TryInitializeAsync(client, client.CommonCache, cancellationToken).ConfigureAwait(false);
            return client;
        }

        /// <summary>
        /// Creates a client for an ISV partner API user. The token request is <c>POST /oauth2/v1/token</c> with <c>grant_type=client_credentials</c>, <c>instance_id</c>, and <c>scope=lp</c>.
        /// There is no refresh token. A 401 acquires a new token with the same grant.
        /// </summary>
        /// <param name="parameters">The parameters to initialize the client object with.</param>
        /// <param name="instanceId">The Encompass instance id, for example <c>BE1111234</c>.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        /// <remarks>
        /// See <see href="https://developer.icemortgagetechnology.com/developer-connect/docs/authentication">Authorization</see>.
        /// Lenders use <see cref="CreateFromUserCredentialsAsync(ClientParameters, string, string, string, CancellationToken)"/>. This grant is for ISV partners.
        /// </remarks>
        public static Task<EncompassRestClient> CreateFromClientCredentialsAsync(ClientParameters parameters, string instanceId, CancellationToken cancellationToken = default) => CreateFromClientCredentialsAsync(parameters, instanceId, "lp", cancellationToken);

        /// <summary>
        /// Creates a client for an ISV partner API user using the supplied token scope.
        /// </summary>
        /// <param name="parameters">The parameters to initialize the client object with.</param>
        /// <param name="instanceId">The Encompass instance id, for example <c>BE1111234</c>.</param>
        /// <param name="scope">The token scope. Encompass requires <c>lp</c> for the Lending Platform.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        /// <remarks>See <see href="https://developer.icemortgagetechnology.com/developer-connect/docs/authentication">Authorization</see>.</remarks>
        public static Task<EncompassRestClient> CreateFromClientCredentialsAsync(ClientParameters parameters, string instanceId, string scope, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(parameters, nameof(parameters));
            Preconditions.NotNullOrEmpty(instanceId, nameof(instanceId));
            Preconditions.NotNullOrEmpty(scope, nameof(scope));

            return CreateAsync(parameters, creator => creator.FromClientCredentialsAsync(instanceId, scope), cancellationToken);
        }

        private readonly Func<TokenCreator, Task<string>>? _tokenInitializer;
        private int _timeoutRetryCount;

        private HttpClient? _httpClient;
        private HttpClient? _uploadHttpClient;
        private HttpMessageHandler? _primaryHandler;
        private HttpMessageHandler? _uploadHandler;
        private Loans.Loans? _loans;
        private Schema.Schema? _schema;
        private Webhook.Webhook? _webhook;
        private Pipeline? _pipeline;
        private BatchUpdate? _batchUpdate;
        private Contacts.Contacts? _contacts;
        private ResourceLocks.ResourceLocks? _resourceLocks;
        private LoanFolders.LoanFolders? _loanFolders;
        private Settings.Settings? _settings;
        private Services.Services? _services;
        private Company.Company? _company;
        private Organizations.Organizations? _organizations;
        private Calculators.Calculators? _calculators;
        private BaseApiClient? _baseApiClient;
        private EFolder.EFolder? _eFolder;
        private Loans.V3.LoansV3? _loansV3;
        private bool _usesExternalHttpPipeline;
        private int _disposed;
        private string _baseAddress = "https://api.elliemae.com/";

        #region Properties
        /// <summary>
        /// The access token and related Apis.
        /// </summary>
        public AccessToken AccessToken { get; }

        IAccessToken IEncompassRestClient.AccessToken => AccessToken;

        /// <inheritdoc/>
        public TokenExpirationHandling TokenExpirationHandling => _tokenInitializer != null || _usesExternalHttpPipeline ? TokenExpirationHandling.RetrieveNewToken : TokenExpirationHandling.Default;

        /// <inheritdoc/>
        public TimeSpan Timeout { get; }

        /// <inheritdoc/>
        public int TimeoutRetryCount
        {
            get => _timeoutRetryCount;
            set
            {
                Preconditions.GreaterThanOrEquals(value, nameof(TimeoutRetryCount), 0);
                Preconditions.LessThanOrEquals(value, nameof(TimeoutRetryCount), 3);

                _timeoutRetryCount = value;
            }
        }

        /// <summary>
        /// An event that occurs before attempting to retry a request when there's a gateway timeout.
        /// </summary>
        public event EventHandler<TimeoutRetryEventArgs>? TimeoutRetry;

        private EventHandler<ITimeoutRetryEventArgs>? _interfaceTimeoutRetry;

        event EventHandler<ITimeoutRetryEventArgs>? IEncompassRestClient.TimeoutRetry
        {
            add
            {
                var result = _interfaceTimeoutRetry += value;
                if (result != null)
                {
                    TimeoutRetry += InterfaceTimeoutRetry;
                }
            }
            remove
            {
                var result = _interfaceTimeoutRetry -= value;
                if (result == null)
                {
                    TimeoutRetry -= InterfaceTimeoutRetry;
                }
            }
        }

        private void InterfaceTimeoutRetry(object sender, TimeoutRetryEventArgs e)
        {
            _interfaceTimeoutRetry?.Invoke(sender, e);
        }

        /// <inheritdoc/>
        public UndefinedCustomFieldHandling UndefinedCustomFieldHandling { get; set; }

        /// <summary>
        /// The Loans Apis.
        /// </summary>
        public Loans.Loans Loans
        {
            get
            {
                var loans = _loans;
                return loans ?? Interlocked.CompareExchange(ref _loans, (loans = new Loans.Loans(this)), null) ?? loans;
            }
        }

        ILoans IEncompassRestClient.Loans => Loans;

        /// <summary>
        /// The Schema Apis.
        /// </summary>
        public Schema.Schema Schema
        {
            get
            {
                var schema = _schema;
                return schema ?? Interlocked.CompareExchange(ref _schema, (schema = new Schema.Schema(this)), null) ?? schema;
            }
        }

        ISchema IEncompassRestClient.Schema => Schema;

        /// <summary>
        /// The Webhook Apis.
        /// </summary>
        public Webhook.Webhook Webhook
        {
            get
            {
                var webhook = _webhook;
                return webhook ?? Interlocked.CompareExchange(ref _webhook, (webhook = new Webhook.Webhook(this)), null) ?? webhook;
            }
        }

        IWebhook IEncompassRestClient.Webhook => Webhook;

        /// <summary>
        /// The Loan Pipeline Apis.
        /// </summary>
        public Pipeline Pipeline
        {
            get
            {
                var pipeline = _pipeline;
                return pipeline ?? Interlocked.CompareExchange(ref _pipeline, (pipeline = new Pipeline(this)), null) ?? pipeline;
            }
        }

        IPipeline IEncompassRestClient.Pipeline => Pipeline;

        /// <summary>
        /// The Loan Batch Update Apis.
        /// </summary>
        public BatchUpdate BatchUpdate
        {
            get
            {
                var batchUpdate = _batchUpdate;
                return batchUpdate ?? Interlocked.CompareExchange(ref _batchUpdate, (batchUpdate = new BatchUpdate(this)), null) ?? batchUpdate;
            }
        }

        IBatchUpdate IEncompassRestClient.BatchUpdate => BatchUpdate;

        /// <summary>
        /// The Contacts Apis.
        /// </summary>
        public Contacts.Contacts Contacts
        {
            get
            {
                var contacts = _contacts;
                return contacts ?? Interlocked.CompareExchange(ref _contacts, (contacts = new Contacts.Contacts(this)), null) ?? contacts;
            }
        }

        IContacts IEncompassRestClient.Contacts => Contacts;

        /// <summary>
        /// The Resource Lock Apis.
        /// </summary>
        public ResourceLocks.ResourceLocks ResourceLocks
        {
            get
            {
                var resourceLocks = _resourceLocks;
                return resourceLocks ?? Interlocked.CompareExchange(ref _resourceLocks, (resourceLocks = new ResourceLocks.ResourceLocks(this)), null) ?? resourceLocks;
            }
        }

        /// <summary>
        /// The Loan Folders Apis.
        /// </summary>
        public LoanFolders.LoanFolders LoanFolders
        {
            get
            {
                var loanFolders = _loanFolders;
                return loanFolders ?? Interlocked.CompareExchange(ref _loanFolders, (loanFolders = new LoanFolders.LoanFolders(this)), null) ?? loanFolders;
            }
        }

        ILoanFolders IEncompassRestClient.LoanFolders => LoanFolders;

        /// <summary>
        /// The Settings Apis.
        /// </summary>
        public Settings.Settings Settings
        {
            get
            {
                var settings = _settings;
                return settings ?? Interlocked.CompareExchange(ref _settings, (settings = new Settings.Settings(this)), null) ?? settings;
            }
        }

        ISettings IEncompassRestClient.Settings => Settings;

        /// <summary>
        /// The Services Apis.
        /// </summary>
        public Services.Services Services
        {
            get
            {
                var services = _services;
                return services ?? Interlocked.CompareExchange(ref _services, (services = new Services.Services(this)), null) ?? services;
            }
        }

        IServices IEncompassRestClient.Services => Services;

        /// <summary>
        /// The Company Apis.
        /// </summary>
        public Company.Company Company
        {
            get
            {
                var company = _company;
                return company ?? Interlocked.CompareExchange(ref _company, (company = new Company.Company(this)), null) ?? company;
            }
        }

        ICompany IEncompassRestClient.Company => Company;

        /// <summary>
        /// The Organizations Apis.
        /// </summary>
        public Organizations.Organizations Organizations
        {
            get
            {
                var organizations = _organizations;
                return organizations ?? Interlocked.CompareExchange(ref _organizations, (organizations = new Organizations.Organizations(this)), null) ?? organizations;
            }
        }

        IOrganizations IEncompassRestClient.Organizations => Organizations;

        /// <summary>
        /// The Calculators Apis.
        /// </summary>
        public Calculators.Calculators Calculators
        {
            get
            {
                var calculators = _calculators;
                return calculators ?? Interlocked.CompareExchange(ref _calculators, (calculators = new Calculators.Calculators(this)), null) ?? calculators;
            }
        }

        ICalculators IEncompassRestClient.Calculators => Calculators;

        /// <summary>
        /// The EFolder Apis.
        /// </summary>
        public EFolder.EFolder EFolder
        {
            get
            {
                var eFolder = _eFolder;
                return eFolder ?? Interlocked.CompareExchange(ref _eFolder, (eFolder = new EFolder.EFolder(this)), null) ?? eFolder;
            }
        }

        IEFolder IEncompassRestClient.EFolder => EFolder;

        /// <summary>
        /// V3 Loan Apis.
        /// </summary>
        public Loans.V3.LoansV3 LoansV3
        {
            get
            {
                var loans = _loansV3;
                return loans ?? Interlocked.CompareExchange(ref _loansV3, (loans = new Loans.V3.LoansV3(this)), null) ?? loans;
            }
        }

        Loans.V3.ILoansV3 IEncompassRestClient.LoansV3 => LoansV3;

        ResourceLocks.IResourceLocks IEncompassRestClient.ResourceLocks => ResourceLocks;

        /// <inheritdoc/>
        public CommonCache CommonCache { get; }

        internal HttpClient HttpClient
        {
            get
            {
                var httpClient = _httpClient;
                if (httpClient == null)
                {
                    httpClient = new HttpClient(new RetryHandler(this, _tokenInitializer != null, _primaryHandler))
                    {
                        Timeout = Timeout
                    };
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(AccessToken.Type, AccessToken.Token);
                    httpClient = Interlocked.CompareExchange(ref _httpClient, httpClient, null) ?? httpClient;
                }
                return httpClient;
            }
        }

        /// <summary>
        /// A base Api client for use when Apis aren't supported directly.
        /// </summary>
        public BaseApiClient BaseApiClient
        {
            get
            {
                var baseApiClient = _baseApiClient;
                return baseApiClient ?? Interlocked.CompareExchange(ref _baseApiClient, (baseApiClient = new BaseApiClient(this)), null) ?? baseApiClient;
            }
        }

        IBaseApiClient IEncompassRestClient.BaseApiClient => BaseApiClient;

        /// <inheritdoc/>
        public string BaseAddress
        {
            get => _baseAddress;
            set => _baseAddress = NormalizeBaseAddress(value);
        }

        internal static string NormalizeBaseAddress(string? baseAddress)
        {
            if (string.IsNullOrWhiteSpace(baseAddress))
            {
                return "https://api.elliemae.com/";
            }
            return baseAddress!.EndsWith("/", StringComparison.Ordinal) ? baseAddress! : baseAddress + "/";
        }
        #endregion

        /// <summary>
        /// An event that occurs when an Api response is received.
        /// </summary>
        public event EventHandler<ApiResponseEventArgs>? ApiResponse;

        private EventHandler<IApiResponseEventArgs>? _interfaceApiResponse;

        event EventHandler<IApiResponseEventArgs>? IEncompassRestClient.ApiResponse
        {
            add
            {
                var result = _interfaceApiResponse += value;
                if (result != null)
                {
                    ApiResponse += InterfaceApiResponse;
                }
            }
            remove
            {
                var result = _interfaceApiResponse -= value;
                if (result == null)
                {
                    ApiResponse -= InterfaceApiResponse;
                }
            }
        }

        private void InterfaceApiResponse(object sender, ApiResponseEventArgs e)
        {
            _interfaceApiResponse?.Invoke(sender, e);
        }
        
        internal void InvokeApiResponse(HttpResponseMessage response)
        {
            ApiResponse?.Invoke(this, new ApiResponseEventArgs(response));
        }

        internal void InvokeTimeoutRetry(HttpRequestMessage request, HttpResponseMessage response, int retryCount)
        {
            TimeoutRetry?.Invoke(this, new TimeoutRetryEventArgs(request, response, retryCount));
        }

        internal EncompassRestClient(ClientParameters parameters, Func<TokenCreator, Task<string>>? tokenInitializer = null)
        {
            Timeout = parameters.Timeout > TimeSpan.Zero ? parameters.Timeout : TimeSpan.FromSeconds(100);
            _timeoutRetryCount = parameters.TimeoutRetryCount;
            AccessToken = new AccessToken(parameters.ApiClientId, parameters.ApiClientSecret, this);
            _tokenInitializer = tokenInitializer;
            ApiResponse = parameters.ApiResponse;
            CommonCache = (parameters.CommonCache ??= new CommonCache());
            UndefinedCustomFieldHandling = parameters.UndefinedCustomFieldHandling;
            BaseAddress = NormalizeBaseAddress(parameters.BaseAddress);
        }

        /// <summary>
        /// Creates a client that sends requests through HTTP clients supplied by the caller, typically <see cref="System.Net.Http.IHttpClientFactory"/>.
        /// The API client is expected to apply the bearer token and retry policy itself.
        /// </summary>
        internal EncompassRestClient(ClientParameters parameters, HttpClient httpClient, HttpClient tokenHttpClient, HttpClient uploadHttpClient)
            : this(parameters, null)
        {
            _httpClient = httpClient;
            _uploadHttpClient = uploadHttpClient;
            _usesExternalHttpPipeline = true;
            AccessToken.UseHttpClient(tokenHttpClient);
        }

        internal void SetPrimaryHandler(HttpMessageHandler handler)
        {
            if (_httpClient != null)
            {
                throw new InvalidOperationException("The HTTP client has already been created.");
            }
            _primaryHandler = handler;
        }

        internal void SetUploadHandler(HttpMessageHandler handler)
        {
            if (_uploadHttpClient != null)
            {
                throw new InvalidOperationException("The upload HTTP client has already been created.");
            }
            _uploadHandler = handler;
        }

        internal HttpClient UploadHttpClient
        {
            get
            {
                var uploadClient = _uploadHttpClient;
                if (uploadClient != null)
                {
                    return uploadClient;
                }

                var ownsHandler = _uploadHandler == null;
                var created = new HttpClient(_uploadHandler ?? new HttpClientHandler(), ownsHandler)
                {
                    Timeout = Timeout
                };
                var existing = Interlocked.CompareExchange(ref _uploadHttpClient, created, null);
                if (existing != null)
                {
                    created.Dispose();
                    return existing;
                }
                return created;
            }
        }

#if IASYNC_DISPOSABLE
        /// <summary>
        /// Revokes the current access token and disposes of the client object asynchronously.
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync()
        {
            if (!_usesExternalHttpPipeline)
            {
                await AccessToken.RevokeAsync().ConfigureAwait(false);
            }
            Dispose();
        }
#endif

        /// <summary>
        /// Disposes of the client object. A client created by <c>AddEncompassRest</c> does not dispose the factory-owned HTTP clients.
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1)
            {
                return;
            }
            _eFolder?.Dispose();
            if (!_usesExternalHttpPipeline)
            {
                AccessToken.Dispose();
                _httpClient?.Dispose();
                _uploadHttpClient?.Dispose();
            }
        }

        internal sealed class RetryHandler : DelegatingHandler
        {
            private readonly EncompassRestClient _client;
            private readonly bool _retryOnUnauthorized;
            private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1);

            public RetryHandler(EncompassRestClient client, bool retryOnUnauthorized, HttpMessageHandler? innerHandler = null)
                : base(innerHandler ?? new HttpClientHandler())
            {
                _client = client;
                _retryOnUnauthorized = retryOnUnauthorized;
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var response = await SendRequestAsync(request, cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    switch (response.StatusCode)
                    {
                        case HttpStatusCode.Unauthorized:
                            if (_retryOnUnauthorized)
                            {
                                await _semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
                                try
                                {
                                    if (string.Equals(request.Headers.Authorization.Parameter, _client.AccessToken.Token, StringComparison.Ordinal))
                                    {
                                        _client.AccessToken.Token = await _client._tokenInitializer!(new TokenCreator(_client, cancellationToken)).ConfigureAwait(false);
                                        _client.HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(_client.AccessToken.Type, _client.AccessToken.Token);
                                    }
                                }
                                finally
                                {
                                    _semaphoreSlim.Release();
                                }
                                request.Headers.Authorization = _client.HttpClient.DefaultRequestHeaders.Authorization;
                                response = await SendRequestAsync(request, cancellationToken).ConfigureAwait(false);
                            }
                            break;
                        case HttpStatusCode.GatewayTimeout:
                            var retryCount = 0;
                            while (response.StatusCode == HttpStatusCode.GatewayTimeout && retryCount < _client.TimeoutRetryCount)
                            {
                                ++retryCount;
                                _client.TimeoutRetry?.Invoke(_client, new TimeoutRetryEventArgs(request, response, retryCount));
                                response = await SendRequestAsync(request, cancellationToken).ConfigureAwait(false);
                            }
                            break;
                    }
                }
                return response;
            }

            private async Task<HttpResponseMessage> SendRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
                _client.InvokeApiResponse(response);
                return response;
            }
        }
    }
}