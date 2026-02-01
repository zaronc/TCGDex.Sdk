using TCGDex.Sdk;
using TCGDex.Sdk.Statics;

namespace ConsoleApp_Net10
{
    public class Application
    {
        private readonly ITcgDexClient _tcgDexClient;

        public Application(ITcgDexClient tcgDexClient)
        {
            _tcgDexClient = tcgDexClient;
        }

        public async Task Run()
        {
            var queryOps = new QueryOperations()
                .Filter("hp", "200", FilterType.Gte);
            var test = await _tcgDexClient.GetCards(queryOps);
            Console.WriteLine($"Found {test?.Length} cards");
            test = await _tcgDexClient.GetCards(queryOps);
        }
    }
}
