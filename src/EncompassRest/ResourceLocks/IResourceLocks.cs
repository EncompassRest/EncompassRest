using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EncompassRest.ResourceLocks
{
    /// <summary>
    /// The Resource Lock Apis.
    /// </summary>
    public interface IResourceLocks : IApiObject
    {
        /// <summary>Gets a resource lock from a populated lock object.</summary>
        Task<ResourceLock> GetResourceLockAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);

        /// <summary>Gets a resource lock.</summary>
        Task<ResourceLock> GetResourceLockAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);

        /// <summary>Gets a resource lock.</summary>
        Task<ResourceLock> GetResourceLockAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default);

        /// <summary>Gets a resource lock as raw JSON.</summary>
        Task<string> GetResourceLockRawAsync(string lockId, string queryString, CancellationToken cancellationToken = default);

        /// <summary>Lists resource locks for a resource.</summary>
        Task<List<ResourceLock>> GetResourceLocksAsync(string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);

        /// <summary>Lists resource locks for a resource.</summary>
        Task<List<ResourceLock>> GetResourceLocksAsync(string resourceId, string resourceType, CancellationToken cancellationToken = default);

        /// <summary>Lists resource locks as raw JSON.</summary>
        Task<string> GetResourceLocksRawAsync(string queryString, CancellationToken cancellationToken = default);

        /// <summary>Locks a resource.</summary>
        Task<string> LockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);

        /// <summary>Locks a resource.</summary>
        Task<string> LockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default);

        /// <summary>Locks a resource and optionally populates the lock object from the response.</summary>
        Task<string> LockResourceAsync(ResourceLock resourceLock, bool force, bool populate, CancellationToken cancellationToken = default);

        /// <summary>Locks a resource.</summary>
        Task<string> LockResourceAsync(ResourceLockType lockType, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default);

        /// <summary>Locks a resource.</summary>
        Task<string> LockResourceAsync(string lockType, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default);

        /// <summary>Locks a resource from raw JSON.</summary>
        Task<string> LockResourceRawAsync(string resourceLock, string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource when the caller owns the lock.</summary>
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource.</summary>
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource when the caller owns the lock.</summary>
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource.</summary>
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource when the caller owns the lock.</summary>
        Task<bool> TryUnlockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource.</summary>
        Task<bool> TryUnlockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource when the caller owns the lock.</summary>
        Task UnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource.</summary>
        Task UnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource when the caller owns the lock.</summary>
        Task UnlockResourceAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource.</summary>
        Task UnlockResourceAsync(string lockId, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource when the caller owns the lock.</summary>
        Task UnlockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);

        /// <summary>Unlocks a resource.</summary>
        Task UnlockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default);
    }
}
