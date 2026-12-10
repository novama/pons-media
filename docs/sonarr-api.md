# Sonarr API v3 notes

> [!NOTE]
> **Official reference baseline:** API **v3**, OpenAPI **`info.version: 3.0.0`**, from
> [Sonarr **v4.0.20.3014**](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/openapi.json).
> Sonarr application version 4 uses API v3; these are different version identifiers.
> Reference reviewed on **2026-12-10**. Available read-only cases were checked against **Sonarr 4.0.20.3014**
> on that date; series-dependent live coverage remains incomplete (see below).

What `Pons.Sonarr` relies on, including the read-only extensions:

- **Spec**: the official OpenAPI document pinned above.
- **Source**: controller behavior from the same Sonarr release, linked beside the relevant facts.
- **Client**: package behavior, rather than an upstream guarantee.
- **Fixtures**: representative offline responses in `tests/Pons.Sonarr.Tests/Responses`, exercised by
  the contract, model and pagination tests. They are not live-server recordings.

- **Live**: authenticated read-only observations from **2026-12-10**, limited to the cases recorded below.

## Access and scope

| Fact | Source |
| --- | --- |
| Calls use the configured server root plus `/api/v3`, preserving an optional reverse-proxy prefix | Spec; client |
| Authentication uses `X-Api-Key` | Spec; client |
| Only GET reads are exposed; catalog lookup does not add or monitor a series | Client |
| `BaseAddress` and `ApiKey` are required and validated at startup; the address excludes `/api/v3` | Client |

## Supported reads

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

Routes and payload contracts come from **Spec**. Package methods and validation are **Client** decisions;
see the [package README](../src/Pons.Sonarr/README.md).

## Episode files and related resources

| Fact | Source |
| --- | --- |
| File records include series/season identifiers, paths, byte sizes, quality/revision, languages, custom-format scores and media information | Spec |
| Audio/video information includes codecs, channels, resolution, dynamic range and server-formatted runtime | Spec |
| Queue/history can include related series and episode resources; queue diagnostics are in `statusMessages` | Spec |
| The client requests `includeEpisodeFile=true` for cutoff-unmet results so embedded file details can be read | [Cutoff controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/CutoffController.cs); client |
| Server-local file paths are metadata; these methods do not fetch media contents | Client |
| Unknown response properties are ignored; missing/null list properties are empty, and status strings retain unknown server values | Client; fixtures |

## Paging, filters and monitoring

| Fact | Source |
| --- | --- |
| Page responses contain `page`, `pageSize`, `sortKey`, `sortDirection`, `totalRecords` and `records` | Spec |
| Wanted-list sort fields include `episodes.airDateUtc`, `episodes.lastSearchTime` and `series.sortTitle`; unsupported keys fall back to the default | [Missing controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/MissingController.cs); [paging mapper](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Http/PagingResource.cs) |
| Wanted-list monitoring defaults to true. Monitored results require both the episode and its series to be monitored; false also includes episodes whose series is unmonitored | [Missing controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/MissingController.cs); [cutoff controller](https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/Wanted/CutoffController.cs) |
| New query methods default to page 1 and size 50; queue sorting is `timeleft` ascending, history is `date` descending, wanted lists are `episodes.airDateUtc` ascending | Client, aligned with controller defaults |
| Typed queue queries expose series IDs, statuses, protocol and related-resource includes; history queries add event codes, episode ID and download ID | Spec; client |
| Array values use repeated keys. Resource identifiers are positive; history event code zero is allowed | Client; fixtures |

The existing `GetQueueAsync` and `GetHistoryAsync` signatures keep their defaults.
Query-based methods have distinct names. Upgrade eligibility remains the server's decision.

## Iteration, cancellation and failures

The following are **Client** behaviors verified with offline fixtures:

- Queue, history, missing and upgrade-needed async iterators fetch on demand and do not prefetch after
  early disposal. They adopt the returned page size and check page progression.
- Empty pages stop iteration. Inconsistent paging metadata and page-limit exhaustion throw
  `SonarrException`; `maxPages` defaults to 1000 and must be positive.
- Cancellation can come from the method or `WithCancellation`, including between yielded items.
  Arithmetic uses 64-bit intermediates. Enumeration is not a transactional snapshot and may have
  yielded items before a later failure.
- HTTP 404 becomes null only for single-resource reads. Other HTTP failures, invalid JSON or missing
  response values throw `SonarrException`. Transport and cancellation exceptions retain their .NET types.
- Response bodies have a configurable deadline independent of the HTTP pipeline. Partial body reads
  are not retried. Provider exception messages exclude raw response bodies, credentials and query values.

## Live observations: 2026-12-10

The authenticated server reported **4.0.20.3014**, matching the reference release.
The real Pons.Sonarr client completed **16 planned checks**: **16 GET requests**, all returning
**HTTP 200**. One data-dependent check group was skipped because no suitable series sample was available.

| Observed behavior | Scope |
| --- | --- |
| Header authentication and JSON decoding worked | Status, health, quality profiles, root folders, tags and series inventory |
| Bounded pages decoded | Existing queue/history reads and missing/cutoff lists |
| Monitoring selections and default query settings were accepted | Missing/cutoff requests with both monitoring values |
| Bounded iterators completed without client errors | Queue, history, missing and cutoff iterators; at most two items consumed |

**Not live-verified:** single-series/episode reads, series episode lists, file lists, single/batch
episode files, and series-filtered queue/history reads with related-resource includes. These required
a suitable series sample. Populated series/episode/file payloads remain fixture-tested rather than
live-confirmed by this run. Successful empty pages do not establish their record shapes.

Catalog lookup, deliberate failures/timeouts and mutations were not exercised. Offline tests remain the
evidence for error, cancellation and malformed-data handling. No private library records or response bodies
were saved. This run does not establish compatibility with every server configuration or query combination.
