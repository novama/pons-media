# Bazarr API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Bazarr` reads subtitle availability, missing subtitles and subtitle history for media managed by Radarr and Sonarr and can explicitly synchronize individual movies and series.

| Item | Value |
| --- | --- |
| API | Bazarr API |
| Base path | `/api` |
| Pinned release | Bazarr v1.6.2 |
| Last checked | 2026-12-24 |
| Capability groups | `status.read`, `subtitles.read`, `activity.read`, `profiles.read`, `coordination.read`, `scheduled-tasks.read`, `library.sync` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client exposes read operations for movie/series libraries, episode subtitles, wanted subtitles, history,
status, health, language profiles, jobs, provider status, history statistics, the language catalog and tag
catalogs, subtitle blacklists and nonsecret coordination/task snapshots. Subtitle searches/downloads, profile changes,
provider resets and job-management commands are outside its scope.

## Authentication

| Fact                                                                                                     | Evidence                                                                                                         |
| -------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- |
| Requests use the configured server root plus `/api`, preserving a reverse-proxy prefix                   | Source; Client                                                                                                   |
| Authentication accepts `X-API-KEY`; the client sends the key in a header rather than a query parameter   | Source: [Authentication helper](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/utils.py); Client |
| `BaseAddress` and `ApiKey` are required and validated at startup; the configured address excludes `/api` | Client                                                                                                           |

## Operations

Unlike Radarr/Sonarr, Bazarr does not use one common page shape for every resource. The following shapes come
from the release-pinned **Source**:

| Endpoint, relative to `/api`               | Response shape and use                                            |
| ------------------------------------------ | ----------------------------------------------------------------- |
| `GET /system/status`                       | `{ "data": { ... } }`: version and environment                    |
| `GET /system/health`                       | `{ "data": [ ... ] }`: health issues                              |
| `GET /system/jobs`                         | `{ "data": [ ... ] }`: background jobs and progress               |
| `GET /system/languages/profiles`           | Bare array of language profiles                                   |
| `GET /movies`, `/series`                   | `{ "data": [ ... ], "total": ... }`: library entries              |
| `GET /episodes`                            | `{ "data": [ ... ] }`: episodes selected by series or episode IDs |
| `GET /movies/wanted`, `/episodes/wanted`   | Data and total: missing subtitle work                             |
| `PATCH /movies?radarrid=…&action=sync` | Synchronize one Radarr movie |
| `PATCH /series?seriesid=…&action=sync` | Synchronize one Sonarr series and its episodes |
| `GET /movies/history`, `/episodes/history` | Data and total: subtitle history                                  |
| `GET /movies/blacklist`, `/episodes/blacklist` | Data array: blacklisted subtitle entries without a total |
| `GET /providers`                           | Data array: provider names, status and retry text                 |

Endpoint definitions are in the tagged [API
directory](#upstream-implementation), including the
[movie](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/movies.py),
[episode](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/episodes/episodes.py) and
[provider](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/providers/providers.py) resources.
Public method names and examples are in the [package README](../src/Pons.Bazarr/README.md).

### Statistics and catalog reads

| Endpoint | Client method | Response shape |
| --- | --- | --- |
| `GET /history/stats` | `GetHistoryStatisticsAsync` | Bare object with `series` and `movies` lists |
| `GET /system/languages` | `GetLanguagesAsync` | Bare language array |
| `GET /movies/tags` | `GetMovieTagsAsync` | `data` envelope containing tag objects |
| `GET /series/tags` | `GetSeriesTagsAsync` | `data` envelope containing tag objects |

`BazarrHistoryStatisticsQuery` exposes `TimeFrame` (week, month, trimester or year), `Action`, `Provider`
and `Language`. Omitted fields retain server defaults: month and All. The server's All action currently
selects its standard history actions 1, 2 and 3; an explicit action is sent unchanged. Invalid time frames
and blank supplied filters are rejected before HTTP. Counts are grouped by server-local dates, represented
as `DateOnly`; the client does not convert these dates to UTC or reschedule work.

Language `history: true` selects languages found in history rather than the configured catalog. The server
reports `enabled: false` for history-derived entries as a compatibility placeholder. `BazarrLanguage.Enabled`
is null when absent from other responses, so a missing field is not treated as a disabled language.
Tag results contain a `Tag` label suitable for the existing library tag filters.

Statistics and tag models preserve additional response fields. Missing/null statistics lists become empty;
tag reads require a non-null `data` value. All four operations are unpaginated reads and do not invoke
subtitle-provider searches, downloads, synchronization or profile/tag modifications.

### Coordination settings and scheduler tasks

`GetCoordinationSettingsAsync` reads `GET /system/settings` directly into a whitelist of nullable flags.
The endpoint returns a secret-bearing settings document, but the client retains no raw JSON or extension
data. It exposes General.UseRadarr/UseSonarr, Radarr.OnlyMonitored and Sonarr.OnlyMonitored as separate
movie/episode DownloadOnlyMonitored flags, plus the movie/series/episode SyncOnlyMonitored flags.
These source keys are snake_case; the returned public model uses descriptive property names. Omitted/null
flags or sections remain unknown, not false. Invalid JSON errors omit inner parser details for this route.

`GetScheduledTasksAsync` reads `GET /system/tasks`, not `/system/jobs`. Each task has a textual JobId,
nullable IsRunning (wire `job_running`), name, interval and server-formatted next-run descriptions.
Missing/null running values remain unknown. The method does not run, delete, cancel or change a task;
it reads the complete server list without the upstream task-ID filter's fallback behavior.

Both shapes are established by Source. Projection, validation and privacy handling are Client behavior.

## Models and pagination

### Subtitle blacklists

`GetMovieBlacklistAsync` and `GetEpisodeBlacklistAsync` accept `BazarrPageQuery` with zero-based
Start and positive Length (default 50). Each returns an array extracted from the `data` envelope;
the server supplies no total count. Results are newest first. Offset selections are not transactional
and concurrent changes can cause duplicate or missing entries.

Movie records expose RadarrId; episode records expose SonarrSeriesId and the server's formatted
EpisodeNumber, not a fabricated episode identifier. Both expose provider, subtitle ID and language.
Timestamp is relative display text; ParsedTimestamp is formatted in the server's locale without a
reliable timezone. Both remain strings. No standard rejection-reason field is supplied. AdditionalData
preserves extensions; these reads neither remove blacklist entries nor retry subtitle downloads.
These contracts come from the pinned blacklist implementations; query validation is Client behavior.


### Identifiers, filters and subtitle data

| Fact                                                                                                                                          | Evidence                                                                                                                            |
| --------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------- |
| Movie selections use repeated `radarrid[]` keys; series selections use repeated `seriesid[]`; episode selections use repeated `episodeid[]`   | Source: Movie/episode resources; [series resource](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/series/series.py) |
| Movie IDs belong to Radarr; series/episode IDs belong to Sonarr. They are not TMDB IDs                                                        | Evidence                                                                                                                            |
| Movie/series filters include monitoring, missing subtitles, language profile, audio language, tags and sorting                                | Source: [List-query helper](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/utils.py)                                |
| `profileid=none` selects entries without a language profile; it is different from omitting the filter                                         | Source: List-query helper                                                                                                           |
| Tags match any supplied label; unsupported sort keys fall back to the endpoint's default                                                      | Source: List-query helper; movie/series resources                                                                                   |
| Movie/episode records distinguish available `subtitles`, `missing_subtitles` and `audio_language`                                             | Source: Movie/episode resources                                                                                                     |
| Provider retry information is server-formatted text; the client preserves it rather than interpreting it as a timestamp or scheduling a retry | Source: Provider resource; Client                                                                                                   |

The following are **Client** decisions:

- Bulk-ID selections require at least one positive identifier; empty selections are rejected before
  sending a request. Missing IDs do not produce fabricated records.
- `BazarrLibraryQuery` maps typed filters to the movie/series endpoints. A positive `LanguageProfileId`
  cannot be combined with `WithoutLanguageProfile`.
- Models expose selected fields and preserve unknown status strings. Missing/null list properties
  become empty lists. Server-returned paths remain server-local paths.

### Presence-aware library and progress snapshots

Movie, episode and series records expose nullable MonitoredState and HasMonitoredValue. Existing
Monitored booleans remain compatibility views and read false for unknown, so they must not establish
readiness on their own. Progress jobs expose nullable ProgressState and HasProgressValue alongside
the existing IsProgress compatibility view.

Movie/episode subtitle, missing-subtitle and audio-language lists still normalize missing/null to empty,
but HasSubtitlesValue, HasMissingSubtitlesValue and HasAudioLanguageValue distinguish supplied non-null
lists (including empty lists) from unknown. Series audio-language lists have the corresponding presence
check. Presence indicators are client-derived and ignore identically named input fields. Persist unknown
state explicitly if snapshots are stored; do not treat legacy values as proof of a complete response.

Reading tasks, jobs or settings does not provide a per-file lease or a transactional exclusion of
concurrent manual/scheduled work. Applications retain readiness, path mapping and recovery policies.

### Pagination

Bazarr library, wanted and history reads use zero-based `start` and a `length` limit (**Source**). The package
requires a positive length, defaulting to 50; it does not expose the server's unbounded default through these
paging methods (**Client**).

The async iterators for movies, series, wanted movies/episodes and movie/episode history:

- Fetch lazily and advance by the number actually returned, so a shorter server page does not skip records.
- Preserve movie/series filters across pages, stop on an empty page or reported completion, and check
  cancellation between items and before the next request. Early disposal does not prefetch.
- Default to `maxPages=1000`; reaching the limit while more results remain throws `BazarrException`.
  Invalid paging metadata also throws. Offset calculations use 64-bit intermediates.
- Do not provide a transactional snapshot. Concurrent updates may cause duplicate or missing entries,
  and a later failure may occur after some items have been yielded.

These iteration rules are **Client** behavior.

## Errors and limits

All currently exposed methods treat HTTP 404 as an API error. Other HTTP failures, malformed JSON, missing
envelopes or missing required data also throw `BazarrException`. Bulk selections can return an empty
collection when nothing matches. Transport failures and cancellation retain their .NET exception types.
Provider exception messages exclude raw bodies, credentials and query values (**Client**).

The response-body deadline is separate from the factory-managed resilience pipeline. Partially read bodies are
not retried. Reading jobs/provider status does not invoke their write operations (**Client**).

The default primary handler disables redirects, and the standard resilience pipeline disables unsafe-method
retries. Reads can retry transient failures. Library sync uses PATCH and the standard pipeline makes one attempt. Replacement handlers
or pipelines must preserve the application's intended credential and replay policy.

## Compatibility and limitations

The episode blacklist read succeeded with an empty collection. The bounded movie blacklist read returned
HTTP 500, reproduced with a direct authenticated GET outside the client. The pinned movie implementation
applies `limit`/`offset` to an already executed database result rather than the query, consistent with this
failure; server logs were not inspected to confirm the exception. The client preserves the HTTP error
and does not fall back to an unbounded request. Populated blacklist entries remain contract-fixture tested.

Sampled statistics and both language-catalog modes returned populated responses. Movie and series tag reads
succeeded with empty collections; populated tag objects remain contract-fixture tested. These checks cover
the added reads rather than full API compatibility.

Targeted series/episode reads and populated episode/subtitle responses remain fixture-tested rather than
live-confirmed. Sampled compatibility does not cover every filter/sort combination or provider retry timing.

The coordination settings projection, nullable scheduler state and presence-aware snapshots are based on
release-pinned Source and offline fixtures. Live compatibility does not establish a transactional coordination
guarantee or permission to run/cancel global jobs.

Coordination-settings and scheduler-task reads succeeded against the pinned server with populated flags
and task execution state. Missing/null flags, incomplete records and privacy failures remain fixture-tested.

## Operation diagnostics

The client offers Debug completion events and optional logical-operation tracing with allowlisted fields.
Timing includes response reading and validation. These signals do not establish server-side completion
or mutation rollback. See [logging and operation tracing](observability.md) for opt-in configuration,
privacy boundaries and the default no-replay policy for unsafe HTTP methods.


The standard pipeline is enabled by default and can be skipped through the eager provider-specific
registration callback. Existing overloads retain their defaults. See [resilience registration](resilience-registration.md)
for tuning, opting out and the client/application behaviors that remain active.

## References

### Upstream implementation

<!-- BEGIN GENERATED API REFERENCES -->
- [Release-pinned API implementation](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api)
- [Authentication and query helpers](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/utils.py)
- [Movie endpoint implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/movies.py)
- [Episode endpoint implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/episodes/episodes.py)
- [Provider status implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/providers/providers.py)
- [Series endpoint implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/series/series.py)
- [History statistics implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/history/stats.py)
- [Language catalog implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/system/languages.py)
- [Movie tag implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/tags.py)
- [Series tag implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/series/tags.py)
- [Movie blacklist implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/blacklist.py)
- [Episode blacklist implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/episodes/blacklist.py)
- [Settings endpoint](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/system/settings.py)
- [Coordination configuration keys](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/app/config.py)
- [Scheduler task endpoint](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/system/tasks.py)
- [Scheduler task execution snapshots](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/app/scheduler.py)
<!-- END GENERATED API REFERENCES -->

## Single-item library synchronization

**Source**: [movie API](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/movies.py),
[series API](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/series/series.py),
[movie sync](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/radarr/sync/movies.py),
[series sync](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/sonarr/sync/series.py) and
[episode sync](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/sonarr/sync/episodes.py).

`SyncMovieAsync` and `SyncSeriesAsync` use a positive upstream ID and the fixed `sync` action. The server
performs the work before returning HTTP 204. The status confirms the request ended, including cases where Bazarr
cannot reach the upstream provider or the item is unknown. Confirm resulting state with `GetMoviesByIdsAsync`
or `GetEpisodesByIdsAsync`.

Series sync can queue subtitle downloads for new or changed episodes with missing subtitles. Movie sync defers the
subtitle search. The standard pipeline allows 90 seconds for sync response headers and makes one attempt. Other
operations keep their normal timeouts. The contracts are verified offline and remain unconfirmed live.
