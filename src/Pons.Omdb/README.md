# Pons.Omdb

[![NuGet](https://img.shields.io/nuget/v/Pons.Omdb?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Omdb)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Read-only OMDb client for paginated title search and movie/series lookup by title or IMDb ID.

## Requirements

.NET 10 and an [OMDb API key](https://www.omdbapi.com/apikey.aspx). The free key currently allows
1,000 requests per day. OMDb publishes its data under CC BY-NC 4.0; the library's MIT license does not
replace the provider's data terms. See the [provider documentation](https://www.omdbapi.com/).

## Installation

```shell
dotnet add package Pons.Omdb
```

## Quick start

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.Omdb;

var services = new ServiceCollection();
services.AddOmdb(options =>
{
    options.ApiKey = Environment.GetEnvironmentVariable("Omdb__ApiKey")
        ?? throw new InvalidOperationException("Set Omdb__ApiKey.");
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<IOmdbClient>();
var candidates = await client.SearchAsync(new OmdbSearchQuery
{
    Title = "The Matrix",
    Type = OmdbMediaType.Movie,
    Year = 1999,
});
```

## Configuration and usage

- ApiKey is required. The HTTPS service address defaults to OMDb; credentials belong in application
  configuration or a secret store.
- Search returns candidates. Lookup by title returns the provider's selected match, which may be ambiguous.
- Explicit not-found replies produce an empty search page or null details. Other errors throw OmdbException.
- Standard resilience is enabled by default and can be disabled at registration. Body reads have a
  separate deadline, defaulting to 30 seconds.
- Optional Debug operation logs and lightweight tracing omit titles, IDs, keys and URLs. Applications own
  logging providers and exporters. Local API metadata is available through OmdbClientInfo.About.

## Documentation

- [Client usage guide](https://github.com/novama/pons-media/blob/main/docs/clients/omdb.md)
- [API contract and endpoint coverage](https://github.com/novama/pons-media/blob/main/docs/omdb-api.md)

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license;
see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE). Data supplied by
[OMDb](https://www.omdbapi.com/) remains subject to its separate terms.
