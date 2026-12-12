# Radarr API notes

`Pons.Radarr` provides read-only access to Radarr movie libraries, file metadata and download activity.

| Item | Value |
| --- | --- |
| API | v3 |
| Documentation | OpenAPI document (`info.version: 3.0.0`) |
| Pinned release | Radarr v7.0.3.10918 |
| Last checked | 2026-12-10 |

## Scope and coverage

The client exposes GET reads for movies, catalog lookup, files, server status/health, profiles, folders, tags,
queue/history and missing/cutoff lists. Catalog lookup does not add or monitor media. See the [package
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
| Models retain selected fields, ignore unknown fields and return empty list properties for missing/null lists | Client |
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

Sampled read-only compatibility does not cover catalog lookup, every filter/sort combination, not-found
responses or deliberate failures. Successful empty results do not establish populated record shapes.

## References

### Official documentation

- [Release-pinned OpenAPI document](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/openapi.json)

### Upstream implementation

- [Missing controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/MissingController.cs)
- [Paging mapper](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Http/PagingResource.cs)
- [Cutoff controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/CutoffController.cs)
