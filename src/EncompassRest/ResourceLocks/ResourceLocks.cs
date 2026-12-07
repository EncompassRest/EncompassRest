using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Utilities;
using EnumsNET;

namespace EncompassRest.ResourceLocks
{
    /// <summary>
    /// The Resource Lock Apis. See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/get-resource-locks">Resource Locks</see>.
    /// </summary>
    public sealed class ResourceLocks : ApiObject, IResourceLocks
    {
        internal ResourceLocks(EncompassRestClient client)
            : base(client, "encompass/v1/resourceLocks")
        {
        }

        /// <inheritdoc/>
        public Task<ResourceLock> GetResourceLockAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(resourceLock, nameof(resourceLock));
            Preconditions.NotNull(resourceLock, $"{nameof(resourceLock)}.{nameof(resourceLock.Resource)}");

            return GetResourceLockAsync(resourceLock.Id!, resourceLock.Resource!.EntityId!, resourceLock.Resource.EntityType!, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<ResourceLock> GetResourceLockAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default) => GetResourceLockAsync(lockId, resourceId, resourceType.Validate(nameof(resourceType)).GetName()!, cancellationToken);

        /// <inheritdoc/>
        public Task<ResourceLock> GetResourceLockAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(lockId, nameof(lockId));
            Preconditions.NotNullOrEmpty(resourceId, nameof(resourceId));
            Preconditions.NotNullOrEmpty(resourceType, nameof(resourceType));

            var queryParameters = new QueryParameters(
                new QueryParameter("resourceType", resourceType),
                new QueryParameter("resourceId", resourceId));

            return GetAsync<ResourceLock>(lockId, queryParameters.ToString(), nameof(GetResourceLockAsync), lockId, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> GetResourceLockRawAsync(string lockId, string queryString, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(lockId, nameof(lockId));
            Preconditions.NotNullOrEmpty(queryString, nameof(queryString));

            return GetRawAsync(lockId, queryString, nameof(GetResourceLockRawAsync), lockId, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<List<ResourceLock>> GetResourceLocksAsync(string resourceId, EntityType resourceType, CancellationToken cancellationToken = default) => GetResourceLocksAsync(resourceId, resourceType.Validate(nameof(resourceType)).GetName()!, cancellationToken);

        /// <inheritdoc/>
        public Task<List<ResourceLock>> GetResourceLocksAsync(string resourceId, string resourceType, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(resourceId, nameof(resourceId));
            Preconditions.NotNullOrEmpty(resourceType, nameof(resourceType));

            var queryParameters = new QueryParameters(
                new QueryParameter("resourceType", resourceType),
                new QueryParameter("resourceId", resourceId));

            return GetAsync<List<ResourceLock>>(null, queryParameters.ToString(), nameof(GetResourceLocksAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> GetResourceLocksRawAsync(string queryString, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(queryString, nameof(queryString));

            return GetRawAsync(null, queryString, nameof(GetResourceLocksRawAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> LockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default) => LockResourceAsync(resourceLock, false, false, cancellationToken);

        /// <inheritdoc/>
        public Task<string> LockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default) => LockResourceAsync(resourceLock, force, false, cancellationToken);

        /// <inheritdoc/>
        public Task<string> LockResourceAsync(ResourceLock resourceLock, bool force, bool populate, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(resourceLock, nameof(resourceLock));

            var queryParameters = new QueryParameters();
            if (force)
            {
                queryParameters.Add("force", "true");
            }
            if (populate)
            {
                queryParameters.Add("view", "entity");
            }

            return PostPopulateDirtyAsync(null, queryParameters.ToString(), nameof(LockResourceAsync), resourceLock, populate, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> LockResourceAsync(ResourceLockType lockType, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default) =>
            LockResourceAsync(lockType.Validate(nameof(lockType)).GetValue()!, resourceId, resourceType.Validate(nameof(resourceType)).GetName()!, force, cancellationToken);

        /// <inheritdoc/>
        public Task<string> LockResourceAsync(string lockType, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(lockType, nameof(lockType));
            Preconditions.NotNullOrEmpty(resourceId, nameof(resourceId));
            Preconditions.NotNullOrEmpty(resourceType, nameof(resourceType));

            var resourceLock = new ResourceLock
            {
                LockType = lockType,
                Resource = new EntityReference(resourceId, resourceType)
            };

            return LockResourceAsync(resourceLock, force, false, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> LockResourceRawAsync(string resourceLock, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(resourceLock, nameof(resourceLock));

            return PostAsync(null, queryString, new JsonStringContent(resourceLock), nameof(LockResourceRawAsync), null, cancellationToken, ReadAsStringElseLocationFunc);
        }

        /// <inheritdoc/>
        public Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default) =>
            TryUnlockResourceAsync(lockId, resourceId, resourceType, false, cancellationToken);

        /// <inheritdoc/>
        public Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default) =>
            TryUnlockResourceAsync(lockId, resourceId, resourceType.Validate(nameof(resourceType)).GetName()!, force, cancellationToken);

        /// <inheritdoc/>
        public Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default) =>
            TryUnlockResourceAsync(lockId, resourceId, resourceType, false, cancellationToken);

        /// <inheritdoc/>
        public Task<bool> TryUnlockResourceAsync(string lockId, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(lockId, nameof(lockId));
            Preconditions.NotNullOrEmpty(resourceId, nameof(resourceId));
            Preconditions.NotNullOrEmpty(resourceType, nameof(resourceType));

            var queryParameters = new QueryParameters(
                new QueryParameter("resourceType", resourceType),
                new QueryParameter("resourceId", resourceId));
            if (force)
            {
                queryParameters.Add("force", "true");
            }

            return TryDeleteAsync(lockId, queryParameters.ToString(), cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryUnlockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default) => TryUnlockResourceAsync(resourceLock, false, cancellationToken);

        /// <inheritdoc/>
        public Task<bool> TryUnlockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(resourceLock, nameof(resourceLock));
            Preconditions.NotNull(resourceLock, $"{nameof(resourceLock)}.{nameof(resourceLock.Resource)}");

            return TryUnlockResourceAsync(resourceLock.Id!, resourceLock.Resource!.EntityId!, resourceLock.Resource.EntityType!, force, cancellationToken);
        }

        /// <inheritdoc/>
        public Task UnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, CancellationToken cancellationToken = default) =>
            UnlockResourceAsync(lockId, resourceId, resourceType, false, cancellationToken);

        /// <inheritdoc/>
        public Task UnlockResourceAsync(string lockId, string resourceId, EntityType resourceType, bool force, CancellationToken cancellationToken = default) =>
            UnlockResourceAsync(lockId, resourceId, resourceType.Validate(nameof(resourceType)).GetName()!, force, cancellationToken);

        /// <inheritdoc/>
        public Task UnlockResourceAsync(string lockId, string resourceId, string resourceType, CancellationToken cancellationToken = default) =>
            UnlockResourceAsync(lockId, resourceId, resourceType, false, cancellationToken);

        /// <inheritdoc/>
        public Task UnlockResourceAsync(string lockId, string resourceId, string resourceType, bool force, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(lockId, nameof(lockId));
            Preconditions.NotNullOrEmpty(resourceId, nameof(resourceId));
            Preconditions.NotNullOrEmpty(resourceType, nameof(resourceType));

            var queryParameters = new QueryParameters(
                new QueryParameter("resourceType", resourceType),
                new QueryParameter("resourceId", resourceId));
            if (force)
            {
                queryParameters.Add("force", "true");
            }

            return DeleteAsync(lockId, queryParameters.ToString(), cancellationToken);
        }

        /// <inheritdoc/>
        public Task UnlockResourceAsync(ResourceLock resourceLock, CancellationToken cancellationToken = default) => UnlockResourceAsync(resourceLock, false, cancellationToken);

        /// <inheritdoc/>
        public Task UnlockResourceAsync(ResourceLock resourceLock, bool force, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(resourceLock, nameof(resourceLock));
            Preconditions.NotNull(resourceLock, $"{nameof(resourceLock)}.{nameof(resourceLock.Resource)}");

            return UnlockResourceAsync(resourceLock.Id!, resourceLock.Resource!.EntityId!, resourceLock.Resource.EntityType!, force, cancellationToken);
        }
    }
}