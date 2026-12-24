# Radarr API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Radarr` manages movies and reads file metadata, download activity, interactive releases and blocklists. Explicit operations add media, submit searches, grab a selected release, mark failures and remove individual queue or blocklist entries.

| Item | Value |
| --- | --- |
| API | v3 |
| Base path | `/api/v3` |
| Documentation | OpenAPI document (info.version: 3.0.0) |
| Pinned release | Radarr v7.0.3.10918 |
| Last checked | 2026-12-24 |
| Capability groups | `status.read`, `catalog.read`, `activity.read`, `queue.remove`, `profiles.read`, `monitoring.write`, `rescan.submit`, `search.submit`, `history.mark-failed`, `library.add`, `releases.search`, `releases.grab`, `blocklist.read`, `blocklist.remove`, `commands.read`, `commands.cancel` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client exposes explicit monitoring, rescans, searches and history failure marking, with GET reads for movies, catalog lookup, files, server status/health, profiles, folders, tags,
queue/history, missing/cutoff lists, calendars, disk capacity, custom formats, quality definitions and collections. Catalog lookup does not add or monitor media. See the [package
README](../src/Pons.Radarr/README.md) for method names and examples.

## Authentication

| Fact | Evidence |
| --- | --- |
| Calls use the configured server root plus `/api/v3`; a reverse-proxy path remains part of that root | Official; Client |
| Authentication uses the `X-Api-Key` header | Official; Client |
| Required `BaseAddress` and `ApiKey` options are validated at startup; the supplied address excludes `/api/v3` | Client |

## Operations

All paths below are relative to `/api/v3`.

| Endpoint | Use in the client |
| --- | --- |
| `GET /system/status`, `/health` | Server information and health issues |
| `GET /qualityprofile`, `/rootfolder`, `/tag` | Quality profiles, media roots and tag definitions |
| `GET /movie`, `/movie/{id}`, `/movie/lookup?term=...` | Library listing, one movie and catalog lookup |
| `GET /moviefile?movieId=...`, `/moviefile/{id}` | File details by movie or file identifier |
| `GET /moviefile?movieFileIds=...` | Batch file selection using repeated `movieFileIds` keys |
| `GET /wanted/missing`, `/wanted/cutoff` | Missing files and media below the server's cutoff rules |
| `GET /queue`, `/history` | Paged downloads/imports and activity history |
| `GET /calendar` | Movie release dates |
| `GET /diskspace` | Filesystem paths, labels and free/total bytes |
| `GET /customformat` | Custom-format definitions and matching specifications |
| `GET /qualitydefinition` | Quality identities, ordering and file-size limits |
| `GET /collection`, `/collection?tmdbId=...`, `/collection/{id}` | Known collections, TMDb selection and a single Radarr collection |
| `GET /queue/status` | Queue counters and diagnostic flags |
| `GET /queue/details` | Active and pending queue entries, including unmatched downloads when unfiltered |
| `DELETE /queue/{id}` | Remove one queue entry using an explicit download action |
| `GET /history/since` | Activity events at or after an explicit timestamp |

The endpoint contracts come from **Official**. Which operations are exposed, their method names and argument
validation are **Client** decisions; see the [package README](../src/Pons.Radarr/README.md).

### Monitoring and rescan commands

| Endpoint | Client method | Behavior |
| --- | --- | --- |
| `GET /command` | GetCommandsAsync | Retained command snapshots, separate from download queue entries |
| `GET /command/{id}` | GetCommandAsync | One command; HTTP 404 returns null without proving completion |
| `POST /command` | RescanMovieAsync | Submit only RescanMovie for one positive movie ID |
| `PUT /movie/editor` | SetMovieMonitoredAsync | Set one movie monitoring flag |

These are Official endpoint contracts, with the narrow request shapes and behavior established by Source.
SetMovieMonitoredAsync uses the supported movie-editor endpoint with exactly one MovieIds entry and
Monitored. It does not serialize the curated RadarrMovie DTO back as a full movie update. No profile,
path, tag, availability or move-file fields are sent, so unrelated settings remain under server control.
A single-movie preflight GET reports HTTP failures, including missing resources, before sending the PUT.

Monitoring responses must identify the exact selection and explicitly confirm the requested value.
Incomplete or mismatched replies throw RadarrException with an unconfirmed outcome rather than
acknowledging success. Preflight checks and response validation are Client behavior, not a transaction:
a file/resource can change between reads and writes. Caller-owned file-version checks remain necessary.

RescanMovieAsync returns an accepted command identity, not completion. The client submits no search
or monitoring command as part of a rescan, performs no automatic polling and acquires no per-file lease.
Provider configuration and concurrent work still govern what the server does during a scan.

### Catalog identity and explicit download recovery

| Endpoint | Client method | Behavior |
| --- | --- | --- |
| `GET /movie?tmdbId=...` | GetMoviesByTmdbIdAsync | Installed-library entries matching one positive catalog ID; an empty array means no match |
| `POST /history/failed/{id}` | MarkHistoryItemFailedAsync | Body-free failure marking of the caller-selected history record |
| `POST /command` | SearchMoviesAsync | Submit MoviesSearch for a nonempty selection of distinct positive movie IDs |

The routes and command shapes are Source contracts from the pinned controllers and command types.
GetMoviesByTmdbIdAsync filters the installed library, not the remote lookup catalog.

Failure marking accepts a successful HTTP status without deserializing a result: the pinned controller
returns an empty object, and an empty response is also accepted by the client. HTTP errors, including
404 or 409 when returned, remain RadarrException failures with their status; they are not missing-resource
successes. An unknown ID is not guaranteed to produce a particular status on every server.

Marking history as failed publishes a server-side failed-download event. It can blocklist a release
and initiate recovery according to provider settings.
Pons submits no additional search, delete, monitoring or file operation as part of failure marking.
Server-side actions and concurrent activity remain outside that guarantee. Removing a blocklist entry
is not an undo.

Use existing RadarrHistoryQuery filters to inspect imports and grabs: MovieIds,
EventTypes (grabbed = 1, downloadFolderImported = 3) and DownloadId. Page through the selected history
and correlate an import with its grabbed record by a nonempty DownloadId. Do not silently substitute
the latest unrelated grab when history is missing or ambiguous. EventType response strings remain open-ended.

Search responses must contain a positive command ID and the expected name (case-insensitive).
Missing, malformed or mismatched acknowledgments throw RadarrException with an unconfirmed outcome.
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

### Batch movie monitoring

`SetMoviesMonitoredAsync(movieIds, monitored)` extends the same narrow editor operation to distinct,
positive movie IDs. The client copies the selection, checks each selected identity, then sends one PUT
with only MovieIds and Monitored. The pinned movie-list API has no movie-ID batch filter, so the client
uses one targeted GET per selected movie rather than fetching the entire library. Every preflight read
finishes before any write; a failed/mismatched identity prevents that write.

The response must contain exactly the selected IDs once each, with explicit matching monitoring values;
server response order is preserved. Partial/mismatched replies are unconfirmed outcomes. These Client
checks do not establish a transaction or atomic stale-file rejection. PUT is not automatically replayed.
The existing single-movie method uses the same validation and confirmation implementation.

## Models and pagination

### Files and response shapes

| Fact | Evidence |
| --- | --- |
| File records carry byte size, paths, quality/revision, languages, custom-format scores and audio/video metadata | Official |
| Paths describe files on the Radarr server; reading a file record does not download its contents | Official; Client |
| Queue records can contain `statusMessages` describing download/import problems | Official |
| Related movie data is read when supplied through `includeMovie` | Official; Client |
| Existing library models retain selected fields; new rule/storage models preserve additional fields. Missing/null list properties are empty | Client |
| Server-defined status strings are preserved rather than restricted to a closed enum | Client |

### Paging and filters

| Fact | Evidence |
| --- | --- |
| Queue, history and wanted lists use `page`, `pageSize`, `sortKey`, `sortDirection`, `totalRecords` and `records` | Official |
| Wanted-list sorting uses qualified fields such as `movieMetadata.sortTitle`; an unsupported sort key falls back to the controller default | Source: [Missing controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/MissingController.cs); [paging mapper](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Http/PagingResource.cs) |
| Omitting wanted-list `monitored` means monitored movies only; `false` selects unmonitored movies | Source: [Missing controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/MissingController.cs); [cutoff controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/CutoffController.cs) |
| New query methods default to page 1, size 50: queue sorts by `timeleft` ascending, history by `date` descending, wanted lists by `movieMetadata.sortTitle` ascending | Client, aligned with controller defaults |
| Typed queue filters expose movie IDs, statuses, protocol and related-movie inclusion; history filters expose movie IDs, event codes, download ID and related-movie inclusion | Official; Client |
| Array filters use repeated query keys; resource IDs must be positive, but history event code zero is accepted | Client |

`GetQueueAsync` and `GetHistoryAsync` retain their existing signatures and server-default sorting. The new
`GetQueuePageAsync` and `GetHistoryPageAsync` methods accept typed query records. Cutoff-unmet lists follow
Radarr's rules; the client does not calculate upgrade eligibility itself.

### Calendar and quality reads

`GetCalendarAsync` accepts `RadarrCalendarQuery`. Optional `Start` and `End` timestamps are serialized
in ISO 8601 format with their offsets; when both are supplied, End must not precede Start. The client
leaves omitted dates and monitoring flags to the server. `IncludeUnmonitored` maps to `unmonitored`.
Calendar tags are a single comma-separated server filter, supporting labels or identifiers accepted by
the server. Empty tags and commas inside a tag are rejected rather than changing the requested selection.

Movie responses expose nullable `InCinemas`, `DigitalRelease` and `PhysicalRelease` timestamps.

`GetDiskSpaceAsync` returns byte counts as 64-bit integers. `GetQualityDefinitionsAsync` reports minimum,
maximum and preferred sizes in megabytes per minute; a null maximum is preserved. These limits describe
server rules rather than a new client-side quality decision.

`GetCustomFormatsAsync` returns named matching specifications. Each field's `Value` is a nullable
`JsonElement`, preserving string, numeric, boolean, array and object values. New format, field, disk-space
and definition models retain unmodeled data in `AdditionalData`.

Existing `GetQualityProfilesAsync` responses now expose `MinUpgradeFormatScore` and `FormatItems`.
Each format item contains a `Format` identifier, name and signed score. Join `Format` to the custom-format
definition's `Id`; negative scores remain negative. Missing or null format-item lists become empty lists.
The profile language is exposed when supplied by the server.

These are unpaginated GET reads. They do not start searches, scans, downloads, renaming or setting changes.
The reference check includes these new reads and the quality-profile schema, rather than a claim of full
upstream API coverage.

### Movie collections

`GetCollectionsAsync` reads the server's known collections, optionally filtered by a positive TMDb
collection ID. A selection without a match returns an empty array. `GetCollectionAsync` instead takes
a positive **Radarr collection ID**; HTTP 404 returns null. These are unpaginated reads, not a general
TMDb collection search or an instruction to add, monitor or search for movies.

`RadarrCollectionDetails` contains artwork, tags, server settings and collection members. Each
`RadarrCollectionMovie` uses a TMDb movie ID and may be absent from the Radarr library.
`IsExisting` and `IsExcluded` describe membership/exclusion state; the server's `MissingMovies`
count excludes members already in the library or excluded by its rules. This is distinct from a
library movie that exists but has no downloaded file. `SearchOnAdd` reports a setting without executing it.
`Folder` is the server-computed movie folder name, not a downloaded file or guaranteed absolute path.

Status and availability values remain strings. Collection, member and artwork models preserve additional
fields; missing/null list properties become empty lists. Member `Ratings` preserves the source-keyed
JSON object rather than assuming every rating source uses the same scale. These facts follow the
Official schemas and pinned collection implementation; normalization and validation are Client behavior.

### Queue diagnostics and incremental history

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

### Presence and command snapshots

`MonitoredState` is nullable on RadarrMovie: omitted/null means unknown,
and explicit false remains false. `HasMonitoredValue` is a convenience presence check. Existing
`Monitored` booleans remain compatibility views and return false for unknown; readiness decisions must
use the nullable state or presence check. Presence indicators are not provider-supplied fields. If an
application persists snapshots, it must retain unknown state explicitly rather than infer evidence from
the legacy boolean. Nullable file DateAdded values remain nullable.

RadarrCommand preserves an optional Id, raw Status/Result strings, timestamps and optional command Body.
The pinned states are queued, started, completed, failed, aborted, cancelled and orphaned. Missing or
future states are unknown, not idle; completed alone does not establish a successful Result. Command
history is retained/cleaned by the server, so a missing command is not evidence of successful completion.
Messages, bodies and extension fields may contain private paths and should not be logged indiscriminately.

### Enumeration

The following are **Client** behaviors:

- `EnumerateQueueAsync`, `EnumerateHistoryAsync`, `EnumerateMissingMoviesAsync` and
  `EnumerateUpgradeNeededMoviesAsync` fetch lazily. Early disposal does not prefetch another page.
- Iterators adopt a server-reported page size, check page progression, and stop on empty pages or
  reported completion. Invalid paging metadata throws `RadarrException`.
- `maxPages` defaults to 1000. If more results remain at the limit, iteration throws rather than
  silently truncating. Paging arithmetic uses 64-bit intermediates.
- Cancellation works through the method token or `WithCancellation`, including between yielded items.
  Results are not a transactional snapshot; concurrent changes can cause omissions or duplicates.

## Errors and limits

The following are **Client** behaviors:

- Only single-resource methods translate HTTP 404 into null. Other HTTP errors, malformed JSON and
  missing response values throw `RadarrException`. Network and cancellation exceptions retain their .NET types.
- Response bodies have a separate configurable deadline. Partial body reads are not retried.
  Raw provider bodies, credentials and query values are excluded from provider exception messages.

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

Collection listing, TMDb collection selection and single-collection reads succeeded with populated
responses against the pinned server. Unknown future fields, null lists and excluded-member combinations
remain contract-fixture tested.

Queue status, queue details and recent history-since reads succeeded against the pinned server with
empty queues/history. Populated diagnostic records and filter combinations remain contract-fixture tested.

Sampled calls to the four new reads and quality-profile reads succeeded against the pinned server
release. Calendars, custom-format definitions and profile mappings were empty in those samples, so populated
representations and filter combinations remain contract-fixture tested.

Sampled read-only compatibility does not cover catalog lookup, every filter/sort combination, not-found
responses or deliberate failures. Successful empty results do not establish populated record shapes.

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
| `AddMovieAsync` | `POST /movie` | Add media by TMDB ID with the chosen profile, root and monitoring settings |
| `SearchReleasesAsync` | `GET /release?movieId=…` | Query indexers for a movie |
| `GrabReleaseAsync` | `POST /release` | Submit a cached release by GUID and indexer ID |
| `GetMovieBlocklistAsync` | `GET /blocklist/movie?movieId=…` | List blocklist entries for one movie |
| `RemoveBlocklistItemAsync` | `DELETE /blocklist/{id}` | Remove one entry and acknowledge by status |

Add requests default to no search. The response must contain a positive installed ID and the requested
catalog ID. For HTTP 400 validation responses, the client exposes `AlreadyAdded` or
`InvalidRootFolder` in `RadarrException.ErrorCode` when recognized. Raw validation text and values
are excluded from errors. These mappings follow the pinned validation contract and fixtures.

Interactive searches query live indexers. The default resilience pipeline allows 90 seconds for the
response headers and does not retry the search. Caller deadlines, HTTP client timeouts and separate
body deadlines still apply. A GUID can carry credentials. The client omits download and magnet URLs and excludes release data
from its diagnostic events and the release record's `ToString()`.

The pinned server caches releases for 30 minutes. HTTP 404 means the cached release is unavailable.
HTTP 409 indicates an indexer fetch failure. Search again before explicitly choosing another release.
Successful grab and blocklist deletion responses acknowledge by status. A grab acknowledgment
confirms submission only. Removing a blocklist entry does not start a search or undo previous actions.
Writes and error paths were exercised with offline fixtures.

## References

### Official documentation

<!-- BEGIN GENERATED API REFERENCES -->
- [Release-pinned OpenAPI document](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/openapi.json)
<!-- END GENERATED API REFERENCES -->

### Upstream implementation

- [Release controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Indexers/ReleaseController.cs)
- [Blocklist controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Blocklist/BlocklistController.cs)
- [Add validation](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/Validation/Paths/MovieExistsValidator.cs)

- [Failure-marking controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/History/HistoryController.cs)
- [Failed-download effects](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/Download/FailedDownloadService.cs)
- [Search command](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/IndexerSearch/MoviesSearchCommand.cs)

- [Missing controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/MissingController.cs)
- [Paging mapper](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Http/PagingResource.cs)
- [Cutoff controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/CutoffController.cs)

- [Calendar controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Calendar/CalendarController.cs)

- [Queue details controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Queue/QueueDetailsController.cs)
- [History controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/History/HistoryController.cs)
- [Inclusive history selection](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/History/HistoryRepository.cs)

- [Collection controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Collections/CollectionController.cs)
- [Collection resource and mapper](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Collections/CollectionResource.cs)

- [Command controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Commands/CommandController.cs)
- [Command states](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/Messaging/Commands/CommandStatus.cs)
- [Rescan command](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/MediaFiles/Commands/RescanMovieCommand.cs)
- [Narrow movie editor](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Movies/MovieEditorController.cs)
- [Movie editor resource](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Movies/MovieEditorResource.cs)

- [Queued cancellation eligibility](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/Messaging/Commands/CommandQueueManager.cs)
- [Movie read selections](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Movies/MovieController.cs)

## Search snapshots and queue cleanup

**Source**: [queue controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Queue/QueueController.cs),
[queue details controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Queue/QueueDetailsController.cs),
[release resource](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Indexers/ReleaseResource.cs) and
[release search service](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/IndexerSearch/ReleaseSearchService.cs).

- `LastSearchTime` records an automatic, manual or interactive search that dispatched to at least one eligible indexer.
  An indexer can fail, report nothing or return rejected releases. RSS matching does not update the value. Null means
  no recorded search. A run with no eligible indexers leaves the existing value untouched.
- `GetQueueAsync` uses the server default of excluding unmatched downloads. `GetQueuePageAsync` and
  `EnumerateQueueAsync` opt in with `IncludeUnknownMovieItems`. Null omits the flag. An unmatched item has no
  movie ID. A media ID filter still excludes unmatched items.
  Unfiltered `GetQueueDetailsAsync` already includes them.
- Offered release languages are inferred, usually from the release name, and may include `Unknown` or the original
  language. They do not verify tracks. Custom formats and signed scores reflect provider decisions. Missing or null
  language and format lists are empty. Radarr may supply matching grab and failure history with either timestamp.
- Radarr derives `IsAvailable` from minimum availability, release dates and the configured delay. Embedded queue
  movies ignore the delay. A missing availability flag stays null. `ReleaseDate` may be estimated from the
  cinema date plus 90 days, or absent. [Movie availability source](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/Movies/Movie.cs)

`RemoveQueueItemAsync` explicitly sends all four query flags. `RemoveWithData` deletes the download and its data.
`ChangeCategory` asks the client to move it to the post-import category. The nullable
`DownloadClientHasPostImportCategory` reports the server's indication of support. An unsupported action can fail on
the server. `LeaveInClient` without blocklisting tells Radarr to ignore the tracked download. Blocklisting marks a
tracked download as failed and can trigger another search unless `SkipRedownload` is set. A pending release can
be dropped and blocklisted without acting on a download client.

HTTP 404 means the entry is absent. HTTP 400 can mean the selected download client is missing. Success is acknowledged
by status. The standard pipeline makes one attempt. After an uncertain outcome, read the queue before repeating the
action. The write contract is verified offline and remains unconfirmed live.
