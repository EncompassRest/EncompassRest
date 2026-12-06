using System.Threading;
using System.Threading.Tasks;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Creates authenticated <see cref="IEncompassRestClient"/> instances from <see cref="EncompassRestOptions"/>.
    /// </summary>
    public interface IEncompassRestClientFactory
    {
        /// <summary>
        /// Returns the shared client, creating it on first use and retrieving an access token before the task completes.
        /// </summary>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns></returns>
        Task<IEncompassRestClient> CreateClientAsync(CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Returns the shared client registered by <c>AddEncompassRest</c>, creating it on first use.
    /// </summary>
    public interface IEncompassRestClientProvider
    {
        /// <summary>
        /// Returns the shared client. The first call retrieves an access token. Resolving <see cref="IEncompassRestClient"/> does not block and does not call Encompass.
        /// </summary>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns></returns>
        Task<IEncompassRestClient> GetClientAsync(CancellationToken cancellationToken = default);
    }
}
