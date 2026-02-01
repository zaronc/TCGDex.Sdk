using TCGDex.Sdk.Caching;

namespace TCGDex.Sdk
{
    public class TcgDexConfiguration
    {
        public string Language { get; set; } = "en";
        public string BaseApiUri { get; set; } = "https://api.tcgdex.net/v2";
        
        public IApiCache ApiCacheProvider { get; set; } = new InMemoryApiCache();
        
        /// <summary>
        /// Cache TTL in minutes
        /// </summary>
        public int CacheTtl { get; set; } = 60; 
    }
}