# Bazarr API notes

> [!NOTE]
> **Official reference baseline:** the API implementation and endpoint models shipped with
> [Bazarr **v1.6.2**](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api).
> No separate immutable documentation version is recorded here; the application release tag pins the contract.
> Reference reviewed on **2026-12-10**. A read-only subset was checked against **Bazarr 1.6.2** on that date;
> targeted series/episode coverage remains incomplete (see below).

What `Pons.Bazarr` relies on:

- **Source**: the official, release-pinned API implementation and its endpoint models, linked below.
- **Client**: behavior implemented by the package, rather than an upstream guarantee.
- **Fixtures**: representative offline responses in `tests/Pons.Bazarr.Tests/Responses` and inline
  fixtures in `ReadOnlyExtensionTests`. These are not authenticated live-server recordings.

- **Live**: authenticated read-only observations from **2026-12-10**, limited to the cases recorded below.

## Access and scope

| Fact | Source |
| --- | --- |
| Requests use the configured server root plus `/api`, preserving a reverse-proxy prefix | Source; client |
| Authentication accepts `X-API-KEY`; the client sends the key in a header rather than a query parameter | [Authentication helper](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/utils.py); client |
| `BaseAddress` and `ApiKey` are required and validated at startup; the configured address excludes `/api` | Client |
| Only read operations are exposed; there are no subtitle searches/downloads, profile updates, provider resets or job-management commands | Client |

## Response shapes and supported reads

Unlike Radarr/Sonarr, Bazarr does not use one common page shape for every resource.
The following shapes come from the release-pinned **Source**:

| Endpoint, relative to `/api` | Response shape and use |
| --- | --- |
| `GET /system/status` | `{ "data": { ... } }`: version and environment |
| `GET /system/health` | `{ "data": [ ... ] }`: health issues |
| `GET /system/jobs` | `{ "data": [ ... ] }`: background jobs and progress |
| `GET /system/languages/profiles` | Bare array of language profiles |
| `GET /movies`, `/series` | `{ "data": [ ... ], "total": ... }`: library entries |
| `GET /episodes` | `{ "data": [ ... ] }`: episodes selected by series or episode IDs |
| `GET /movies/wanted`, `/episodes/wanted` | Data and total: missing subtitle work |
| `GET /movies/history`, `/episodes/history` | Data and total: subtitle history |
| `GET /providers` | Data array: provider names, status and retry text |

Endpoint definitions are in the tagged [API directory](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api),
including the [movie](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/movies/movies.py),
[episode](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/episodes/episodes.py) and
[provider](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/providers/providers.py) resources.
Public method names and examples are in the [package README](../src/Pons.Bazarr/README.md).

## Identifiers, filters and subtitle data

| Fact | Source |
| --- | --- |
| Movie selections use repeated `radarrid[]` keys; series selections use repeated `seriesid[]`; episode selections use repeated `episodeid[]` | Movie/episode resources; [series resource](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/series/series.py) |
| Movie IDs belong to Radarr; series/episode IDs belong to Sonarr. They are not TMDB IDs | Source |
| Movie/series filters include monitoring, missing subtitles, language profile, audio language, tags and sorting | [List-query helper](https://github.com/morpheus65535/bazarr/blob/v1.6.2/bazarr/api/utils.py) |
| `profileid=none` selects entries without a language profile; it is different from omitting the filter | List-query helper |
| Tags match any supplied label; unsupported sort keys fall back to the endpoint's default | List-query helper; movie/series resources |
| Movie/episode records distinguish available `subtitles`, `missing_subtitles` and `audio_language` | Movie/episode resources |
| Provider retry information is server-formatted text; the client preserves it rather than interpreting it as a timestamp or scheduling a retry | Provider resource; client |

These are **Client** decisions covered by fixtures:

- Bulk-ID selections require at least one positive identifier; empty selections are rejected before
  sending a request. Missing IDs do not produce fabricated records.
- `BazarrLibraryQuery` maps typed filters to the movie/series endpoints. A positive `LanguageProfileId`
  cannot be combined with `WithoutLanguageProfile`.
- Models expose selected fields and preserve unknown status strings. Missing/null list properties
  become empty lists. Server-returned paths remain server-local paths.

## Pagination

Bazarr library, wanted and history reads use zero-based `start` and a `length` limit (**Source**).
The package requires a positive length, defaulting to 50; it does not expose the server's unbounded
default through these paging methods (**Client**).

The async iterators for movies, series, wanted movies/episodes and movie/episode history:

- Fetch lazily and advance by the number actually returned, so a shorter server page does not skip records.
- Preserve movie/series filters across pages, stop on an empty page or reported completion, and check
  cancellation between items and before the next request. Early disposal does not prefetch.
- Default to `maxPages=1000`; reaching the limit while more results remain throws `BazarrException`.
  Invalid paging metadata also throws. Offset calculations use 64-bit intermediates.
- Do not provide a transactional snapshot. Concurrent updates may cause duplicate or missing entries,
  and a later failure may occur after some items have been yielded.

These iteration rules are **Client** behavior; `ReadOnlyExtensionTests` verifies them without network calls.

## Errors and deadlines

All currently exposed methods treat HTTP 404 as an API error. Other HTTP failures, malformed JSON,
missing envelopes or missing required data also throw `BazarrException`. Bulk selections can return
an empty collection when nothing matches. Transport failures and cancellation retain their .NET exception
types. Provider exception messages exclude raw bodies, credentials and query values (**Client**).

The response-body deadline is separate from the factory-managed resilience pipeline. Partially read
bodies are not retried. Reading jobs/provider status does not invoke their write operations (**Client**).

## Live observations: 2026-12-10

The authenticated server reported **1.6.2**, matching the pinned source release.
The real Pons.Bazarr client completed **21 planned checks**: **24 GET requests**, all returning
**HTTP 200**. One series-dependent group was skipped; no response bodies or private library records were saved.

| Observed behavior | Scope |
| --- | --- |
| Different envelopes decoded successfully | Status, health, jobs, language profiles and provider status |
| Bounded page requests completed | Movie/series libraries, wanted movies/episodes and both history endpoints |
| Selected library filters were accepted | Monitoring/missing-subtitle filters and the no-language-profile movie filter |
| Repeated movie identifier keys worked with available data | Targeted movie-ID selection |
| Offset iterators completed without client errors | All six iterators; at most two items consumed from each |

**Not live-verified:** targeted series IDs, series episode/subtitle reads and targeted episode IDs,
because a suitable series sample was unavailable. Populated episode/subtitle response shapes remain
fixture-tested rather than established by this run. Other successful requests may return empty lists;
success alone does not prove every optional field.

The run did not cover every language/profile/tag/sort combination, provider retry timing, deliberate
failures or mutations. Provider status was read only: no reset, search, download or job-management
operation was issued. Pagination was sampled, not run through the entire library.
