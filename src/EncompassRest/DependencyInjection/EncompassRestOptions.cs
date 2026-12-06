using System;
using EncompassRest.Loans;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// How <see cref="IEncompassRestClientFactory"/> retrieves an access token.
    /// </summary>
    public enum EncompassAuthenticationFlow
    {
        /// <summary>
        /// Resource-owner password grant (<c>userId@encompass:instanceId</c>).
        /// </summary>
        ResourceOwnerPassword,
        /// <summary>
        /// Client-credentials grant for an API user or partner integration.
        /// </summary>
        ClientCredentials
    }

    /// <summary>
    /// Options for <c>AddEncompassRest</c>. Bind from configuration section <see cref="DefaultSectionName"/>.
    /// </summary>
    public sealed class EncompassRestOptions
    {
        /// <summary>
        /// Default configuration section name.
        /// </summary>
        public const string DefaultSectionName = "EncompassRest";

        /// <summary>
        /// Named <see cref="System.Net.Http.IHttpClientFactory"/> client used for Encompass API calls.
        /// </summary>
        public const string HttpClientName = "EncompassRest";

        /// <summary>
        /// Named <see cref="System.Net.Http.IHttpClientFactory"/> client used for token calls.
        /// </summary>
        public const string TokenHttpClientName = "EncompassRest.Token";

        /// <summary>
        /// The API client id.
        /// </summary>
        public string ApiClientId { get; set; } = string.Empty;

        /// <summary>
        /// The API client secret.
        /// </summary>
        public string ApiClientSecret { get; set; } = string.Empty;

        /// <summary>
        /// Encompass instance id. Required for both password and client-credentials grants.
        /// </summary>
        public string? InstanceId { get; set; }

        /// <summary>
        /// Encompass user id. Required for <see cref="EncompassAuthenticationFlow.ResourceOwnerPassword"/>.
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// Encompass user password. Required for <see cref="EncompassAuthenticationFlow.ResourceOwnerPassword"/>.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// OAuth scope sent with the client-credentials grant. Defaults to <c>lp</c>.
        /// </summary>
        public string ClientCredentialsScope { get; set; } = "lp";

        /// <summary>
        /// When null, password grant is used when <see cref="UserId"/> and <see cref="Password"/> are set; otherwise client credentials.
        /// </summary>
        public EncompassAuthenticationFlow? AuthenticationFlow { get; set; }

        /// <summary>
        /// API base address. Defaults to <c>https://api.elliemae.com/</c>.
        /// </summary>
        public string BaseAddress { get; set; } = "https://api.elliemae.com/";

        /// <summary>
        /// Time before API requests are considered timed out. Default is 100 seconds.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);

        /// <summary>
        /// Gateway-timeout retries. Valid range is 0 through 3.
        /// </summary>
        public int TimeoutRetryCount { get; set; }

        /// <summary>
        /// When the custom field cache is initialized.
        /// </summary>
        public CacheInitialization CustomFieldsCacheInitialization { get; set; }

        /// <summary>
        /// When the standard field cache is refreshed.
        /// </summary>
        public CacheInitialization StandardFieldsCacheInitialization { get; set; }

        /// <summary>
        /// How undefined custom fields are handled.
        /// </summary>
        public UndefinedCustomFieldHandling UndefinedCustomFieldHandling { get; set; }

        internal EncompassAuthenticationFlow ResolveAuthenticationFlow()
        {
            if (AuthenticationFlow.HasValue)
            {
                return AuthenticationFlow.Value;
            }
            if (!string.IsNullOrEmpty(UserId) && !string.IsNullOrEmpty(Password))
            {
                return EncompassAuthenticationFlow.ResourceOwnerPassword;
            }
            return EncompassAuthenticationFlow.ClientCredentials;
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(ApiClientId))
            {
                throw new InvalidOperationException($"{nameof(EncompassRestOptions)}.{nameof(ApiClientId)} is required.");
            }
            if (string.IsNullOrWhiteSpace(ApiClientSecret))
            {
                throw new InvalidOperationException($"{nameof(EncompassRestOptions)}.{nameof(ApiClientSecret)} is required.");
            }
            if (string.IsNullOrWhiteSpace(InstanceId))
            {
                throw new InvalidOperationException($"{nameof(EncompassRestOptions)}.{nameof(InstanceId)} is required.");
            }
            if (ResolveAuthenticationFlow() == EncompassAuthenticationFlow.ResourceOwnerPassword)
            {
                if (string.IsNullOrWhiteSpace(UserId) || string.IsNullOrWhiteSpace(Password))
                {
                    throw new InvalidOperationException($"{nameof(EncompassRestOptions)}.{nameof(UserId)} and {nameof(Password)} are required for the resource-owner password grant.");
                }
            }
            if (TimeoutRetryCount < 0 || TimeoutRetryCount > 3)
            {
                throw new InvalidOperationException($"{nameof(EncompassRestOptions)}.{nameof(TimeoutRetryCount)} must be between 0 and 3.");
            }
        }
    }
}
