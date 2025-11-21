using System;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Utility
{
    /// <summary>
    /// Provides methods for retrieving, setting and removing cached values.
    /// </summary>
    /// <remarks>
    /// Implementations are responsible for storing values identified by a string key
    /// and honoring an optional expiration. Implementations may be in-memory, distributed,
    /// or any other caching store.
    /// </remarks>
    public interface ICacheService
    {
        /// <summary>
        /// Gets a value from the cache by the specified <paramref name="key"/>, or fetches it
        /// using the provided <paramref name="fetch"/> function if the value is not present.
        /// The fetched value is stored in the cache with the optional <paramref name="expiration"/>.
        /// </summary>
        /// <typeparam name="T">The type of the cached value.</typeparam>
        /// <param name="key">The cache key to retrieve or set.</param>
        /// <param name="fetch">An asynchronous function that produces the value if it is not cached.</param>
        /// <param name="expiration">An optional timespan after which the cached entry expires.</param>
        /// <returns>
        /// A task that resolves to the value retrieved from cache or produced by <paramref name="fetch"/>.
        /// </returns>
        Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> fetch, TimeSpan? expiration = null);

        /// <summary>
        /// Stores the specified <paramref name="value"/> in the cache under the given <paramref name="key"/>.
        /// </summary>
        /// <typeparam name="T">The type of the value to store.</typeparam>
        /// <param name="key">The cache key under which to store the value.</param>
        /// <param name="value">The value to store in cache.</param>
        /// <param name="expiration">An optional timespan after which the cached entry expires.</param>
        /// <returns>A task that completes when the value has been stored.</returns>
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);

        /// <summary>
        /// Attempts to get a value from the cache by the specified <paramref name="key"/>.
        /// </summary>
        /// <typeparam name="T">The expected type of the cached value.</typeparam>
        /// <param name="key">The cache key to retrieve.</param>
        /// <returns>
        /// A task that resolves to the cached value if present; otherwise <c>null</c> (or the default for the type).
        /// </returns>
        Task<T?> GetAsync<T>(string key);

        /// <summary>
        /// Removes the entry associated with the specified <paramref name="key"/> from the cache.
        /// </summary>
        /// <param name="key">The cache key to remove.</param>
        /// <returns>A task that completes when the removal is finished.</returns>
        Task RemoveAsync(string key);
    }
}
