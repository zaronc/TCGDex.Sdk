using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace TCGDex.Sdk.Caching
{
    internal class InMemoryApiCache : IApiCache, IDisposable
    {
        private readonly MemoryCache _cache = new MemoryCache(new MemoryCacheOptions());
        
        public Task<T> GetAsync<T>(string key)
        {
            _cache.TryGetValue(key, out T value);
            return Task.FromResult(value);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan ttl)
        {
            _cache.Set(key, value, ttl);
            return Task.CompletedTask;
        }

        public void Dispose() => _cache.Dispose();
    }
}