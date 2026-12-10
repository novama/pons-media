# Pons.Sonarr

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Platforms](https://img.shields.io/badge/platforms-Windows%20%7C%20Linux%20%7C%20macOS-blue)

Read-only Sonarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
Contract target: **4.0.20.3014 (API v3)**.
Sampled read-only checks passed on Sonarr 4.0.20.3014 on 2026-12-10.
Coverage limits are recorded in docs/sonarr-api.md; this does not establish compatibility with later versions.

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

## Extended read-only access

- GetEpisodeFilesAsync(seriesId), GetEpisodeFileAsync(id) and GetEpisodeFilesByIdsAsync(ids) expose
  server-local paths, byte sizes, quality/revision, languages, custom-format scores, codecs, resolution,
  dynamic range, audio channels and server-formatted runtime. Single-file HTTP 404 returns null.
  Empty file-ID selections are rejected. No file contents are downloaded.
- GetMissingEpisodesAsync and GetUpgradeNeededEpisodesAsync accept SonarrWantedQuery with Page, PageSize,
  SortKey, SortDescending and optional Monitored. Cutoff-unmet means the server's quality/custom-format rules;
  it is not a client-calculated quality judgment.
- GetQueuePageAsync(SonarrQueueQuery) and GetHistoryPageAsync(SonarrHistoryQuery) add identifier filters,
  sort order, related-resource includes and queue/history-specific filters. Repeated IDs/event codes use
  repeated query keys. Event code zero is valid; resource IDs must be positive.
  StatusMessages expose queue/import diagnostics. Existing GetQueueAsync/GetHistoryAsync signatures and defaults remain.

```csharp
var query = new SonarrWantedQuery { Monitored = true, PageSize = 100 };
await foreach (var item in client.EnumerateMissingEpisodesAsync(
    query, maxPages: 100, cancellationToken: cancellationToken))
{
    Console.WriteLine(item.Id);
}
```

EnumerateQueueAsync, EnumerateHistoryAsync, EnumerateMissingEpisodesAsync and
EnumerateUpgradeNeededEpisodesAsync fetch pages only as requested by the consumer.
Queries start at Page 1 and PageSize 50. Queue sorting defaults to timeleft ascending; history defaults
to date descending; wanted lists default to episodes.airDateUtc ascending. Sort keys use the server field names;
unsupported keys follow the server's fallback behavior rather than guaranteeing a requested order.
For wanted lists, omitted Monitored uses the server default (monitored only); false selects unmonitored entries.
A server-clamped page size is used for subsequent requests. Invalid/non-advancing paging metadata
throws SonarrException. Empty pages stop enumeration. Page arithmetic uses 64-bit intermediates.
maxPages defaults to 1000 and must be positive; reaching it while more results are reported throws,
rather than silently returning an incomplete collection.

Cancellation may be supplied to the method or via WithCancellation; it is checked between yielded items
and before subsequent requests. Early disposal does not prefetch another page.
An enumeration is not a transactional snapshot: concurrent library changes may cause missing or duplicate items,
and a failure can occur after some items have already been yielded. Do not mutate supplied query collections
while a request/enumeration is running. No caching, background polling, searches or mutations are triggered.
