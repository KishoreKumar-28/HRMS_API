using HRMS_Application.Interfaces.Utility;
using Microsoft.Extensions.Caching.Memory;

namespace HRMS_Application.Services.Utility
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;

        public MemoryCacheService(IMemoryCache memoryCache) 
        {
            _cache = memoryCache;
        }

        public Task<T?> GetAsync<T>(string key)
        {
            throw new NotImplementedException();
        }

        public Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> fetch, TimeSpan? expiration = null)
        {
            throw new NotImplementedException();
        }

        public Task RemoveAsync(string key)
        {
            throw new NotImplementedException();
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            throw new NotImplementedException();
        }
    }
}
