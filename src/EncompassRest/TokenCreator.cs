using System;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Utilities;

namespace EncompassRest
{
    /// <summary>
    /// Class to retrieve an access token.
    /// </summary>
    public sealed class TokenCreator
    {
        private readonly EncompassRestClient _client;

        /// <summary>
        /// The request <see cref="CancellationToken"/> is automatically applied to uses of this class.
        /// </summary>
        public CancellationToken RequestCancellationToken { get; }

        internal TokenCreator(EncompassRestClient client, CancellationToken requestCancellationToken)
        {
            _client = client;
            RequestCancellationToken = requestCancellationToken;
        }

        /// <summary>
        /// Retrieves an access token from user credentials.
        /// </summary>
        /// <param name="instanceId">The encompass instance id.</param>
        /// <param name="userId">The encompass user id.</param>
        /// <param name="password">The encompass user password.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        public Task<string> FromUserCredentialsAsync(string instanceId, string userId, string password, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(instanceId, nameof(instanceId));
            Preconditions.NotNullOrEmpty(userId, nameof(userId));
            Preconditions.NotNullOrEmpty(password, nameof(password));

            return _client.AccessToken.GetTokenFromUserCredentialsAsync(instanceId, userId, password, nameof(FromUserCredentialsAsync), CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, RequestCancellationToken).Token);
        }

        /// <summary>
        /// Retrieves an access token from an authorization code.
        /// </summary>
        /// <param name="redirectUri">The redirect uri associated with the authorization code.</param>
        /// <param name="authorizationCode">The authorization code to use.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        public Task<string> FromAuthorizationCodeAsync(string redirectUri, string authorizationCode, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(redirectUri, nameof(redirectUri));
            Preconditions.NotNullOrEmpty(authorizationCode, nameof(authorizationCode));

            return _client.AccessToken.GetTokenFromAuthorizationCodeAsync(redirectUri, authorizationCode, nameof(FromAuthorizationCodeAsync), CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, RequestCancellationToken).Token);
        }

        /// <summary>
        /// Retrieves an access token with the ISV client-credentials grant. Scope is <c>lp</c>.
        /// </summary>
        /// <param name="instanceId">The Encompass instance id, for example <c>BE1111234</c>.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        /// <remarks>See <see href="https://developer.icemortgagetechnology.com/developer-connect/docs/authentication">Authorization</see>.</remarks>
        public Task<string> FromClientCredentialsAsync(string instanceId, CancellationToken cancellationToken = default) => FromClientCredentialsAsync(instanceId, "lp", cancellationToken);

        /// <summary>
        /// Retrieves an access token with the ISV client-credentials grant and the supplied scope.
        /// </summary>
        /// <param name="instanceId">The Encompass instance id, for example <c>BE1111234</c>.</param>
        /// <param name="scope">The token scope. Encompass requires <c>lp</c> for the Lending Platform.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns></returns>
        public Task<string> FromClientCredentialsAsync(string instanceId, string scope, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(instanceId, nameof(instanceId));
            Preconditions.NotNullOrEmpty(scope, nameof(scope));

            return _client.AccessToken.GetTokenFromClientCredentialsAsync(instanceId, scope, nameof(FromClientCredentialsAsync), CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, RequestCancellationToken).Token);
        }
    }
}