# Pons.Tmdb

[![NuGet](https://img.shields.io/nuget/v/Pons.Tmdb?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Tmdb)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

TMDB API v3 client for read-only movie, TV, people, discovery, watch-provider and change-feed access.

## Requirements

.NET 10 and access to the configured service. Set the required credentials before running the example.

## Installation

```shell
dotnet add package Pons.Tmdb
```

## Quick start

This standalone example registers the client and makes one read request. Replace any example server address with your own.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.Tmdb;

var services = new ServiceCollection();
services.AddTmdb(options =>
{
    options.AccessToken = Required("TMDB_ACCESS_TOKEN");
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<ITmdbClient>();
var movie = await client.GetMovieAsync(550);

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Set {name}.");
```

## Configuration and usage

| Option | Purpose |
| --- | --- |
| `AccessToken` | API Read Access Token, sent as Bearer authentication |
| `Language` | Optional response language |

Supply secrets through your application configuration or environment, not source control. Connection settings are validated on resolution and at host startup. The response-body deadline defaults to 30 seconds.

- Catalog reads and change feeds are supported; account state, personal lists, ratings and API v4 are outside this client.
- Provider failures use `TmdbException`; missing-resource behavior depends on the chosen operation.
- Standard resilience is enabled by default and can be disabled through registration options. Writes are not automatically retried.
- Debug operation logging and lightweight tracing are optional; the application controls collection and export.
- Local API/package metadata is available through `TmdbClientInfo.About` without a network call.

## Documentation

- [Client usage guide](https://github.com/novama/pons-media/blob/main/docs/clients/tmdb.md)
- [API contract and endpoint coverage](https://github.com/novama/pons-media/blob/main/docs/tmdb-api.md)

## Attribution

This product uses the TMDB API but is not endorsed or certified by TMDB. Applications must follow the [TMDB API terms of use](https://www.themoviedb.org/api-terms-of-use), including the required attribution.

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license; see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE).
