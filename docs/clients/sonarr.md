# Pons.Sonarr client guide

Resilient Sonarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
Contract target: **4.0.20.3014 (API v3)**.
Sampled read-only compatibility and its limits are described in the API notes.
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
IHttpClientFactory supplies standard resilience by default. Reads may retry; explicit mutations are not automatically replayed.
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
- GetAllSeriesAsync
- GetSeriesAsync
- LookupSeriesAsync
- GetEpisodesAsync
- GetEpisodeAsync
- GetQueueAsync
- GetHistoryAsync

Existing library responses expose selected server fields and ignore unknown fields; new rule/catalog models
preserve extensions as described below. Collections are empty when
missing or null. String statuses preserve future values. Fetch pages explicitly:
page starts at 1; pageSize defaults to 50.

Single-resource methods return null for HTTP 404; other failures throw SonarrException with StatusCode.
Malformed or empty JSON also throws SonarrException. Network failures remain HttpRequestException;
cancellation and body deadlines throw OperationCanceledException. Partial reads are never retried.
Monitoring changes and file-rescan submissions are explicit methods described below. Catalog reads do not start searches or downloads.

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

## Calendar, capacity and quality rules

`GetCalendarAsync(SonarrCalendarQuery)` reads upcoming episodes with optional date, tag and monitoring
filters. Omitted values use the server defaults. Tag labels or identifiers are sent as a comma-separated
filter; values containing commas are rejected. Optional inclusion flags request embedded series, episode files and artwork.

`GetDiskSpaceAsync` exposes free/total bytes using 64-bit values. `GetCustomFormatsAsync` exposes matching
rules, including JSON field values of different types. `GetQualityDefinitionsAsync` exposes quality order
and size limits in MB/minute. A null maximum remains null.

Quality profiles now expose `MinUpgradeFormatScore` and `FormatItems`. Join each item's `Format` to a
custom-format definition's `Id`; scores can be negative. Missing/null collections remain empty. These reads
do not change profiles, search for releases or download media.

`AdditionalData` on the new rule/storage models retains provider extensions. Existing library models still
expose their documented subset. The [API notes](https://github.com/novama/pons-media/blob/main/docs/sonarr-api.md)
record the reference baseline, response details and limits of sampled live checks.

```csharp
var upcoming = await client.GetCalendarAsync(new SonarrCalendarQuery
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
`SonarrQueueStatus`. `GetQueueDetailsAsync` returns an unpaginated array of active and pending
queue entries, with optional series/episode inclusion. Queue/history models expose languages, custom formats
and signed custom-format scores; queue entries also expose protocol and added time.

Select either SeriesId or EpisodeIds in SonarrQueueDetailsQuery. Supplying both is rejected because the
server would silently ignore episode identifiers when a series is supplied.

`GetHistorySinceAsync` requires a `SonarrHistorySinceQuery.Date`, serialized in UTC, and accepts an
optional event code (including zero) and related-resource includes. The server returns an unpaginated
array ordered by date, including events **at** the supplied timestamp (`Date >= date`). Preserve distinct
event IDs at the same timestamp. For incremental synchronization, overlap the boundary and deduplicate by
event ID; the client does not store checkpoints or poll. Activity history is not a complete change feed
for every library edit, so synchronization also needs periodic library reconciliation.

`GetHistorySinceAsync` is intended for a recent explicit checkpoint, not an unbounded initial library dump.

## Episode filters and related data

`QueryEpisodesAsync(SonarrEpisodeQuery)` accepts exactly one selection: SeriesId with an optional
SeasonNumber, nonempty EpisodeIds, or EpisodeFileId. IDs must be positive; season zero selects specials.
Conflicting selectors are rejected because the server would otherwise ignore lower-priority filters.
EpisodeFileId can match multiple episodes sharing one file. Results are an unpaginated array.

Optional IncludeSeries, IncludeEpisodeFile and IncludeImages flags request embedded metadata. Omitted
flags use server defaults; false is sent explicitly. No files or artwork are downloaded automatically.
The existing GetEpisodesAsync(seriesId) and GetEpisodeAsync(id) methods remain available unchanged.

An unmatched selector can return an empty array, but the sampled server returns HTTP 500 for nonexistent
episode IDs. The client preserves that API error. Populated selections remain contract-fixture tested;
see the API notes for compatibility limits.

```csharp
var specials = await client.QueryEpisodesAsync(new SonarrEpisodeQuery
{
    SeriesId = 7,
    SeasonNumber = 0,
    IncludeSeries = true,
    IncludeEpisodeFile = true,
    IncludeImages = true,
}, cancellationToken);
var selected = await client.QueryEpisodesAsync(new SonarrEpisodeQuery
{
    EpisodeIds = [11, 13],
}, cancellationToken);
```

## Explicit monitoring and file rescans

`SetEpisodesMonitoredAsync(episodeIds, monitored)` updates only a copied selection of distinct positive episode IDs. It does not alter series or future-episode monitoring. Select every episode sharing a file using QueryEpisodesAsync with EpisodeFileId when required.
The client preflights identity and verifies that the response explicitly confirms the exact selection and
desired state. Missing, partial or mismatched replies throw SonarrException. These checks are not atomic
file-version guards; applications must check their own expected file identity around the operation.

`RescanSeriesAsync(seriesId)` submits only RescanSeries and returns an accepted command ID.
`GetCommandsAsync` and `GetCommandAsync` expose retained command status independently of download queues.
Acceptance does not mean completion; missing/unknown statuses or a missing command do not mean successful
completion. Inspect the result as well as the state. There is no automatic polling, search or monitoring
change submitted with a rescan; the server's own configuration and concurrent work still apply.

```csharp
var updated = await client.SetEpisodesMonitoredAsync(episodeIds, false, cancellationToken);
var accepted = await client.RescanSeriesAsync(seriesId, cancellationToken);
var command = await client.GetCommandAsync(accepted.Id!.Value, cancellationToken);
```

These calls mutate server state. The default factory pipeline never automatically retries PUT/POST and
disables redirects; GET failures may retry. Cancellation or an error after sending does not undo a server
action. Inspect state before choosing to repeat an uncertain operation. Consumers replacing the pipeline
or primary handler must preserve their desired replay/redirect policy.

## Presence-aware state

`MonitoredState` on SonarrEpisode and SonarrSeries distinguishes unknown (null) from explicit false.
`HasMonitoredValue` tests presence. The existing Monitored boolean remains a compatibility view, where
unknown reads false; use the nullable property for readiness decisions. File DateAdded stays nullable.
If you persist snapshots, preserve nullable state explicitly. Command statuses/results remain strings;
unknown values are preserved, and private command bodies/messages are not suitable for indiscriminate logging.
See the API notes for source contracts, uncertain outcomes and the limits of snapshot-based coordination.

## Explicit queued-command cancellation

`CancelQueuedCommandAsync(commandId)` requests cancellation by ID. The pinned server supports queued
commands only and returns HTTP 409 when cancellation is unavailable, including commands already started.
This does not stop a running rescan, cancel downloads or undo prior work. The default pipeline never
retries DELETE. Cancellation of the method token stops waiting; it does not issue another server action.
An interrupted request can have an uncertain outcome, so inspect command state before choosing recovery.



## Catalog identity and explicit search submissions

`GetSeriesByTvdbIdAsync(tvdbId)` queries only the installed library and returns an empty list if absent.
It avoids downloading the whole library to match one external identifier.
Use a TVDB ID here; remote `LookupSeriesAsync("tmdb:...")` is a different catalog lookup operation.

The following example submits a search only after the application has deliberately selected the
installed episodes. It does not mark history as failed or poll automatically.

```csharp
var series = await client.GetSeriesByTvdbIdAsync(tvdbId, cancellationToken);
var accepted = await client.SearchEpisodesAsync(selectedEpisodeIds, cancellationToken);
var state = await client.GetCommandAsync(accepted.Id!.Value, cancellationToken);

// Alternatively, submit an entire season; zero selects specials.
var seasonAccepted = await client.SearchSeasonAsync(seriesId, seasonNumber, cancellationToken);
```

Search ID lists must be nonempty, distinct and positive; Pons copies the selection before I/O.
A command response confirms acceptance only. Read command status separately and inspect its result;
completion does not guarantee a grab, download or replacement.

## Selecting history before marking a download failed

Use the existing paged history API rather than title matching or a whole-library read:

```csharp
var history = await client.GetHistoryPageAsync(new SonarrHistoryQuery
{
    SeriesIds = [seriesId],
    EpisodeId = episodeId,
    EventTypes = [1, 3], // Grabbed and downloadFolderImported in the pinned API.
    PageSize = 100,
}, cancellationToken);
```

Continue through the filtered history when needed. Match the relevant import to a grabbed record using
its nonempty DownloadId, together with the expected media identity. If correlation is missing or
ambiguous, stop and let the application decide; do not fall back to the most recent unrelated grab.

After the application has selected the appropriate history record, it can explicitly call
`MarkHistoryItemFailedAsync(historyId, cancellationToken)`. This sends a body-free POST and accepts
an empty successful response or the provider's empty JSON object. Error statuses throw SonarrException.

Marking a download failed can blocklist its release and trigger server-managed recovery.
For Sonarr, one DownloadId can cover multiple episodes; marking a history record can therefore affect
an entire shared download, including a season pack.
Do not unconditionally follow it with another search: the server may already have started one.
These methods are separate primitives, not a transactional `DownloadAgain` workflow. Pons performs
no local file deletion; server settings and concurrent actions still govern provider-side effects.

The default pipeline does not retry these writes. Applications replacing resilience or wrapping calls
with retries must preserve that rule. Cancellation, timeouts or network failures after dispatch can
leave the outcome uncertain; they do not prove rejection or roll back an accepted action. Reconcile
available server state before deciding whether to repeat a call. Custom implementations of the client
interface receive NotSupportedException for these new methods until they implement them.

## Add media and choose a release

Use `AddSeriesAsync` with a TVDB ID, title, quality profile and server root folder. Tags must
be distinct positive IDs. With the default `Monitor = "none"`, Sonarr adds the series as unmonitored
even though `Monitored` defaults to `true`. To add a monitored series, use `Monitored = true` and choose
a mode such as `Monitor = "future"`. The default `SearchForMissingEpisodes = false` keeps the add from
starting a search.

Read `SonarrSeries.Seasons` for season numbers. Episode data may arrive after the server refreshes
the series.
If the server rejects an add, check `ErrorCode` on the provider exception for recognized duplicate or
root-folder validation failures. After an uncertain add, reconcile by TVDB ID before retrying.

Call `SearchEpisodeReleasesAsync(episodeId)` or
`SearchSeasonReleasesAsync(seriesId, seasonNumber)` to see the indexer candidates. For Sonarr use the mapped series, season and episodes and examine rejections before choosing.
A pack can produce one history entry per episode with a common `DownloadId`. Marking one entry failed
can mark that download failed for all of its episodes. Compare the earlier `data.guid` or
`data.torrentInfoHash` and take the indexer ID from the current release.
Use `GetBlocklistPageAsync` to inspect entries and call `RemoveBlocklistItemAsync(id)` only after explicitly
selecting the correct entry. Call `GrabReleaseAsync(guid, indexerId)` to submit the selected result.
On an expired search cache, search again and select a fresh candidate. Inspect server state before
retrying after an interruption. Keep GUIDs out of logs.

## Related documentation

- [API contract and coverage](../sonarr-api.md)
- [Resilience configuration](../resilience-registration.md)
- [Logging and tracing](../observability.md)
- [Local client metadata](../local-about.md)

## Inspect and clean up the download queue

Use `SonarrQueueQuery { IncludeUnknownSeriesItems = true }` with `GetQueuePageAsync` or
`EnumerateQueueAsync` to include unmatched downloads. Paged reads omit them by default, and an explicit media
ID filter still excludes them. Unfiltered `GetQueueDetailsAsync` already includes them.

Choose a download action explicitly. For example, this drops a tracked item from the queue and leaves its data in
the download client.

```csharp
await client.RemoveQueueItemAsync(queueItem.Id, new SonarrQueueRemoval
{
    Download = SonarrQueueDownloadAction.LeaveInClient,
}, cancellationToken);
```

`RemoveWithData` deletes the download data. `ChangeCategory` requires support from the download client. Check
`DownloadClientHasPostImportCategory` first when available. `Blocklist` can start another search for a tracked
download. Set `SkipRedownload` together with `Blocklist` to suppress that search. For a pending release, the download
action is irrelevant. Read the queue again if the outcome is uncertain. Check other entries with the same
`DownloadId` before removing an episode from a season pack. The operation applies to the whole tracked download.

Use `LastSearchTime` to distinguish a recorded search from a missing timestamp. A recorded search can return zero
usable releases. Offered release languages and custom-format scores help choose among candidates. Languages are
inferred from release information. Sonarr history can identify an earlier grab by GUID or torrent info hash.

Use `IncludeSeries = true` on a wanted query to read the series alongside each episode. Series and season statistics
can be absent. Use `TotalEpisodeCount` for the whole season size. The percentage uses `EpisodeCount`, which includes
episodes with files and monitored episodes that have aired.

`SetSeriesMonitoredAsync` changes the series flag only. `SearchEpisodesAsync` searches selected episodes regardless
of monitoring. `SearchSeasonAsync` can reject a pack if its series or any episode in the release is unmonitored.
