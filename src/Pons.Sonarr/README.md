# Pons.Sonarr

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Platforms](https://img.shields.io/badge/platforms-Windows%20%7C%20Linux%20%7C%20macOS-blue)

Read-only Sonarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
Contract target: **4.0.20.3014 (API v3)**.
Later versions may work but have not been verified. No live-server compatibility test is claimed.

```csharp
using Pons.Sonarr;

services.AddSonarr(configuration, SonarrOptions.SectionName);
var client = serviceProvider.GetRequiredService<ISonarrClient>();
var status = await client.GetSystemStatusAsync(cancellationToken);
```

Required settings: BaseAddress (server root including reverse-proxy prefix, without /api) and
ApiKey (supply through secrets or environment configuration). No caller-identity defaults.
ResponseBodyTimeout defaults to 30 seconds. Startup validates options.
IHttpClientFactory supplies the standard resilience handler. All exposed requests use GET.
Clients support concurrent reads; the supplied HTTP client remains caller-owned.

Supported methods:

- GetSystemStatusAsync
- GetHealthAsync
- GetQualityProfilesAsync
- GetRootFoldersAsync
- GetTagsAsync
- GetAllSeriesAsync
- GetSeriesAsync
- LookupSeriesAsync
- GetEpisodesAsync
- GetEpisodeAsync
- GetQueueAsync
- GetHistoryAsync

Responses expose a subset of server fields and ignore unknown fields. Collections are empty when
missing or null. String statuses preserve future values. Fetch pages explicitly:
page starts at 1; pageSize defaults to 50.

Single-resource methods return null for HTTP 404; other failures throw SonarrException with StatusCode.
Malformed or empty JSON also throws SonarrException. Network failures remain HttpRequestException;
cancellation and body deadlines throw OperationCanceledException. Partial reads are never retried.
No writes, commands, automatic subtitle searches or downloads are exposed.

Contract source: [tagged OpenAPI](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/openapi.json).
