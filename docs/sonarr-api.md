# Sonarr API notes

`Pons.Sonarr` provides read-only access to Sonarr series, episodes, file metadata and download activity.

| Item | Value |
| --- | --- |
| API | v3 |
| Documentation | OpenAPI document (`info.version: 3.0.0`) |
| Pinned release | Sonarr v4.0.20.3014 |
| Last checked | 2026-12-12 |

## Scope and coverage

The client exposes GET reads for series, catalog lookup, episodes and files, server status/health, profiles,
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
| `GET /wanted/missing`, `/wanted/cutoff` | Missing episodes and episodes below cutoff rules |
| `GET /queue`, `/history` | Paged downloads/imports and history |
| `GET /calendar` | Scheduled episodes with optional series, file and artwork data |
| `GET /diskspace` | Filesystem paths, labels and free/total bytes |
| `GET /customformat` | Custom-format definitions and matching specifications |
| `GET /qualitydefinition` | Quality identities, ordering and file-size limits |
| `GET /queue/status` | Queue counters and diagnostic flags |
| `GET /queue/details` | Active and pending queue entries with optional media filters |
| `GET /history/since` | Activity events at or after an explicit timestamp |

Routes and payload contracts come from **Official**. Package methods and validation are **Client** decisions;
see the [package README](../src/Pons.Sonarr/README.md).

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

## References

### Official documentation

- [Release-pinned OpenAPI document](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/openapi.json)

### Upstream implementation

- [Cutoff controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/CutoffController.cs)
- [Missing controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/MissingController.cs)
- [Paging mapper](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Http/PagingResource.cs)

- [Calendar controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Calendar/CalendarController.cs)

- [Queue details controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Queue/QueueDetailsController.cs)
- [History controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/History/HistoryController.cs)
- [Inclusive history selection](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/NzbDrone.Core/History/HistoryRepository.cs)

- [Episode selection controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Episodes/EpisodeController.cs)
- [Episode response resource](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Episodes/EpisodeResource.cs)
