using System;
using Microsoft.Extensions.DependencyInjection;

namespace TCGDex.Sdk.Extensions.DependencyInjection
{
    public static class TcgDexService
    {
        public static void AddTcgDex(this IServiceCollection services, Action<TcgDexConfiguration> configureOptions = null)
        {
            var tcgConfig = new TcgDexConfiguration();
            configureOptions?.Invoke(tcgConfig);
            services.AddSingleton(tcgConfig);

            services.AddHttpClient();
            services.AddScoped<ITcgDexClient, TcgDexClient>();
        }
    }
}