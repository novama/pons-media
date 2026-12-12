# Radarr API notes

`Pons.Radarr` provides read-only access to Radarr movie libraries, file metadata and download activity.

| Item | Value |
| --- | --- |
| API | v3 |
| Documentation | OpenAPI document (`info.version: 3.0.0`) |
| Pinned release | Radarr v7.0.3.10918 |
| Last checked | 2026-12-12 |

## Scope and coverage

The client exposes GET reads for movies, catalog lookup, files, server status/health, profiles, folders, tags,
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
| `GET /queue/details` | Active and pending queue entries with optional media filters |
| `GET /history/since` | Activity events at or after an explicit timestamp |

The endpoint contracts come from **Official**. Which operations are exposed, their method names and argument
validation are **Client** decisions; see the [package README](../src/Pons.Radarr/README.md).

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

## References

### Official documentation

- [Release-pinned OpenAPI document](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/openapi.json)

### Upstream implementation

- [Missing controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/MissingController.cs)
- [Paging mapper](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Http/PagingResource.cs)
- [Cutoff controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/CutoffController.cs)

- [Calendar controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Calendar/CalendarController.cs)

- [Queue details controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Queue/QueueDetailsController.cs)
- [History controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/History/HistoryController.cs)
- [Inclusive history selection](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/NzbDrone.Core/History/HistoryRepository.cs)

- [Collection controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Collections/CollectionController.cs)
- [Collection resource and mapper](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Collections/CollectionResource.cs)
