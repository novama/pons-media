# Pons.Radarr client guide

Resilient Radarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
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
Monitoring changes and file-rescan submissions are explicit methods described below. Catalog reads do not start searches or downloads.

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

## Explicit monitoring and file rescans

`SetMovieMonitoredAsync(movieId, monitored)` updates exactly one movie using the narrow movie editor. It sends only MovieIds and Monitored, preserving unrelated settings.
The client preflights identity and verifies that the response explicitly confirms the exact selection and
desired state. Missing, partial or mismatched replies throw RadarrException. These checks are not atomic
file-version guards; applications must check their own expected file identity around the operation.

`RescanMovieAsync(movieId)` submits only RescanMovie and returns an accepted command ID.
`GetCommandsAsync` and `GetCommandAsync` expose retained command status independently of download queues.
Acceptance does not mean completion; missing/unknown statuses or a missing command do not mean successful
completion. Inspect the result as well as the state. There is no automatic polling, search or monitoring
change submitted with a rescan; the server's own configuration and concurrent work still apply.

```csharp
var updated = await client.SetMovieMonitoredAsync(movieId, false, cancellationToken);
var accepted = await client.RescanMovieAsync(movieId, cancellationToken);
var command = await client.GetCommandAsync(accepted.Id!.Value, cancellationToken);
```

These calls mutate server state. The default factory pipeline never automatically retries PUT/POST and
disables redirects; GET failures may retry. Cancellation or an error after sending does not undo a server
action. Inspect state before choosing to repeat an uncertain operation. Consumers replacing the pipeline
or primary handler must preserve their desired replay/redirect policy.

## Presence-aware state

`MonitoredState` on RadarrMovie distinguishes unknown (null) from explicit false.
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

## Batch movie monitoring

`SetMoviesMonitoredAsync(movieIds, monitored)` accepts a copied nonempty selection of distinct positive
IDs. It checks each selected identity with a targeted GET, then performs one narrow PUT. It sends no
unrelated movie settings and requires a reply identifying exactly the selection with confirmed states.
Response order follows the server. Preflight reads and validation are not a transaction or file-version lease.

```csharp
var updated = await client.SetMoviesMonitoredAsync([7, 8], false, cancellationToken);
```



## Catalog identity and explicit search submissions

`GetMoviesByTmdbIdAsync(tmdbId)` queries only the installed library and returns an empty list if absent.
It avoids downloading the whole library to match one external identifier.

The following example submits a search only after the application has deliberately selected the
installed movies. It does not mark history as failed or poll automatically.

```csharp
var movies = await client.GetMoviesByTmdbIdAsync(tmdbId, cancellationToken);
if (movies.Count > 0)
{
    var accepted = await client.SearchMoviesAsync(
        movies.Select(movie => movie.Id).ToArray(), cancellationToken);
    var state = await client.GetCommandAsync(accepted.Id!.Value, cancellationToken);
}
```

Search ID lists must be nonempty, distinct and positive; Pons copies the selection before I/O.
A command response confirms acceptance only. Read command status separately and inspect its result;
completion does not guarantee a grab, download or replacement.

## Selecting history before marking a download failed

Use the existing paged history API rather than title matching or a whole-library read:

```csharp
var history = await client.GetHistoryPageAsync(new RadarrHistoryQuery
{
    MovieIds = [movieId],
    EventTypes = [1, 3], // Grabbed and downloadFolderImported in the pinned API.
    PageSize = 100,
}, cancellationToken);
```

Continue through the filtered history when needed. Match the relevant import to a grabbed record using
its nonempty DownloadId, together with the expected media identity. If correlation is missing or
ambiguous, stop and let the application decide; do not fall back to the most recent unrelated grab.

After the application has selected the appropriate history record, it can explicitly call
`MarkHistoryItemFailedAsync(historyId, cancellationToken)`. This sends a body-free POST and accepts
an empty successful response or the provider's empty JSON object. Error statuses throw RadarrException.

Marking a download failed can blocklist its release and trigger server-managed recovery.
Do not unconditionally follow it with another search: the server may already have started one.
These methods are separate primitives, not a transactional `DownloadAgain` workflow. Pons performs
no local file deletion; server settings and concurrent actions still govern provider-side effects.

The default pipeline does not retry these writes. Applications replacing resilience or wrapping calls
with retries must preserve that rule. Cancellation, timeouts or network failures after dispatch can
leave the outcome uncertain; they do not prove rejection or roll back an accepted action. Reconcile
available server state before deciding whether to repeat a call. Custom implementations of the client
interface receive NotSupportedException for these new methods until they implement them.

## Add media and choose a release

Use `AddMovieAsync` with a TMDB ID, title, quality profile and server root folder. Tags must
be distinct positive IDs. Leave `SearchForMovie` false to add without searching.
If the server rejects an add, check `ErrorCode` on the provider exception for recognized duplicate or
root-folder validation failures. After an uncertain add, reconcile by TMDB ID before retrying.

Call `SearchReleasesAsync(movieId)` to see the indexer candidates. Compare the offered GUID,
indexer ID or info hash against the selected grabbed history record when matching a prior download.
Use `GetMovieBlocklistAsync` to inspect entries and call `RemoveBlocklistItemAsync(id)` only after explicitly
selecting the correct entry. Call `GrabReleaseAsync(guid, indexerId)` to submit the selected result.
On an expired search cache, search again and select a fresh candidate. Inspect server state before
retrying after an interruption. Keep GUIDs out of logs.

## Related documentation

- [API contract and coverage](../radarr-api.md)
- [Resilience configuration](../resilience-registration.md)
- [Logging and tracing](../observability.md)
- [Local client metadata](../local-about.md)

## Inspect and clean up the download queue

Use `RadarrQueueQuery { IncludeUnknownMovieItems = true }` with `GetQueuePageAsync` or
`EnumerateQueueAsync` to include unmatched downloads. Paged reads omit them by default, and an explicit media
ID filter still excludes them. Unfiltered `GetQueueDetailsAsync` already includes them.

Choose a download action explicitly. For example, this drops a tracked item from the queue and leaves its data in
the download client.

```csharp
await client.RemoveQueueItemAsync(queueItem.Id, new RadarrQueueRemoval
{
    Download = RadarrQueueDownloadAction.LeaveInClient,
}, cancellationToken);
```

`RemoveWithData` deletes the download data. `ChangeCategory` requires support from the download client. Check
`DownloadClientHasPostImportCategory` first when available. `Blocklist` can start another search for a tracked
download. Set `SkipRedownload` together with `Blocklist` to suppress that search. For a pending release, the download
action is irrelevant. Read the queue again if the outcome is uncertain.

Use `LastSearchTime` to distinguish a recorded search from a missing timestamp. A recorded search can return zero
usable releases. Offered release languages and custom-format scores help choose among candidates. Languages are
inferred from release information. Radarr release history can identify a previously grabbed or failed release.
