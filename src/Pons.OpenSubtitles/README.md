# Pons.OpenSubtitles

[![NuGet](https://img.shields.io/nuget/v/Pons.OpenSubtitles?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.OpenSubtitles)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

OpenSubtitles REST API v1 client for subtitle search, discovery, downloads, account information and explicit AI jobs.

## Requirements

.NET 10 and access to the configured service. Set the required credentials before running the example.

## Installation

```shell
dotnet add package Pons.OpenSubtitles
```

## Quick start

This standalone example registers the client and makes one read request. Replace any example server address with your own.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.OpenSubtitles;

var services = new ServiceCollection();
services.AddOpenSubtitles(options =>
{
    options.ApiKey = Required("OPENSUBTITLES_API_KEY");
    options.UserAgent = Required("OPENSUBTITLES_USER_AGENT");
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<IOpenSubtitlesClient>();
var languages = await client.GetLanguagesAsync();

static string Required(string name) =>
    Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"Set {name}.");
```

## Configuration and usage

| Option | Purpose |
| --- | --- |
| `ApiKey` | Application API key |
| `UserAgent` | Your application identity, in the provider-required format |
| `Username`, `Password` | Optional account credentials; provide both together |

Supply secrets through your application configuration or environment, not source control. Connection settings are validated on resolution and at host startup. The response-body deadline defaults to 30 seconds.

- Download and AI operations can consume quotas or credits and must be called explicitly.
- The client coordinates login renewal and request pacing. API failures use `OpenSubtitlesException`.
- Standard resilience is enabled by default and can be disabled through registration options. Writes are not automatically retried.
- Debug operation logging and lightweight tracing are optional; the application controls collection and export.
- Local API/package metadata is available through `OpenSubtitlesClientInfo.About` without a network call.

## Documentation

- [Client usage guide](https://github.com/novama/pons-media/blob/main/docs/clients/opensubtitles.md)
- [API contract and endpoint coverage](https://github.com/novama/pons-media/blob/main/docs/opensubtitles-api.md)

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license; see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE).
