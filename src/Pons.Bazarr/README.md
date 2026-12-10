# Pons.Bazarr

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Platforms](https://img.shields.io/badge/platforms-Windows%20%7C%20Linux%20%7C%20macOS-blue)

Read-only Bazarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
Contract target: **1.6.2**.
Later versions may work but have not been verified. No live-server compatibility test is claimed.

```csharp
using Pons.Bazarr;

services.AddBazarr(configuration, BazarrOptions.SectionName);
var client = serviceProvider.GetRequiredService<IBazarrClient>();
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
- GetJobsAsync
- GetLanguageProfilesAsync
- GetEpisodesAsync
- GetMoviesAsync
- GetSeriesAsync
- GetWantedMoviesAsync
- GetWantedEpisodesAsync
- GetMovieHistoryAsync
- GetEpisodeHistoryAsync

Responses expose a subset of server fields and ignore unknown fields. Collections are empty when
missing or null. String statuses preserve future values. Fetch pages explicitly:
start starts at 0; length defaults to 50. Bazarr exposes jobs and wanted subtitles rather than an Arr download queue.

Single-resource methods return null for HTTP 404; other failures throw BazarrException with StatusCode.
Malformed or empty JSON also throws BazarrException. Network failures remain HttpRequestException;
cancellation and body deadlines throw OperationCanceledException. Partial reads are never retried.
No writes, commands, automatic subtitle searches or downloads are exposed.

Contract source: [tagged API implementation](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api).
