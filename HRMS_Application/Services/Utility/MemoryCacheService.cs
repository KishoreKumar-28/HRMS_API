using HRMS_Application.Configuration.Options;
using HRMS_Application.Interfaces.Utility;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace HRMS_Application.Services.Utility
{
    /// <inheritdoc />
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private readonly CacheConfiguration _cacheConfig;

        public MemoryCacheService(IMemoryCache memoryCache, IOptions<CacheConfiguration> cacheConfig) 
        {
            _cache = memoryCache;
            _cacheConfig = cacheConfig.Value;
        }

        public Task<T?> GetAsync<T>(string key)
        {
            _cache.TryGetValue(key, out T? value);
            return Task.FromResult(value);
        }

        public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> fetch, TimeSpan? expiration = null)
        {
            if (_cache.TryGetValue(key, out T? cachedValue))
            {
                return cachedValue!;
            }

            var value = await fetch();
            await SetAsync(key, value, expiration);
            return value;
        }

        public Task RemoveAsync(string key)
        {
            _cache.Remove(key);
            return Task.CompletedTask;
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            var cacheEntryOptions = CreateCacheEntryOptions(expiration);
            _cache.Set(key, value, cacheEntryOptions);
            return Task.CompletedTask;
        }

        private MemoryCacheEntryOptions CreateCacheEntryOptions(TimeSpan? expiration)
        {
            var options = new MemoryCacheEntryOptions();

            // If a specific expiration is provided, use it for absolute expiration
            if (expiration.HasValue)
            {
                options.AbsoluteExpirationRelativeToNow = expiration.Value;
            }
            else
            {
                // Use configured defaults
                if (_cacheConfig.DefaultAbsoluteExpiration.HasValue)
                {
                    options.AbsoluteExpirationRelativeToNow = _cacheConfig.DefaultAbsoluteExpiration.Value;
                }

                if (_cacheConfig.DefaultSlidingExpiration.HasValue)
                {
                    options.SlidingExpiration = _cacheConfig.DefaultSlidingExpiration.Value;
                }
            }

            return options;
        }
    }
}
