# Bazarr API notes

`Pons.Bazarr` reads subtitle availability, missing subtitles and subtitle history for media managed by
Radarr and Sonarr.

| Item | Value |
| --- | --- |
| API | Bazarr API (`/api`) |
| Pinned release | Bazarr v1.6.2 |
| Last checked | 2026-12-10 |

## Scope and coverage

The client exposes read operations for movie/series libraries, episode subtitles, wanted subtitles, history,
status, health, language profiles, jobs and provider status. Subtitle searches/downloads, profile changes,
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
| `GET /movies/history`, `/episodes/history` | Data and total: subtitle history                                  |
| `GET /providers`                           | Data array: provider names, status and retry text                 |

Endpoint definitions are in the tagged [API
directory](#upstream-implementation), including the
[movie](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/movies.py),
[episode](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/episodes/episodes.py) and
[provider](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/providers/providers.py) resources.
Public method names and examples are in the [package README](../src/Pons.Bazarr/README.md).

## Models and pagination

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

## Compatibility and limitations

Targeted series/episode reads and populated episode/subtitle responses remain fixture-tested rather than
live-confirmed. Sampled compatibility does not cover every filter/sort combination or provider retry timing.

## References

### Upstream implementation

- [Release-pinned API implementation](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api)
- [Authentication and query helpers](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/utils.py)
- [Movie endpoint implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/movies.py)
- [Episode endpoint implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/episodes/episodes.py)
- [Provider status implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/providers/providers.py)
- [Series endpoint implementation](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/series/series.py)
