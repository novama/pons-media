# Radarr API v3 notes

> [!NOTE]
> **Official reference baseline:** API **v3**, OpenAPI **`info.version: 3.0.0`**, from
> [Radarr **v7.0.3.10918**](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/openapi.json).
> The application release tag pins the contract; it is separate from the API version.
> Reference reviewed on **2026-12-10**. A read-only subset was also checked against **Radarr 7.0.3.10918**
> on that date; see the live observations and limits below.

What `Pons.Radarr` relies on, including the read-only extensions. Sources are distinguished as follows:

- **Spec**: the official OpenAPI document pinned above.
- **Source**: controller behavior from the same Radarr release; links appear beside the relevant facts.
- **Client**: behavior implemented by `Pons.Radarr`, rather than an upstream guarantee.
- **Fixtures**: representative offline responses in `tests/Pons.Radarr.Tests/Responses`, with route,
  query, JSON and pagination assertions in `ReadOnlyExtensionTests`. These are not live-server recordings.

- **Live**: authenticated read-only observations from **2026-12-10**, limited to the cases recorded below.

## Access and scope

| Fact | Source |
| --- | --- |
| Calls use the configured server root plus `/api/v3`; a reverse-proxy path remains part of that root | Spec; client |
| Authentication uses the `X-Api-Key` header | Spec; client |
| This client exposes GET reads only; catalog lookup does not add a movie or start a download | Client |
| Required `BaseAddress` and `ApiKey` options are validated at startup; the supplied address excludes `/api/v3` | Client |

## Supported reads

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

The endpoint contracts come from **Spec**. Which operations are exposed, their method names and
argument validation are **Client** decisions; see the [package README](../src/Pons.Radarr/README.md).

## Files and response shapes

| Fact | Source |
| --- | --- |
| File records carry byte size, paths, quality/revision, languages, custom-format scores and audio/video metadata | Spec |
| Paths describe files on the Radarr server; reading a file record does not download its contents | Spec; client |
| Queue records can contain `statusMessages` describing download/import problems | Spec |
| Related movie data is read when supplied through `includeMovie` | Spec; client |
| Models retain selected fields, ignore unknown fields and return empty list properties for missing/null lists | Client; fixtures |
| Server-defined status strings are preserved rather than restricted to a closed enum | Client; fixtures |

## Paging, filters and server defaults

| Fact | Source |
| --- | --- |
| Queue, history and wanted lists use `page`, `pageSize`, `sortKey`, `sortDirection`, `totalRecords` and `records` | Spec |
| Wanted-list sorting uses qualified fields such as `movieMetadata.sortTitle`; an unsupported sort key falls back to the controller default | [Missing controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/MissingController.cs); [paging mapper](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Http/PagingResource.cs) |
| Omitting wanted-list `monitored` means monitored movies only; `false` selects unmonitored movies | [Missing controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/MissingController.cs); [cutoff controller](https://github.com/Radarr/Radarr/blob/v7.0.3.10918/src/Radarr.Api.V3/Wanted/CutoffController.cs) |
| New query methods default to page 1, size 50: queue sorts by `timeleft` ascending, history by `date` descending, wanted lists by `movieMetadata.sortTitle` ascending | Client, aligned with controller defaults |
| Typed queue filters expose movie IDs, statuses, protocol and related-movie inclusion; history filters expose movie IDs, event codes, download ID and related-movie inclusion | Spec; client |
| Array filters use repeated query keys; resource IDs must be positive, but history event code zero is accepted | Client; fixtures |

`GetQueueAsync` and `GetHistoryAsync` retain their existing signatures and server-default sorting.
The new `GetQueuePageAsync` and `GetHistoryPageAsync` methods accept typed query records.
Cutoff-unmet lists follow Radarr's rules; the client does not calculate upgrade eligibility itself.

## Iteration, cancellation and failures

These are **Client** behaviors, covered by offline tests:

- `EnumerateQueueAsync`, `EnumerateHistoryAsync`, `EnumerateMissingMoviesAsync` and
  `EnumerateUpgradeNeededMoviesAsync` fetch lazily. Early disposal does not prefetch another page.
- Iterators adopt a server-reported page size, check page progression, and stop on empty pages or
  reported completion. Invalid paging metadata throws `RadarrException`.
- `maxPages` defaults to 1000. If more results remain at the limit, iteration throws rather than
  silently truncating. Paging arithmetic uses 64-bit intermediates.
- Cancellation works through the method token or `WithCancellation`, including between yielded items.
  Results are not a transactional snapshot; concurrent changes can cause omissions or duplicates.
- Only single-resource methods translate HTTP 404 into null. Other HTTP errors, malformed JSON and
  missing response values throw `RadarrException`. Network and cancellation exceptions retain their .NET types.
- Response bodies have a separate configurable deadline. Partial body reads are not retried.
  Raw provider bodies, credentials and query values are excluded from provider exception messages.

## Live observations: 2026-12-10

The real Pons.Radarr client was checked against an authenticated server reporting **7.0.3.10918**,
matching the pinned reference release. **22 planned checks passed**: **24 GET requests**, all
returning **HTTP 200**, with no failures or skipped planned groups.

| Observed behavior | Scope |
| --- | --- |
| Header authentication and JSON decoding worked | Status, health, quality profiles, root folders and tags |
| Available movie/file records decoded successfully | Inventory, one movie, its file list, one file and a batch of available file IDs |
| Identifier filters and related-resource options were accepted | Queue/history pages with a sampled movie ID and includeMovie |
| Both monitoring selections were accepted | Missing/cutoff reads with monitored true and false |
| Bounded iterators completed without client errors | Queue, history, missing and cutoff iterators; at most two items consumed from each |

**Limits:** this was a read-only sample, not an exhaustive endpoint/field audit. Catalog lookup,
not-found responses, every filter/sort combination, deliberate failures and mutations were not exercised.
Successful empty results confirm request/envelope handling, not populated record shapes. The offline suite
separately covers cancellation, malformed payloads and paging edge cases. No full-library traversal or
transactional consistency guarantee is claimed. No response bodies or private library records were saved.
