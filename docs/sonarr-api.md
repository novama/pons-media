# Sonarr API notes

`Pons.Sonarr` provides read-only access to Sonarr series, episodes, file metadata and download activity.

| Item | Value |
| --- | --- |
| API | v3 |
| Documentation | OpenAPI document (`info.version: 3.0.0`) |
| Pinned release | Sonarr v4.0.20.3014 |
| Last checked | 2026-12-10 |

## Scope and coverage

The client exposes GET reads for series, catalog lookup, episodes and files, server status/health, profiles,
folders, tags, queue/history and missing/cutoff lists. Catalog lookup does not add or monitor media. See the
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
| `GET /episode?seriesId=...`, `/episode/{id}` | Episodes in a series and one episode |
| `GET /episodefile?seriesId=...`, `/episodefile/{id}` | File details by series or file identifier |
| `GET /episodefile?episodeFileIds=...` | Batch selection with repeated file-ID keys |
| `GET /wanted/missing`, `/wanted/cutoff` | Missing episodes and episodes below cutoff rules |
| `GET /queue`, `/history` | Paged downloads/imports and history |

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
