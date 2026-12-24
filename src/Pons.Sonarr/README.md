# Pons.Sonarr

[![NuGet](https://img.shields.io/nuget/v/Pons.Sonarr?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Sonarr)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Sonarr API v3 client for series, episodes, files, quality rules and download activity, with explicit monitoring, rescans and download recovery operations.

## Requirements

.NET 10 and access to the configured service. Set the required credentials before running the example.

## Installation

```shell
dotnet add package Pons.Sonarr
```

## Quick start

This standalone example registers the client and makes one read request. Replace any example server address with your own.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.Sonarr;

var services = new ServiceCollection();
services.AddSonarr(options =>
{
    options.BaseAddress = new Uri("http://localhost:8989/");
    options.ApiKey = Required("SONARR_API_KEY");
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<ISonarrClient>();
var wanted = await client.GetMissingEpisodesAsync(new SonarrWantedQuery
{
    IncludeSeries = true,
    SortKey = "episodes.lastSearchTime",
});

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Set {name}.");
```

## Configuration and usage

| Option | Purpose |
| --- | --- |
| `BaseAddress` | Your server root, including any reverse-proxy prefix, without the API suffix |
| `ApiKey` | Application API key |

Supply secrets through your application configuration or environment, not source control. Connection settings are validated on resolution and at host startup. The response-body deadline defaults to 30 seconds.

- Catalog reads do not start searches or downloads. Monitoring changes, rescans, history failure marking, search submissions and queued-command cancellation are explicit operations.
- Marking history as failed can trigger server-managed recovery and affect episodes sharing a download; command acceptance does not guarantee a replacement download.
- Command submission acknowledges acceptance; applications read command status to determine completion. API failures use `SonarrException`.
- Standard resilience is enabled by default and can be disabled through registration options. Writes are not automatically retried.
- Debug operation logging and lightweight tracing are optional; the application controls collection and export.
- Local API/package metadata is available through `SonarrClientInfo.About` without a network call.

The client can add series, inspect indexer releases and blocklists, explicitly grab a release,
and remove individual blocklist entries. Queue queries can include unmatched downloads. Queue removal
requires an explicit download action, and series monitoring changes target one series.

## Documentation

- [Client usage guide](https://github.com/novama/pons-media/blob/main/docs/clients/sonarr.md)
- [API contract and endpoint coverage](https://github.com/novama/pons-media/blob/main/docs/sonarr-api.md)

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license; see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE).
