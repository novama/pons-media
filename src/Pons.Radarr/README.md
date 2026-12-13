# Pons.Radarr

[![NuGet](https://img.shields.io/nuget/v/Pons.Radarr?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Radarr)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Read-only Radarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
Contract target: **7.0.3.10918 (API v3)**.
Sampled read-only compatibility and its limits are described in the API notes.
Coverage limits are recorded in docs/radarr-api.md; this does not establish compatibility with later versions.

```csharp
using Pons.Radarr;

services.AddRadarr(configuration, RadarrOptions.SectionName);
var client = serviceProvider.GetRequiredService<IRadarrClient>();
var status = await client.GetSystemStatusAsync(cancellationToken);
```

Required settings: BaseAddress (server root including reverse-proxy prefix, without /api) and
ApiKey (supply through secrets or environment configuration). No caller-identity defaults.
ResponseBodyTimeout defaults to 30 seconds. Startup validates options.
IHttpClientFactory supplies the standard resilience handler. All exposed requests use GET.
Clients support concurrent reads; the supplied HTTP client remains caller-owned.

Supported methods:

- GetCalendarAsync
- GetDiskSpaceAsync
- GetCustomFormatsAsync
- GetQualityDefinitionsAsync
- GetSystemStatusAsync
- GetHealthAsync
- GetQualityProfilesAsync
- GetRootFoldersAsync
- GetTagsAsync
- GetMoviesAsync
- GetMovieAsync
- LookupMoviesAsync
- GetQueueAsync
- GetHistoryAsync

Existing library responses expose selected server fields and ignore unknown fields; new rule/catalog models
preserve extensions as described below. Collections are empty when
missing or null. String statuses preserve future values. Fetch pages explicitly:
page starts at 1; pageSize defaults to 50.

Single-resource methods return null for HTTP 404; other failures throw RadarrException with StatusCode.
Malformed or empty JSON also throws RadarrException. Network failures remain HttpRequestException;
cancellation and body deadlines throw OperationCanceledException. Partial reads are never retried.
No writes, commands, automatic subtitle searches or downloads are exposed.

Contract source: [tagged OpenAPI](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/openapi.json).

## Extended read-only access

- GetMovieFilesAsync(movieId), GetMovieFileAsync(id) and GetMovieFilesByIdsAsync(ids) expose
  server-local paths, byte sizes, quality/revision, languages, custom-format scores, codecs, resolution,
  dynamic range, audio channels and server-formatted runtime. Single-file HTTP 404 returns null.
  Empty file-ID selections are rejected. No file contents are downloaded.
- GetMissingMoviesAsync and GetUpgradeNeededMoviesAsync accept RadarrWantedQuery with Page, PageSize,
  SortKey, SortDescending and optional Monitored. Cutoff-unmet means the server's quality/custom-format rules;
  it is not a client-calculated quality judgment.
- GetQueuePageAsync(RadarrQueueQuery) and GetHistoryPageAsync(RadarrHistoryQuery) add identifier filters,
  sort order, related-resource includes and queue/history-specific filters. Repeated IDs/event codes use
  repeated query keys. Event code zero is valid; resource IDs must be positive.
  StatusMessages expose queue/import diagnostics. Existing GetQueueAsync/GetHistoryAsync signatures and defaults remain.

```csharp
var query = new RadarrWantedQuery { Monitored = true, PageSize = 100 };
await foreach (var item in client.EnumerateMissingMoviesAsync(
    query, maxPages: 100, cancellationToken: cancellationToken))
{
    Console.WriteLine(item.Id);
}
```

EnumerateQueueAsync, EnumerateHistoryAsync, EnumerateMissingMoviesAsync and
EnumerateUpgradeNeededMoviesAsync fetch pages only as requested by the consumer.
Queries start at Page 1 and PageSize 50. Queue sorting defaults to timeleft ascending; history defaults
to date descending; wanted lists default to movieMetadata.sortTitle ascending. Sort keys use the server field names;
unsupported keys follow the server's fallback behavior rather than guaranteeing a requested order.
For wanted lists, omitted Monitored uses the server default (monitored only); false selects unmonitored entries.
A server-clamped page size is used for subsequent requests. Invalid/non-advancing paging metadata
throws RadarrException. Empty pages stop enumeration. Page arithmetic uses 64-bit intermediates.
maxPages defaults to 1000 and must be positive; reaching it while more results are reported throws,
rather than silently returning an incomplete collection.

Cancellation may be supplied to the method or via WithCancellation; it is checked between yielded items
and before subsequent requests. Early disposal does not prefetch another page.
An enumeration is not a transactional snapshot: concurrent library changes may cause missing or duplicate items,
and a failure can occur after some items have already been yielded. Do not mutate supplied query collections
while a request/enumeration is running. No caching, background polling, searches or mutations are triggered.

## Calendar, capacity and quality rules

`GetCalendarAsync(RadarrCalendarQuery)` reads upcoming movie releases with optional date, tag and monitoring
filters. Omitted values use the server defaults. Tag labels or identifiers are sent as a comma-separated
filter; values containing commas are rejected. Movie results include cinema, digital and physical release timestamps.

`GetDiskSpaceAsync` exposes free/total bytes using 64-bit values. `GetCustomFormatsAsync` exposes matching
rules, including JSON field values of different types. `GetQualityDefinitionsAsync` exposes quality order
and size limits in MB/minute. A null maximum remains null.

Quality profiles now expose `MinUpgradeFormatScore` and `FormatItems`. Join each item's `Format` to a
custom-format definition's `Id`; scores can be negative. Missing/null collections remain empty. These reads
do not change profiles, search for releases or download media.

`AdditionalData` on the new rule/storage models retains provider extensions. Existing library models still
expose their documented subset. The [API notes](https://github.com/novama/pons-media/blob/main/docs/radarr-api.md)
record the reference baseline, response details and limits of sampled live checks.

```csharp
var upcoming = await client.GetCalendarAsync(new RadarrCalendarQuery
{
    Start = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
    End = new DateTimeOffset(2026, 12, 7, 0, 0, 0, TimeSpan.Zero),
    IncludeUnmonitored = false,
}, cancellationToken);
var formats = await client.GetCustomFormatsAsync(cancellationToken);
var profiles = await client.GetQualityProfilesAsync(cancellationToken);
```

## Queue diagnostics and incremental history

`GetQueueStatusAsync` returns the server-reported counters and error/warning flags in a
`RadarrQueueStatus`. `GetQueueDetailsAsync` returns an unpaginated array of active and pending
queue entries, with optional movie inclusion. Queue/history models expose languages, custom formats
and signed custom-format scores; queue entries also expose protocol and added time.

`GetHistorySinceAsync` requires a `RadarrHistorySinceQuery.Date`, serialized in UTC, and accepts an
optional event code (including zero) and related-resource includes. The server returns an unpaginated
array ordered by date, including events **at** the supplied timestamp (`Date >= date`). Preserve distinct
event IDs at the same timestamp. For incremental synchronization, overlap the boundary and deduplicate by
event ID; the client does not store checkpoints or poll. Activity history is not a complete change feed
for every library edit, so synchronization also needs periodic library reconciliation.

`GetHistorySinceAsync` is intended for a recent explicit checkpoint, not an unbounded initial library dump.

## Movie collections

`GetCollectionsAsync` reads collections known to Radarr, optionally filtered by a TMDb collection ID.
`GetCollectionAsync` reads one collection using its Radarr ID and returns null for HTTP 404.
The list is unpaginated; a TMDb selection with no match is empty. This does not query the full TMDb catalog.

`RadarrCollectionDetails.Movies` contains `RadarrCollectionMovie` entries identified by TMDb movie IDs.
Members can be absent from the library. `IsExisting`, `IsExcluded` and the server's `MissingMovies`
count help identify collection gaps; that count excludes existing and excluded members. It does not mean
the same thing as the library's missing-file list. Ratings retain source-keyed JSON; status/availability
strings and additional fields are preserved. Missing/null lists become empty.

`SearchOnAdd` and monitoring values report server settings. Reading them does not change settings or
start searches. The server-computed member Folder is a folder name, not a downloaded file.

```csharp
var collections = await client.GetCollectionsAsync(cancellationToken: cancellationToken);
var selected = await client.GetCollectionsAsync(tmdbId: 900, cancellationToken: cancellationToken);
if (collections.Count > 0)
{
    var details = await client.GetCollectionAsync(collections[0].Id, cancellationToken);
}
```
