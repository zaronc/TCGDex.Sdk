using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using TCGDex.Sdk;
using TCGDex.Sdk.Caching;

namespace TestProject1;

public class TestFixture : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    public ITcgDexClient TcgDexClient { get; }
    public TcgDexConfiguration Configuration { get; }

    public TestFixture()
    {
        // Set up dependency injection
        var services = new ServiceCollection();

        // Register services
        services.AddHttpClient();
        services.AddSingleton(new TcgDexConfiguration());
        services.AddSingleton<ITcgDexClient, TcgDexClient>();

        _serviceProvider = services.BuildServiceProvider();
        TcgDexClient = _serviceProvider.GetRequiredService<ITcgDexClient>();
    }

    public void Dispose()
    {
        _serviceProvider?.Dispose();
    }
}