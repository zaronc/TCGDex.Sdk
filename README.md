# TCGDex.Sdk

A .NET SDK that wraps the open-source [TCGdex API](https://tcgdex.dev) for accessing Pokémon Trading Card Game data.

## Features

- **Comprehensive API Coverage**: Access cards, sets, series, and various TCG metadata
- **Built-in Caching**: In-memory caching with configurable TTL to reduce API calls
- **Query Operations**: Filter and query card data with flexible operations
- **Image Download Support**: Download card images in various qualities and formats
- **Multi-target Support**: Targets .NET 10.0 and .NET Standard 2.0
- **Dependency Injection Ready**: Designed to work seamlessly with Microsoft.Extensions.DependencyInjection

## Installation

Install via NuGet Package Manager:

```bash
dotnet add package TCGDex.Sdk
```

Or via Package Manager Console:

```
Install-Package TCGDex.Sdk
```

## Quick Start

### Configuration

```csharp
using TCGDex.Sdk;
using TCGDex.Sdk.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// Configure TCGDex using the extension method
services.AddTcgDex(options => new TcgDexConfiguration
{
    Language = "en",
    BaseApiUri = "https://api.tcgdex.net/v2",
    CacheTtl = 60 // Cache TTL in minutes (optional, defaults to 60)
});

var serviceProvider = services.BuildServiceProvider();
var client = serviceProvider.GetRequiredService<ITcgDexClient>();
```

### Basic Usage

```csharp
// Get all cards
var cards = await client.GetCards();

// Get a specific card by ID
var card = await client.GetCard("swsh1-1");

// Get a card from a specific set
var card = await client.GetCard("swsh1", "1");

// Get all sets
var sets = await client.GetSets();

// Get a specific set
var set = await client.GetSet("swsh1");

// Get all series
var series = await client.GetSeries();
```

### Query Operations

Filter cards using query operations:

```csharp
var queryOps = new QueryOperations()
    .Filter("hp", "200", FilterType.Gte); // Get cards with HP >= 200

var highHpCards = await client.GetCards(queryOps);
```

### Image Downloads

Download card images in various formats:

```csharp
// Download card image
var imageBytes = await client.DownloadImage(
    card.Image,
    ImageType.CardImage,
    ImageExtension.PNG,
    ImageQuality.HIGH
);

// Save to file
await File.WriteAllBytesAsync("card.png", imageBytes);
```

## Configuration Options

| Property | Type | Default | Description                               |
|----------|------|-------|-------------------------------------------|
| `Language` | string | en | API language (en, fr, es, etc.)           |
| `BaseApiUri` | string | https://api.tcgdex.net/v2 | Base API URL                              |
| `CacheTtl` | int | 60 | Cache time-to-live in minutes             |
| `ApiCacheProvider` | IApiCache | InMemoryApiCache | Cache provider implementation             |

## Custom Caching

Implement your own cache provider:

```csharp
public class MyCustomCache : IApiCache
{
    public Task<T> GetAsync<T>(string key) { /* ... */ }
    public Task SetAsync<T>(string key, T value, TimeSpan expiration) { /* ... */ }
}

var config = new TcgDexConfiguration
{
    ApiCacheProvider = new MyCustomCache()
};
```

## Requirements

- .NET 10.0 or .NET Standard 2.0
- Microsoft.Extensions.Caching.Memory
- Microsoft.Extensions.Http
- System.Text.Json

## Documentation

The full API documentation is available at [TCGdex.dev](https://www.tcgdex.dev)

## License

This project is licensed under the MIT License. A copy of the license is available at [LICENSE.md](LICENSE.md).

## Credits

- Author: zaronc
- Data provided by [TCGdex API](https://www.tcgdex.net/)

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

- Fork
- Commit your changes
- Pull Request on this Repository
