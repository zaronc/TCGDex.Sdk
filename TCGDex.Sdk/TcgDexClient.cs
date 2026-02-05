using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using TCGDex.Sdk.Caching;
using TCGDex.Sdk.Exceptions;
using TCGDex.Sdk.Models;
using TCGDex.Sdk.Statics;

namespace TCGDex.Sdk
{
    public class TcgDexClient : ITcgDexClient
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TcgDexConfiguration _dexConfiguration;
        private readonly IApiCache _cache;

        public TcgDexClient(IHttpClientFactory httpClientFactory, TcgDexConfiguration dexConfiguration)
        {
            _httpClientFactory = httpClientFactory;
            _dexConfiguration = dexConfiguration;
            _cache = dexConfiguration.ApiCacheProvider;
        }

        private async Task<T> Get<T>(string endpoint, QueryOperations queryOperations = null, params string [] parameters)
        {
            try
            {
                var jsonSettings = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
    
                var completeUrl = $"{_dexConfiguration.BaseApiUri}/{_dexConfiguration.Language}/{endpoint}/";
                if(parameters.Any())
                    completeUrl += string.Join("/", parameters);
            
                if (queryOperations != null)
                {
                    completeUrl += queryOperations.BuildQueryString();
                }
                
                var cacheHit = await _cache.GetAsync<T>(completeUrl);
                if (cacheHit != null)
                    return cacheHit;
            
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(completeUrl);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new TcgDexNotFoundException($"Resource not found: {endpoint}.");
                }

                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<T>(content, jsonSettings);

                await _cache.SetAsync(completeUrl, result, TimeSpan.FromMinutes(_dexConfiguration.CacheTtl));
                return result;
            }
            catch (Exception e)
            {
                throw new TcgDexApiServiceException($"An error occurred while calling TcgDex API: {e.Message}.", e);
            }
        }

        public async Task<byte[]> DownloadImage(string baseUrl, ImageType imageType, ImageExtension imageExtension = ImageExtension.PNG, ImageQuality imageQuality = ImageQuality.HIGH)
        {
            var client = _httpClientFactory.CreateClient();
            var completeUrl = $"{baseUrl}";
            switch (imageType)
            {
                case ImageType.CardImage:
                    completeUrl += $"/{imageQuality.ToString().ToLower()}.{imageExtension.ToString().ToLower()}";
                    break;
                case ImageType.Logo:
                case ImageType.Symbol:
                    completeUrl += $".{imageExtension}";
                    break;
            }
        
            var imageBytes = await client.GetByteArrayAsync(completeUrl);

            return imageBytes;
        }

        public Task<CardBrief[]> GetCards(QueryOperations queryOperations = null) => Get<CardBrief[]>("cards", queryOperations);

        public Task<Card> GetCard(string cardId) => Get<Card>("cards", null, cardId);

        public Task<Card> GetCard(string setId, string cardId) => Get<Card>("sets", null, setId, cardId);

        public Task<SetBrief[]> GetSets(QueryOperations queryOperations = null) => Get<SetBrief[]>("sets", queryOperations);

        public Task<Set> GetSet(string set) => Get<Set>("sets", null, set);

        public Task<SerieBrief[]> GetSeries(QueryOperations queryOperations = null) => Get<SerieBrief[]>("series", queryOperations);

        public Task<Serie> GetSerie(string serie) => Get<Serie>("series", null, serie);

        public Task<string[]> GetVariants(QueryOperations queryOperations = null) => Get<string[]>("variants", queryOperations);

        public Task<StringEndpoint> GetVariant(string variant) => Get<StringEndpoint>("variants", null, variant);

        public Task<string[]> GetTrainerTypes() => Get<string[]>("trainer-types");

        public Task<StringEndpoint> GetTrainerType(string type) => Get<StringEndpoint>("trainer-types", null, type);

        public Task<string[]> GetSuffixes() => Get<string[]>("suffixes");

        public Task<StringEndpoint> GetSuffix(string suffix) => Get<StringEndpoint>("suffixes", null, suffix);

        public Task<string[]> GetStages() => Get<string[]>("stages");

        public Task<StringEndpoint> GetStage(string stage) => Get<StringEndpoint>("stages", null, stage);

        public Task<string[]> GetRegulationMarks() => Get<string[]>("regulation-marks");

        public Task<StringEndpoint> GetRegulationMark(string regulationMark) =>
            Get<StringEndpoint>("regulation-marks", null, regulationMark);

        public Task<string[]> GetEnergyTypes() => Get<string[]>("energy-types");

        public Task<StringEndpoint> GetEnergyType(string energyType) => Get<StringEndpoint>("energy-types", null, energyType);

        public Task<int[]> GetDexIds(QueryOperations queryOperations = null) => Get<int[]>("dex-ids", queryOperations);

        public Task<StringEndpoint> GetDexId(int dexId) => Get<StringEndpoint>("dex-ids", null, dexId.ToString());

        public Task<string[]> GetTypes() => Get<string[]>("types");

        public Task<StringEndpoint> GetType(string type) => Get<StringEndpoint>("types", null, type);

        public Task<string[]> GetCategories() => Get<string[]>("categories");

        public Task<StringEndpoint> GetCategory(string category) => Get<StringEndpoint>("categories", null, category);

        public Task<int[]> GetRetreats() => Get<int[]>("retreats");

        public Task<StringEndpoint> GetRetreat(int retreat) => Get<StringEndpoint>("retreats", null, retreat.ToString());

        public Task<string[]> GetRarities() => Get<string[]>("rarities");

        public Task<StringEndpoint> GetRarity(string rarity) => Get<StringEndpoint>("rarities", null, rarity);

        public Task<string[]> GetIllustrators(QueryOperations queryOperations = null) => Get<string[]>("illustrators", queryOperations);

        public Task<StringEndpoint> GetIllustrator(string illustrator) =>
            Get<StringEndpoint>("illustrators", null, illustrator);

        public Task<int[]> GetHPs() => Get<int[]>("hp");

        public Task<StringEndpoint> GetHP(int hp) => Get<StringEndpoint>("hp", null, hp.ToString());
    }
}