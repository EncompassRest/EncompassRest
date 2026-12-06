#pragma warning disable CS1591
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
        Task<ResourceLock> GetResourceLockAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);
        Task<ResourceLock> GetResourceLockAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);
        Task<ResourceLock> GetResourceLockAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default);
        Task<string> GetResourceLockRawAsync(string lockId, string queryString, CancellationToken cancellationToken = default);
        Task<List<ResourceLock>> GetResourceLocksAsync(string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);
        Task<List<ResourceLock>> GetResourceLocksAsync(string resourceId, string resourceType, CancellationToken cancellationToken = default);
        Task<string> GetResourceLocksRawAsync(string queryString, CancellationToken cancellationToken = default);
        Task<string> LockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);
        Task<string> LockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default);
        Task<string> LockResourceAsync(ResourceLock resourceLock, bool force, bool populate, CancellationToken cancellationToken = default);
        Task<string> LockResourceAsync(ResourceLockType lockType, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default);
        Task<string> LockResourceAsync(string lockType, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default);
        Task<string> LockResourceRawAsync(string resourceLock, string? queryString = null, CancellationToken cancellationToken = default);
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default);
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default);
        Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default);
        Task<bool> TryUnlockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);
        Task<bool> TryUnlockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default);
        Task UnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default);
        Task UnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default);
        Task UnlockResourceAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default);
        Task UnlockResourceAsync(string lockId, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default);
        Task UnlockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default);
        Task UnlockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default);
    }
}
