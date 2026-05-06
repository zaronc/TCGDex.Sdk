using ConsoleApp_Net10;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TCGDex.Sdk;
using TCGDex.Sdk.Extensions.DependencyInjection;

var host = new HostBuilder()
    .ConfigureServices((hostContext, services) =>
    {
        services.AddTcgDex(options => new TcgDexConfiguration
        {
            Language = "en",
            BaseApiUri = "https://api.tcgdex.net/v2",
            CacheTtl = 60
        });
        
        services.AddTransient<Application>();
    })
    .Build();

// Run the application
var app = host.Services.GetRequiredService<Application>();
await app.Run();