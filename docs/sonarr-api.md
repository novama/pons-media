# Sonarr API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Sonarr` manages series and reads file metadata, download activity, interactive releases and blocklists. Explicit operations add media, submit searches, grab a selected release, mark failures and remove individual queue or blocklist entries.

| Item | Value |
| --- | --- |
| API | v3 |
| Base path | `/api/v3` |
| Documentation | OpenAPI document (info.version: 3.0.0) |
| Pinned release | Sonarr v4.0.20.3014 |
| Last checked | 2026-12-24 |
| Capability groups | `status.read`, `catalog.read`, `activity.read`, `queue.remove`, `profiles.read`, `monitoring.write`, `rescan.submit`, `search.submit`, `history.mark-failed`, `library.add`, `releases.search`, `releases.grab`, `blocklist.read`, `blocklist.remove`, `commands.read`, `commands.cancel` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client exposes explicit monitoring, rescans, searches and history failure marking, with GET reads for series, catalog lookup, episodes and files, server status/health, profiles,
folders, tags, queue/history, missing/cutoff lists, calendars, disk capacity, custom formats and quality definitions. Catalog lookup does not add or monitor media. See the
[package README](../src/Pons.Sonarr/README.md) for method names and examples.

## Authentication

| Fact | Evidence |
| --- | --- |
| Calls use the configured server root plus `/api/v3`, preserving an optional reverse-proxy prefix | Official; Client |
| Authentication uses `X-Api-Key` | Official; Client |
| `BaseAddress` and `ApiKey` are required and validated at startup; the address excludes `/api/v3` | Client |

## Operations

Paths are relative to `/api/v3`.

| Endpoint | Use in the client |
| --- | --- |
| `GET /system/status`, `/health` | Server information and health issues |
| `GET /qualityprofile`, `/rootfolder`, `/tag` | Quality profiles, media roots and tags |
| `GET /series`, `/series/{id}`, `/series/lookup?term=...` | Series inventory, one series and catalog lookup |
| `GET /episode`, `/episode/{id}` | Series/season, episode-ID or file-ID selection and one episode |
| `GET /episodefile?seriesId=...`, `/episodefile/{id}` | File details by series or file identifier |
| `GET /episodefile?episodeFileIds=...` | Batch selection with repeated file-ID keys |
| `GET /wanted/missing`, `/wanted/cutoff` | Missing episodes and episodes below cutoff rules, with optional embedded series |
| `PUT /series/editor` | Set monitoring for one series without changing seasons or episodes |
| `GET /queue`, `/history` | Paged downloads/imports and history |
| `GET /calendar` | Scheduled episodes with optional series, file and artwork data |
| `GET /diskspace` | Filesystem paths, labels and free/total bytes |
| `GET /customformat` | Custom-format definitions and matching specifications |
| `GET /qualitydefinition` | Quality identities, ordering and file-size limits |
| `GET /queue/status` | Queue counters and diagnostic flags |
| `GET /queue/details` | Active and pending queue entries, including unmatched downloads when unfiltered |
| `DELETE /queue/{id}` | Remove one queue entry using an explicit download action |
| `GET /history/since` | Activity events at or after an explicit timestamp |

Routes and payload contracts come from **Official**. Package methods and validation are **Client** decisions;
see the [package README](../src/Pons.Sonarr/README.md).

### Monitoring and rescan commands

| Endpoint | Client method | Behavior |
| --- | --- | --- |
| `GET /command` | GetCommandsAsync | Retained command snapshots, separate from download queue entries |
| `GET /command/{id}` | GetCommandAsync | One command; HTTP 404 returns null without proving completion |
| `POST /command` | RescanSeriesAsync | Submit only RescanSeries for one positive series ID |
| `PUT /episode/monitor` | SetEpisodesMonitoredAsync | Set monitoring only for an explicit nonempty episode selection |

These are Official endpoint contracts, with the narrow request shapes and behavior established by Source.
SetEpisodesMonitoredAsync requires distinct positive episode IDs and copies the selection before I/O.
It preflights the exact episode set, then sends only EpisodeIds and Monitored. It never writes series or
future-episode monitoring. The caller uses file-ID episode selection when all episodes sharing a file
must be included; the library does not silently expand the selection.

Monitoring responses must identify the exact selection and explicitly confirm the requested value.
Incomplete or mismatched replies throw SonarrException with an unconfirmed outcome rather than
acknowledging success. Preflight checks and response validation are Client behavior, not a transaction:
a file/resource can change between reads and writes. Caller-owned file-version checks remain necessary.

RescanSeriesAsync returns an accepted command identity, not completion. The client submits no search
or monitoring command as part of a rescan, performs no automatic polling and acquires no per-file lease.
Provider configuration and concurrent work still govern what the server does during a scan.

### Catalog identity and explicit download recovery

| Endpoint | Client method | Behavior |
| --- | --- | --- |
| `GET /series?tvdbId=...` | GetSeriesByTvdbIdAsync | Installed-library entries matching one positive catalog ID; an empty array means no match |
| `POST /history/failed/{id}` | MarkHistoryItemFailedAsync | Body-free failure marking of the caller-selected history record |
| `POST /command` | SearchEpisodesAsync | Submit EpisodeSearch for a nonempty selection of distinct positive episode IDs |
| `POST /command` | SearchSeasonAsync | Submit SeasonSearch for a positive series ID and nonnegative season number; zero selects specials |

The routes and command shapes are Source contracts from the pinned controllers and command types.
GetSeriesByTvdbIdAsync filters the installed library, not the remote lookup catalog.
The series endpoint uses TVDB IDs; `LookupSeriesAsync("tmdb:...")` addresses catalog lookup instead.

Failure marking accepts a successful HTTP status without deserializing a result: the pinned controller
returns an empty object, and an empty response is also accepted by the client. HTTP errors, including
404 or 409 when returned, remain SonarrException failures with their status; they are not missing-resource
successes. An unknown ID is not guaranteed to produce a particular status on every server.

Marking history as failed publishes a server-side failed-download event. It can blocklist a release
and initiate recovery according to provider settings.
Sonarr gathers grabbed history by DownloadId, so a season pack or other shared download can affect multiple episodes.
Pons submits no additional search, delete, monitoring or file operation as part of failure marking.
Server-side actions and concurrent activity remain outside that guarantee. Removing a blocklist entry
is not an undo.

Use existing SonarrHistoryQuery filters to inspect imports and grabs: SeriesIds and EpisodeId,
EventTypes (grabbed = 1, downloadFolderImported = 3) and DownloadId. Page through the selected history
and correlate an import with its grabbed record by a nonempty DownloadId. Do not silently substitute
the latest unrelated grab when history is missing or ambiguous. EventType response strings remain open-ended.

Search responses must contain a positive command ID and the expected name (case-insensitive).
Missing, malformed or mismatched acknowledgments throw SonarrException with an unconfirmed outcome.
Unknown command states are preserved. Acceptance is not completion, a grab or a replacement download:
profiles, existing files, blocklists and indexer availability can prevent a replacement.

These POST requests are not replayed by the default resilience pipeline. Custom retry/hedging policies
and outer workflows must preserve that safety. Network failures remain HttpRequestException;
caller cancellation and body deadlines remain OperationCanceledException. A failure after dispatch
does not establish that the server rejected the mutation; inspect state before considering repetition.
The methods never automatically poll or combine failure marking with a search. Logging and tracing
contain only the existing safe operation fields, with no IDs, titles or provider response bodies.

The new interface members have default implementations that fail with NotSupportedException.
Custom implementations remain compatible and must implement each capability they intend to support.
Offline contract fixtures do not establish live mutation compatibility.

### Queued-command cancellation

`CancelQueuedCommandAsync(commandId)` sends a body-free `DELETE /command/{id}`. The pinned
implementation only removes a command while it is queued. A command already started, absent from the
queue or otherwise ineligible produces HTTP 409. The client preserves that refusal; it does not claim
to interrupt a running rescan, cancel downloads or undo completed work. These are Source semantics.

Successful empty 200/204 replies are accepted without JSON parsing. There is no preflight GET that
could turn a state race into a false guarantee; eligibility is checked by the provider when it removes
the queued command. The caller explicitly selects the ID. Token cancellation merely cancels waiting.
DELETE is not automatically retried, including after network interruptions. An uncertain outcome can
be inspected with command reads, but absence or success of the DELETE is not proof of a rescan's completion.

## Models and pagination

### Episode files and related resources

| Fact | Evidence |
| --- | --- |
| File records include series/season identifiers, paths, byte sizes, quality/revision, languages, custom-format scores and media information | Official |
| Audio/video information includes codecs, channels, resolution, dynamic range and server-formatted runtime | Official |
| Queue/history can include related series and episode resources; queue diagnostics are in `statusMessages` | Official |
| The client requests `includeEpisodeFile=true` for cutoff-unmet results so embedded file details can be read | Source: [Cutoff controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/CutoffController.cs); Client |
| Server-local file paths are metadata; these methods do not fetch media contents | Client |
| Unknown response properties are ignored; missing/null list properties are empty, and status strings retain unknown server values | Client |

### Paging and filters

| Fact | Evidence |
| --- | --- |
| Page responses contain `page`, `pageSize`, `sortKey`, `sortDirection`, `totalRecords` and `records` | Official |
| Wanted-list sort fields include `episodes.airDateUtc`, `episodes.lastSearchTime` and `series.sortTitle`; unsupported keys fall back to the default | Source: [Missing controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/MissingController.cs); [paging mapper](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Http/PagingResource.cs) |
| Wanted-list monitoring defaults to true. Monitored results require both the episode and its series to be monitored; false also includes episodes whose series is unmonitored | Source: [Missing controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/MissingController.cs); [cutoff controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/CutoffController.cs) |
| New query methods default to page 1 and size 50; queue sorting is `timeleft` ascending, history is `date` descending, wanted lists are `episodes.airDateUtc` ascending | Client, aligned with controller defaults |
| Typed queue queries expose series IDs, statuses, protocol and related-resource includes; history queries add event codes, episode ID and download ID | Official; Client |
| Array values use repeated keys. Resource identifiers are positive; history event code zero is allowed | Client |

The existing `GetQueueAsync` and `GetHistoryAsync` signatures keep their defaults. Query-based methods have
distinct names. Upgrade eligibility remains the server's decision.

### Calendar and quality reads

`GetCalendarAsync` accepts `SonarrCalendarQuery`. Optional `Start` and `End` timestamps are serialized
in ISO 8601 format with their offsets; when both are supplied, End must not precede Start. The client
leaves omitted dates and monitoring flags to the server. `IncludeUnmonitored` maps to `unmonitored`.
Calendar tags are a single comma-separated server filter, supporting labels or identifiers accepted by
the server. Empty tags and commas inside a tag are rejected rather than changing the requested selection.

`IncludeSeries`, `IncludeEpisodeFile` and `IncludeEpisodeImages` control optional embedded data. Returned
episodes expose `Series`, `EpisodeFile` and `Images`; missing or null images become an empty list.

`GetDiskSpaceAsync` returns byte counts as 64-bit integers. `GetQualityDefinitionsAsync` reports minimum,
maximum and preferred sizes in megabytes per minute; a null maximum is preserved. These limits describe
server rules rather than a new client-side quality decision.

`GetCustomFormatsAsync` returns named matching specifications. Each field's `Value` is a nullable
`JsonElement`, preserving string, numeric, boolean, array and object values. New format, field, disk-space
and definition models retain unmodeled data in `AdditionalData`.

Existing `GetQualityProfilesAsync` responses now expose `MinUpgradeFormatScore` and `FormatItems`.
Each format item contains a `Format` identifier, name and signed score. Join `Format` to the custom-format
definition's `Id`; negative scores remain negative. Missing or null format-item lists become empty lists.

These are unpaginated GET reads. They do not start searches, scans, downloads, renaming or setting changes.
The reference check includes these new reads and the quality-profile schema, rather than a claim of full
upstream API coverage.

### Episode selection and related data

`QueryEpisodesAsync(SonarrEpisodeQuery)` exposes the Official episode-list filters and include flags.
The pinned controller prioritizes series selection, then episode IDs, then file ID. To avoid silently
ignoring filters, the Client requires exactly one of:

- `SeriesId`, optionally with `SeasonNumber`. Season zero selects specials; negative seasons are rejected.
- Nonempty `EpisodeIds`, sent as repeated `episodeIds` keys.
- `EpisodeFileId`, which may return multiple episodes for a multi-episode file.

All resource IDs must be positive. `SeasonNumber` requires `SeriesId`; conflicting selectors and a
selection without a selector are rejected before HTTP. `IncludeSeries`, `IncludeEpisodeFile` and
`IncludeImages` request related data; explicit false values are retained and omitted flags use server
defaults. The response is an unpaginated array of `SonarrEpisode` records, with an empty array accepted
when no episodes match. HTTP 404 remains an API error for this list read.

The existing `GetEpisodesAsync(seriesId)` and `GetEpisodeAsync(id)` methods retain their signatures and
behavior. This query does not edit monitoring, refresh metadata or download files/artwork. Returned URLs
and file paths describe server resources; the client does not fetch their contents automatically.

### Queue diagnostics and incremental history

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

### Presence and command snapshots

`MonitoredState` is nullable on SonarrEpisode and SonarrSeries: omitted/null means unknown,
and explicit false remains false. `HasMonitoredValue` is a convenience presence check. Existing
`Monitored` booleans remain compatibility views and return false for unknown; readiness decisions must
use the nullable state or presence check. Presence indicators are not provider-supplied fields. If an
application persists snapshots, it must retain unknown state explicitly rather than infer evidence from
the legacy boolean. Nullable file DateAdded values remain nullable.

SonarrCommand preserves an optional Id, raw Status/Result strings, timestamps and optional command Body.
The pinned states are queued, started, completed, failed, aborted, cancelled and orphaned. Missing or
future states are unknown, not idle; completed alone does not establish a successful Result. Command
history is retained/cleaned by the server, so a missing command is not evidence of successful completion.
Messages, bodies and extension fields may contain private paths and should not be logged indiscriminately.

### Enumeration

The following are **Client** behaviors:

- Queue, history, missing and upgrade-needed async iterators fetch on demand and do not prefetch after
  early disposal. They adopt the returned page size and check page progression.
- Empty pages stop iteration. Inconsistent paging metadata and page-limit exhaustion throw
  `SonarrException`; `maxPages` defaults to 1000 and must be positive.
- Cancellation can come from the method or `WithCancellation`, including between yielded items.
  Arithmetic uses 64-bit intermediates. Enumeration is not a transactional snapshot and may have
  yielded items before a later failure.

## Errors and limits

The following are **Client** behaviors:

- HTTP 404 becomes null only for single-resource reads. Other HTTP failures, invalid JSON or missing
  response values throw `SonarrException`. Transport and cancellation exceptions retain their .NET types.
- Response bodies have a configurable deadline independent of the HTTP pipeline. Partial body reads
  are not retried. Provider exception messages exclude raw response bodies, credentials and query values.

### Explicit-write transport behavior

The default factory registration disables redirects and automatic retries for unsafe HTTP methods,
including PUT and POST; transient GET failures may still retry. No hedging is configured. Consumers
that replace the handler or resilience pipeline own the resulting redirect/replay policy. Setting the
same monitoring value is a repeatable desired-state operation, but these methods do not replay it
automatically. Command submission may deduplicate on the server, but is not promised to be idempotent.

Cancellation, a connection interruption, an invalid acknowledgment or an HTTP failure after dispatch
can leave a mutation outcome uncertain. The client preserves standard network/cancellation exceptions;
it does not infer rollback, perform a compensating write or resubmit a scan. Callers inspect monitoring
or command state before choosing any recovery action. No API here provides atomic stale-file rejection.

## Compatibility and limitations

The sampled server has no series, so populated episode selection, season filtering and related-resource
includes remain contract-fixture tested. An unmatched file-ID selection returned an empty array.
A nonexistent episode-ID selection returned HTTP 500, reproduced with a direct authenticated GET outside
the client. Empty results are therefore not guaranteed for every unmatched selector; server failures
remain `SonarrException`, rather than being converted into empty arrays. No server-log diagnosis was made.

Queue status, queue details and recent history-since reads succeeded against the pinned server with
empty queues/history. Populated diagnostic records and filter combinations remain contract-fixture tested.

Sampled calls to the four new reads and quality-profile reads succeeded against the pinned server
release. Calendars, custom-format definitions and profile mappings were empty in those samples, so populated
representations and filter combinations remain contract-fixture tested.

Populated series, episode and file payloads, single-resource/file reads and series-filtered queue/history
requests remain fixture-tested rather than live-confirmed. Catalog lookup and deliberate failure paths are
also outside the sampled server coverage.

Monitoring/rescan writes and their conservative reply validation are offline contract-tested, not
live-mutated. Command lists/status reads are separate snapshots, not a transactional exclusion of
scheduled or manual work. These operations do not implement application handoff, publication or recovery policy.

Command listing and an identified command-detail read succeeded with populated responses against the
pinned server. Missing/unknown command state and unconfirmed mutation results remain fixture-tested.

## Operation diagnostics

The client offers Debug completion events and optional logical-operation tracing with allowlisted fields.
Timing includes response reading and validation. These signals do not establish server-side completion
or mutation rollback. See [logging and operation tracing](observability.md) for opt-in configuration,
privacy boundaries and the default no-replay policy for unsafe HTTP methods.


The standard pipeline is enabled by default and can be skipped through the eager provider-specific
registration callback. Existing overloads retain their defaults. See [resilience registration](resilience-registration.md)
for tuning, opting out and the client/application behaviors that remain active.

## Adding media and selecting releases

| Method | Endpoint relative to `/api/v3` | Behavior |
| --- | --- | --- |
| `AddSeriesAsync` | `POST /series` | Add media by TVDB ID with the chosen profile, root and monitoring settings |
| `SearchEpisodeReleasesAsync` | `GET /release?episodeId=…` | Query indexers for an episode |
| `SearchSeasonReleasesAsync` | `GET /release?seriesId=…&seasonNumber=…` | Query indexers for a season, including season 0 |
| `GrabReleaseAsync` | `POST /release` | Submit a cached release by GUID and indexer ID |
| `GetBlocklistPageAsync` | `GET /blocklist?seriesIds=…` | Page through blocklist entries with optional repeated series IDs |
| `RemoveBlocklistItemAsync` | `DELETE /blocklist/{id}` | Remove one entry and acknowledge by status |

Add requests default to no search. The response must contain a positive installed ID and the requested
catalog ID. For HTTP 400 validation responses, the client exposes `AlreadyAdded` or
`InvalidRootFolder` in `SonarrException.ErrorCode` when recognized. Raw validation text and values
are excluded from errors. These mappings follow the pinned validation contract and fixtures.

Sonarr v4.0.20.3014 sets series-level monitoring to `false` when `addOptions.monitor` is `none`.
This applies to the default `SonarrAddSeriesRequest`, which sends `Monitor = "none"` and `Monitored = true`.
To add a monitored series, use `Monitored = true` with a mode such as `Monitor = "future"`.
[Sonarr add-series service](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/Tv/AddSeriesService.cs#L138-L141)

`SonarrSeries.Seasons` exposes season numbers and monitoring state. After adding a series, its episode
list may remain empty until the server refreshes it.

Interactive searches query live indexers. The default resilience pipeline allows 90 seconds for the
response headers and does not retry the search. Caller deadlines, HTTP client timeouts and separate
body deadlines still apply. Sonarr results can include other seasons and unrequested episodes. Use the mapped
fields and rejection reasons to evaluate candidates. Unmapped fields can be null.
A GUID can carry credentials. The client omits download and magnet URLs and excludes release data
from its diagnostic events and the release record's `ToString()`.

The pinned server caches releases for 30 minutes. HTTP 404 means the cached release is unavailable or Sonarr could not resolve its series or episodes.
HTTP 409 indicates an indexer fetch failure. Search again before explicitly choosing another release.
Successful grab and blocklist deletion responses acknowledge by status. A grab acknowledgment
confirms submission only. Removing a blocklist entry does not start a search or undo previous actions.
Writes and error paths were exercised with offline fixtures.

## References

### Official documentation

<!-- BEGIN GENERATED API REFERENCES -->
- [Release-pinned OpenAPI document](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/openapi.json)
<!-- END GENERATED API REFERENCES -->

### Upstream implementation

- [Release controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Indexers/ReleaseController.cs)
- [Blocklist controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Blocklist/BlocklistController.cs)
- [Add validation](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/Validation/Paths/SeriesExistsValidator.cs)

- [Failure-marking controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/History/HistoryController.cs)
- [Failed-download effects](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/Download/FailedDownloadService.cs)
- [Search command](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/IndexerSearch/EpisodeSearchCommand.cs)
- [Season search command](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/IndexerSearch/SeasonSearchCommand.cs)
- [Installed-series selection](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Series/SeriesController.cs)
- [Catalog lookup identifiers](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/MetadataSource/SkyHook/SkyHookProxy.cs)

- [Cutoff controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/CutoffController.cs)
- [Missing controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/MissingController.cs)
- [Paging mapper](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Http/PagingResource.cs)

- [Calendar controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Calendar/CalendarController.cs)

- [Queue details controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Queue/QueueDetailsController.cs)
- [History controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/History/HistoryController.cs)
- [Inclusive history selection](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/History/HistoryRepository.cs)

- [Episode selection controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Episodes/EpisodeController.cs)
- [Episode response resource](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Episodes/EpisodeResource.cs)

- [Command controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Commands/CommandController.cs)
- [Command states](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/Messaging/Commands/CommandStatus.cs)
- [Rescan command](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/MediaFiles/Commands/RescanSeriesCommand.cs)

- [Queued cancellation eligibility](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/Messaging/Commands/CommandQueueManager.cs)

## Search snapshots and queue cleanup

**Source**: [queue controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Queue/QueueController.cs),
[queue details controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Queue/QueueDetailsController.cs),
[release resource](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Indexers/ReleaseResource.cs) and
[release search service](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/IndexerSearch/ReleaseSearchService.cs).

- `LastSearchTime` records an automatic, manual or interactive search that dispatched to at least one eligible indexer.
  An indexer can fail, report nothing or return rejected releases. RSS matching does not update the value. Null means
  no recorded search. A run with no eligible indexers leaves the existing value untouched.
- `GetQueueAsync` uses the server default of excluding unmatched downloads. `GetQueuePageAsync` and
  `EnumerateQueueAsync` opt in with `IncludeUnknownSeriesItems`. Null omits the flag. An unmatched item has no
  series ID and can also lack an episode ID. A media ID filter still excludes unmatched items.
  Unfiltered `GetQueueDetailsAsync` already includes them.
- Offered release languages are inferred, usually from the release name, and may include `Unknown` or the original
  language. They do not verify tracks. Custom formats and signed scores reflect provider decisions. Missing or null
  language and format lists are empty. Compare history GUID or torrent info hash separately to identify an earlier Sonarr grab.

`RemoveQueueItemAsync` explicitly sends all four query flags. `RemoveWithData` deletes the download and its data.
`ChangeCategory` asks the client to move it to the post-import category. The nullable
`DownloadClientHasPostImportCategory` reports the server's indication of support. An unsupported action can fail on
the server. `LeaveInClient` without blocklisting tells Sonarr to ignore the tracked download. Blocklisting marks a
tracked download as failed and can trigger another search unless `SkipRedownload` is set. A pending release can
be dropped and blocklisted without acting on a download client.
For a season pack, inspect all queue entries with the same `DownloadId` before removing any one entry. The action
applies to the whole tracked download.

HTTP 404 means the entry is absent. HTTP 400 can mean the selected download client is missing. Success is acknowledged
by status. The standard pipeline makes one attempt. After an uncertain outcome, read the queue before repeating the
action. The write contract is verified offline and remains unconfirmed live.

### Series statistics, wanted lists and monitoring

`GetAllSeriesAsync` and `GetSeriesAsync` can provide series and season statistics. Embedded or lookup series can
omit them. Null indicates absence. `EpisodeCount` counts episodes with files and monitored episodes that have aired.
`TotalEpisodeCount` counts all episodes and `EpisodeFileCount` counts episodes with files. The percentage uses
`EpisodeCount` as its denominator and returns zero when the denominator is zero. Unmonitoring a missing episode
can raise the percentage. Series season counts exclude specials.
**Source**: [statistics repository](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/SeriesStats/SeriesStatisticsRepository.cs),
[series statistics resource](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Series/SeriesStatisticsResource.cs) and
[season statistics resource](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Series/SeasonStatisticsResource.cs).

`SonarrWantedQuery.IncludeSeries` requests the embedded series object on missing and cutoff pages. Both enumerators
preserve the flag. Null uses the server default.

`SetSeriesMonitoredAsync` checks the series ID, sends only `seriesIds` and `monitored` to `PUT /series/editor`,
and requires the accepted response to identify exactly that series with the requested state. Only the series flag
changes. Seasons and episodes retain their settings. The standard pipeline makes one write attempt. This write is
contract-tested offline and remains unconfirmed live. **Source**:
[series editor controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Series/SeriesEditorController.cs).

`SearchEpisodesAsync` searches each ID separately and bypasses series and episode monitoring checks.
`SearchSeasonAsync` applies those checks, so a season pack can be rejected if any matched episode is unmonitored.
**Source**: [episode search](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/IndexerSearch/EpisodeSearchService.cs),
[season search](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/IndexerSearch/SeasonSearchService.cs) and
[monitoring specification](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/DecisionEngine/Specifications/RssSync/MonitoredEpisodeSpecification.cs).
