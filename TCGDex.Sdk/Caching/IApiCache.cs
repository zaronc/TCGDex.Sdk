using System;
using System.Threading.Tasks;

namespace TCGDex.Sdk.Caching
{
    public interface IApiCache
    {
        Task<T> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan ttl);
    }
}