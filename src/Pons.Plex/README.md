# Pons.Plex

[![NuGet](https://img.shields.io/nuget/v/Pons.Plex?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Plex)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Plex Media Server client for server identity, library sections, catalog metadata, search and explicit scan/refresh operations.

## Requirements

.NET 10 and access to the configured service. Set the required credentials before running the example.

## Installation

```shell
dotnet add package Pons.Plex
```

## Quick start

This standalone example registers the client and makes one read request. Replace any example server address with your own.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.Plex;

var services = new ServiceCollection();
services.AddPlex(options =>
{
    options.BaseAddress = new Uri("http://localhost:32400/");
    options.Token = Required("PLEX_TOKEN");
    options.ClientIdentifier = Required("PLEX_CLIENT_IDENTIFIER");
    options.Product = Required("PLEX_PRODUCT");
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<IPlexClient>();
var identity = await client.GetIdentityAsync();

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Set {name}.");
```

## Configuration and usage

| Option | Purpose |
| --- | --- |
| `BaseAddress` | Your server root, including a reverse-proxy prefix if used |
| `Token` | Token for an account with access; mutations may require server-owner access |
| `ClientIdentifier` | Stable identifier generated once and retained by the application |
| `Product` | Your application name |

Supply secrets through your application configuration or environment, not source control. Connection settings are validated on resolution and at host startup. The response-body deadline defaults to 30 seconds.

- Scans, refreshes and cancellations are explicit writes. The POST-to-405-to-GET scan fallback is not automatically retried, even though its final request uses GET.
- Sign-in through plex.tv, playback and transcoding are outside this client. API failures use `PlexException`.
- Standard resilience is enabled by default and can be disabled through registration options. Writes are not automatically retried.
- Debug operation logging and lightweight tracing are optional; the application controls collection and export.
- Local API/package metadata is available through `PlexClientInfo.About` without a network call.

## Documentation

- [Client usage guide](https://github.com/novama/pons-media/blob/main/docs/clients/plex.md)
- [API contract and endpoint coverage](https://github.com/novama/pons-media/blob/main/docs/plex-api.md)

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license; see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE).
