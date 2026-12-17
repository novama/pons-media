# Pons.Bazarr

[![NuGet](https://img.shields.io/nuget/v/Pons.Bazarr?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Bazarr)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Read-only Bazarr client for subtitles, library records, language profiles, provider/task status, wanted items and history.

## Requirements

.NET 10 and access to the configured service. Set the required credentials before running the example.

## Installation

```shell
dotnet add package Pons.Bazarr
```

## Quick start

This standalone example registers the client and makes one read request. Replace any example server address with your own.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.Bazarr;

var services = new ServiceCollection();
services.AddBazarr(options =>
{
    options.BaseAddress = new Uri("http://localhost:6767/");
    options.ApiKey = Required("BAZARR_API_KEY");
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<IBazarrClient>();
var status = await client.GetSystemStatusAsync();

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Set {name}.");
```

## Configuration and usage

| Option | Purpose |
| --- | --- |
| `BaseAddress` | Your server root, including any reverse-proxy prefix, without the API suffix |
| `ApiKey` | Application API key |

Supply secrets through your application configuration or environment, not source control. Connection settings are validated on resolution and at host startup. The response-body deadline defaults to 30 seconds.

- The public client is read-only. It exposes selected nonsecret coordination settings without retaining the full settings payload.
- API failures, including HTTP 404, use `BazarrException`.
- Standard resilience is enabled by default and can be disabled through registration options. Writes are not automatically retried.
- Debug operation logging and lightweight tracing are optional; the application controls collection and export.
- Local API/package metadata is available through `BazarrClientInfo.About` without a network call.

## Documentation

- [Client usage guide](https://github.com/novama/pons-media/blob/main/docs/clients/bazarr.md)
- [API contract and endpoint coverage](https://github.com/novama/pons-media/blob/main/docs/bazarr-api.md)

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license; see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE).
