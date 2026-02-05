using System.Threading.Tasks;
using TCGDex.Sdk.Models;
using TCGDex.Sdk.Statics;

namespace TCGDex.Sdk
{
    public interface ITcgDexClient
    {
        Task<byte[]> DownloadImage(string baseUrl, ImageType imageType, ImageExtension imageExtension = ImageExtension.PNG, ImageQuality imageQuality = ImageQuality.HIGH);
    
        Task<CardBrief[]> GetCards(QueryOperations queryOperations = null);
        Task<Card> GetCard(string cardId);
        Task<Card> GetCard(string setId, string cardId);
        Task<SetBrief[]> GetSets(QueryOperations queryOperations = null);
        Task<Set> GetSet(string set);
        Task<SerieBrief[]> GetSeries(QueryOperations queryOperations = null);
        Task<Serie> GetSerie(string serie);
        Task<string[]> GetVariants(QueryOperations queryOperations = null);
        Task<StringEndpoint> GetVariant(string variant);
        Task<string[]> GetTrainerTypes();
        Task<StringEndpoint> GetTrainerType(string type);
        Task<string[]> GetSuffixes();
        Task<StringEndpoint> GetSuffix(string suffix);
        Task<string[]> GetStages();
        Task<StringEndpoint> GetStage(string stage);
        Task<string[]> GetRegulationMarks();
        Task<StringEndpoint> GetRegulationMark(string regulationMark);
        Task<string[]> GetEnergyTypes();
        Task<StringEndpoint> GetEnergyType(string energyType);
        Task<int[]> GetDexIds(QueryOperations queryOperations = null);
        Task<StringEndpoint> GetDexId(int dexId);
        Task<string[]> GetTypes();
        Task<StringEndpoint> GetType(string type);
        Task<string[]> GetCategories();
        Task<StringEndpoint> GetCategory(string category);
        Task<int[]> GetRetreats();
        Task<StringEndpoint> GetRetreat(int retreat);
        Task<string[]> GetRarities();
        Task<StringEndpoint> GetRarity(string rarity);
        Task<string[]> GetIllustrators(QueryOperations queryOperations = null);
        Task<StringEndpoint> GetIllustrator(string illustrator);
        Task<int[]> GetHPs();
        Task<StringEndpoint> GetHP(int hp);
    }
}