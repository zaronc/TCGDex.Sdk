using ConsoleApp_Net10;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TCGDex.Sdk;

var host = new HostBuilder()
    .ConfigureServices((hostContext, services) =>
    {
        services.AddSingleton(new TcgDexConfiguration
        {
            Language = "en",
            BaseApiUri = "https://api.tcgdex.net/v2"
        });

        services.AddHttpClient();
        services.AddScoped<ITcgDexClient, TcgDexClient>();
        services.AddTransient<Application>();
    })
    .Build();

// Run the application
var app = host.Services.GetRequiredService<Application>();
await app.Run();