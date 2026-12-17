# Pons.Tautulli

[![NuGet](https://img.shields.io/nuget/v/Pons.Tautulli?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Tautulli)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Read-only Tautulli API v2 client for Plex activity, history, libraries, users and watch-time statistics.

## Requirements

.NET 10 and access to the configured service. Set the required credentials before running the example.

## Installation

```shell
dotnet add package Pons.Tautulli
```

## Quick start

This standalone example registers the client and makes one read request. Replace any example server address with your own.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.Tautulli;

var services = new ServiceCollection();
services.AddTautulli(options =>
{
    options.BaseAddress = new Uri("http://localhost:8181/");
    options.ApiKey = Required("TAUTULLI_API_KEY");
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<ITautulliClient>();
var activity = await client.GetActivityAsync();

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Set {name}.");
```

## Configuration and usage

| Option | Purpose |
| --- | --- |
| `BaseAddress` | Your server root, including any reverse-proxy prefix, without the API suffix |
| `ApiKey` | Application API key |

Supply secrets through your application configuration or environment, not source control. Connection settings are validated on resolution and at host startup. The response-body deadline defaults to 30 seconds.

- Tautulli 2.18.0 or later is required for header authentication. The key is sent as `X-Api-Key`, not in query strings.
- Only named read commands are exposed; generic command execution and management writes are outside the client. API failures use `TautulliException`.
- Standard resilience is enabled by default and can be disabled through registration options. Writes are not automatically retried.
- Debug operation logging and lightweight tracing are optional; the application controls collection and export.
- Local API/package metadata is available through `TautulliClientInfo.About` without a network call.

## Documentation

- [Client usage guide](https://github.com/novama/pons-media/blob/main/docs/clients/tautulli.md)
- [API contract and endpoint coverage](https://github.com/novama/pons-media/blob/main/docs/tautulli-api.md)

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license; see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE).
