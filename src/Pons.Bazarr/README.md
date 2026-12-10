# Pons.Bazarr

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Platforms](https://img.shields.io/badge/platforms-Windows%20%7C%20Linux%20%7C%20macOS-blue)

Read-only Bazarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
Contract target: **1.6.2**.
Sampled read-only checks passed on Bazarr 1.6.2 on 2026-12-10.
Coverage limits are recorded in docs/bazarr-api.md; this does not establish compatibility with later versions.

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

All currently exposed methods treat HTTP 404 as an API error and throw BazarrException with StatusCode.
Malformed or empty JSON also throws BazarrException. Network failures remain HttpRequestException;
cancellation and body deadlines throw OperationCanceledException. Partial reads are never retried.
No writes, commands, automatic subtitle searches or downloads are exposed.

Contract source: [tagged API implementation](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api).

## Extended read-only access

GetMoviesByIdsAsync uses Radarr movie IDs, GetSeriesByIdsAsync uses Sonarr series IDs, and
GetEpisodesByIdsAsync uses Sonarr episode IDs. Each accepts a nonempty IReadOnlyList<int> of positive IDs.
Repeated query keys are preserved. Empty selections are rejected to avoid accidentally requesting an entire
library. A selection returns the matching items; it does not fabricate entries for absent IDs.

GetProviderStatusAsync reads provider status and server-formatted Retry text, including throttling information.
It does not reset providers, start searches or download subtitles. No provider credentials are requested.

GetMoviesPageAsync and GetSeriesPageAsync accept BazarrLibraryQuery. Optional filters include Monitored,
MissingSubtitles, LanguageProfileId, WithoutLanguageProfile, AudioLanguage and Tags.
LanguageProfileId must be positive and cannot be combined with WithoutLanguageProfile.
Tags match any supplied label. SortBy and SortDescending select server-side sorting.
Movie sort fields include title, year, profileId, audioLanguage and createdAtTimestamp.
Series sort fields include title, year, profileId, episodeFileCount, episodeMissingCount and createdAtTimestamp.
Unknown sort keys follow the server's fallback behavior.

```csharp
await foreach (var movie in client.EnumerateMoviesAsync(
    new BazarrLibraryQuery { Monitored = true, MissingSubtitles = true },
    maxPages: 100, cancellationToken: cancellationToken))
{
    Console.WriteLine(movie.RadarrId);
}
```

EnumerateMoviesAsync and EnumerateSeriesAsync preserve library filters across pages.
EnumerateWantedMoviesAsync, EnumerateWantedEpisodesAsync, EnumerateMovieHistoryAsync and
EnumerateEpisodeHistoryAsync accept BazarrPageQuery (Start and Length).
All iterators start at offset zero with length 50 unless overridden and fetch lazily.
Offsets advance by the number actually returned, including server-clamped pages.
Empty pages stop iteration. Cancellation works through the method or WithCancellation and is checked between
yielded items and before subsequent requests. Early disposal does not prefetch.

maxPages defaults to 1000 and must be positive. Reaching it while more results are reported throws BazarrException
rather than silently truncating. Invalid paging metadata also throws. Results are not a transactional snapshot:
concurrent updates may produce missing/duplicate items, and errors can occur after some items have been yielded.
Do not mutate supplied query collections while a request/enumeration is running.
Existing paging method signatures and defaults remain unchanged.
