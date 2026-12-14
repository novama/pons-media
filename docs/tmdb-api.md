# TMDB API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Tmdb` retrieves TMDB v3 catalog metadata, artwork, people, recommendations and regional watch availability. Read-only change feeds support refreshing cached metadata.

| Item | Value |
| --- | --- |
| API | REST v3 |
| Base path | `/3` |
| Documentation | OpenAPI info.version: 3 and rolling developer reference |
| Last checked | 2026-12-12 |
| Capability groups | `catalog.read`, `change-feeds.read` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client covers **116 read-only catalog operations** from the reviewed v3 reference. These include movie,
TV, season, episode and person data; search, discovery and trending; recommendations and reviews;
collections, companies, networks and keywords; watch providers, configuration, certifications and genres;
public list reads; and change feeds with individual item histories. Every supported request uses GET.

The complete reference contains 152 operations. The remaining 36 are outside this client's current scope:
authentication-management endpoints, user/guest sessions, account data and account states, personal ratings,
favorites, watchlists, and list creation/editing/deletion. The client still requires the application's API
Read Access Token to read catalog data. API v4 and the separate daily export download service are also
outside scope.

The mapping below identifies each supported route and method. Existing convenience methods remain
available; `WithOptionsAsync` variants expose complete catalog query options without changing those
signatures. See the [package README](../src/Pons.Tmdb/README.md) for configuration and usage examples.

## Authentication

The client sends `TmdbOptions.AccessToken`, the application's API Read Access Token, in the
`Authorization: Bearer` header. TMDB also supports `api_key` in the query, but this client uses header
authentication. Keep the token in user secrets, an environment variable or a secret store.

Authentication support is limited to sending the configured application token. The client does not create,
validate or delete user/guest sessions, accept account passwords, or expose session identifiers in queries.
Reading catalog data does not change a user's TMDB account.

## Operations

All paths below are relative to `https://api.themoviedb.org`. Every operation accepts a cancellation token
and sends a GET without a request body. Reading an existing public list or checking its movie membership is
catalog access; no list-management methods are exposed.

### Catalog and configuration

| HTTP | Route | Client method |
| --- | --- | --- |
| GET | `/3/certification/movie/list` | `GetMovieCertificationsAsync` |
| GET | `/3/certification/tv/list` | `GetTvCertificationsAsync` |
| GET | `/3/collection/{collection_id}` | `GetCollectionAsync` |
| GET | `/3/collection/{collection_id}/images` | `GetCollectionImagesAsync` |
| GET | `/3/collection/{collection_id}/translations` | `GetCollectionTranslationsAsync` |
| GET | `/3/company/{company_id}` | `GetCompanyAsync` |
| GET | `/3/company/{company_id}/alternative_names` | `GetCompanyAlternativeNamesAsync` |
| GET | `/3/company/{company_id}/images` | `GetCompanyImagesAsync` |
| GET | `/3/configuration` | `GetConfigurationAsync` |
| GET | `/3/configuration/countries` | `GetCountriesAsync` |
| GET | `/3/configuration/jobs` | `GetJobsAsync` |
| GET | `/3/configuration/languages` | `GetLanguagesAsync` |
| GET | `/3/configuration/primary_translations` | `GetPrimaryTranslationsAsync` |
| GET | `/3/configuration/timezones` | `GetTimezonesAsync` |
| GET | `/3/credit/{credit_id}` | `GetCreditAsync` |
| GET | `/3/genre/movie/list` | `GetMovieGenresWithOptionsAsync` |
| GET | `/3/genre/tv/list` | `GetTvGenresWithOptionsAsync` |
| GET | `/3/keyword/{keyword_id}` | `GetKeywordAsync` |
| GET | `/3/keyword/{keyword_id}/movies` | `GetKeywordMoviesAsync` |
| GET | `/3/network/{network_id}` | `GetNetworkAsync` |
| GET | `/3/network/{network_id}/alternative_names` | `GetNetworkAlternativeNamesAsync` |
| GET | `/3/network/{network_id}/images` | `GetNetworkImagesAsync` |
| GET | `/3/review/{review_id}` | `GetReviewAsync` |
| GET | `/3/watch/providers/regions` | `GetWatchRegionsAsync` |
| GET | `/3/watch/providers/movie` | `GetMovieWatchProviderListAsync` |
| GET | `/3/watch/providers/tv` | `GetTvWatchProviderListAsync` |

### Change feeds and item histories

| HTTP | Route | Client method |
| --- | --- | --- |
| GET | `/3/movie/changes` | `GetMovieChangeListAsync` |
| GET | `/3/person/changes` | `GetPersonChangeListAsync` |
| GET | `/3/tv/changes` | `GetTvChangeListAsync` |
| GET | `/3/movie/{movie_id}/changes` | `GetMovieChangesAsync` |
| GET | `/3/person/{person_id}/changes` | `GetPersonChangesAsync` |
| GET | `/3/tv/{series_id}/changes` | `GetTvChangesAsync` |
| GET | `/3/tv/season/{season_id}/changes` | `GetSeasonChangesAsync` |
| GET | `/3/tv/episode/{episode_id}/changes` | `GetEpisodeChangesAsync` |

### Search, discovery and trending

| HTTP | Route | Client method |
| --- | --- | --- |
| GET | `/3/discover/movie` | `DiscoverMoviesAsync` |
| GET | `/3/discover/tv` | `DiscoverTvAsync` |
| GET | `/3/find/{external_id}` | `FindWithOptionsAsync` |
| GET | `/3/search/collection` | `SearchCollectionsAsync` |
| GET | `/3/search/company` | `SearchCompaniesAsync` |
| GET | `/3/search/keyword` | `SearchKeywordsAsync` |
| GET | `/3/search/movie` | `SearchMoviesWithOptionsAsync` |
| GET | `/3/search/multi` | `SearchMultiAsync` |
| GET | `/3/search/person` | `SearchPeopleAsync` |
| GET | `/3/search/tv` | `SearchTvWithOptionsAsync` |
| GET | `/3/trending/all/{time_window}` | `GetTrendingAllAsync` |
| GET | `/3/trending/movie/{time_window}` | `GetTrendingMoviesAsync` |
| GET | `/3/trending/person/{time_window}` | `GetTrendingPeopleAsync` |
| GET | `/3/trending/tv/{time_window}` | `GetTrendingTvAsync` |

### Public lists

| HTTP | Route | Client method |
| --- | --- | --- |
| GET | `/3/list/{list_id}/item_status` | `GetListItemStatusAsync` |
| GET | `/3/list/{list_id}` | `GetListAsync` |

### Movies

| HTTP | Route | Client method |
| --- | --- | --- |
| GET | `/3/movie/now_playing` | `GetNowPlayingMoviesAsync` |
| GET | `/3/movie/popular` | `GetPopularMoviesAsync` |
| GET | `/3/movie/top_rated` | `GetTopRatedMoviesAsync` |
| GET | `/3/movie/upcoming` | `GetUpcomingMoviesAsync` |
| GET | `/3/movie/{movie_id}` | `GetMovieWithOptionsAsync` |
| GET | `/3/movie/{movie_id}/alternative_titles` | `GetMovieAlternativeTitlesWithOptionsAsync` |
| GET | `/3/movie/{movie_id}/credits` | `GetMovieCreditsWithOptionsAsync` |
| GET | `/3/movie/{movie_id}/external_ids` | `GetMovieExternalIdsAsync` |
| GET | `/3/movie/{movie_id}/images` | `GetMovieImagesWithOptionsAsync` |
| GET | `/3/movie/{movie_id}/keywords` | `GetMovieKeywordsAsync` |
| GET | `/3/movie/latest` | `GetLatestMovieAsync` |
| GET | `/3/movie/{movie_id}/lists` | `GetMovieListsAsync` |
| GET | `/3/movie/{movie_id}/recommendations` | `GetMovieRecommendationsAsync` |
| GET | `/3/movie/{movie_id}/release_dates` | `GetMovieReleaseDatesAsync` |
| GET | `/3/movie/{movie_id}/reviews` | `GetMovieReviewsAsync` |
| GET | `/3/movie/{movie_id}/similar` | `GetSimilarMoviesAsync` |
| GET | `/3/movie/{movie_id}/translations` | `GetMovieTranslationsAsync` |
| GET | `/3/movie/{movie_id}/videos` | `GetMovieVideosAsync` |
| GET | `/3/movie/{movie_id}/watch/providers` | `GetMovieWatchProvidersAsync` |

### People

| HTTP | Route | Client method |
| --- | --- | --- |
| GET | `/3/person/popular` | `GetPopularPeopleAsync` |
| GET | `/3/person/{person_id}` | `GetPersonAsync` |
| GET | `/3/person/{person_id}/combined_credits` | `GetPersonCombinedCreditsAsync` |
| GET | `/3/person/{person_id}/external_ids` | `GetPersonExternalIdsAsync` |
| GET | `/3/person/{person_id}/images` | `GetPersonImagesAsync` |
| GET | `/3/person/latest` | `GetLatestPersonAsync` |
| GET | `/3/person/{person_id}/movie_credits` | `GetPersonMovieCreditsAsync` |
| GET | `/3/person/{person_id}/tv_credits` | `GetPersonTvCreditsAsync` |
| GET | `/3/person/{person_id}/tagged_images` | `GetPersonTaggedImagesAsync` |
| GET | `/3/person/{person_id}/translations` | `GetPersonTranslationsAsync` |

### TV, seasons, episodes and episode groups

| HTTP | Route | Client method |
| --- | --- | --- |
| GET | `/3/tv/airing_today` | `GetAiringTodayTvAsync` |
| GET | `/3/tv/on_the_air` | `GetOnTheAirTvAsync` |
| GET | `/3/tv/popular` | `GetPopularTvAsync` |
| GET | `/3/tv/top_rated` | `GetTopRatedTvAsync` |
| GET | `/3/tv/{series_id}` | `GetTvWithOptionsAsync` |
| GET | `/3/tv/{series_id}/aggregate_credits` | `GetTvAggregateCreditsAsync` |
| GET | `/3/tv/{series_id}/alternative_titles` | `GetTvAlternativeTitlesAsync` |
| GET | `/3/tv/{series_id}/content_ratings` | `GetTvContentRatingsAsync` |
| GET | `/3/tv/{series_id}/credits` | `GetTvCreditsWithOptionsAsync` |
| GET | `/3/tv/{series_id}/episode_groups` | `GetTvEpisodeGroupsAsync` |
| GET | `/3/tv/{series_id}/external_ids` | `GetTvExternalIdsAsync` |
| GET | `/3/tv/{series_id}/images` | `GetTvImagesWithOptionsAsync` |
| GET | `/3/tv/{series_id}/keywords` | `GetTvKeywordsAsync` |
| GET | `/3/tv/latest` | `GetLatestTvAsync` |
| GET | `/3/tv/{series_id}/lists` | `GetTvListsAsync` |
| GET | `/3/tv/{series_id}/recommendations` | `GetTvRecommendationsAsync` |
| GET | `/3/tv/{series_id}/reviews` | `GetTvReviewsAsync` |
| GET | `/3/tv/{series_id}/screened_theatrically` | `GetTvTheatricalScreeningsAsync` |
| GET | `/3/tv/{series_id}/similar` | `GetSimilarTvAsync` |
| GET | `/3/tv/{series_id}/translations` | `GetTvTranslationsAsync` |
| GET | `/3/tv/{series_id}/videos` | `GetTvVideosAsync` |
| GET | `/3/tv/{series_id}/watch/providers` | `GetTvWatchProvidersAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}` | `GetSeasonWithOptionsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/aggregate_credits` | `GetSeasonAggregateCreditsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/credits` | `GetSeasonCreditsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/external_ids` | `GetSeasonExternalIdsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/images` | `GetSeasonImagesAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/translations` | `GetSeasonTranslationsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/videos` | `GetSeasonVideosAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/watch/providers` | `GetSeasonWatchProvidersAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/episode/{episode_number}` | `GetEpisodeWithOptionsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/episode/{episode_number}/credits` | `GetEpisodeCreditsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/episode/{episode_number}/external_ids` | `GetEpisodeExternalIdsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/episode/{episode_number}/images` | `GetEpisodeImagesAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/episode/{episode_number}/translations` | `GetEpisodeTranslationsAsync` |
| GET | `/3/tv/{series_id}/season/{season_number}/episode/{episode_number}/videos` | `GetEpisodeVideosAsync` |
| GET | `/3/tv/episode_group/{tv_episode_group_id}` | `GetEpisodeGroupAsync` |

### Query behavior

- Typed queries expose language, region, date, sorting, discovery and pagination filters as applicable.
  Comma/pipe expressions preserve their meaning and are escaped in the URI.
- `Language` overrides `TmdbOptions.Language`. `UseDefaultLanguage = false` suppresses the configured
  language for that request. TMDB chooses its own default when language is omitted.
- `TmdbDetailsQuery.AppendToResponse` accepts up to 20 comma-separated subresources.
  `IncludeImageLanguage` selects languages for appended images; `null` in that value means artwork without
  text. The older movie/TV extras helpers retain their existing image-language fallback behavior.
- `GetKeywordMoviesAsync` remains available for compatibility with the reference, but is deprecated
  upstream. Prefer `DiscoverMoviesAsync` with `WithKeywords`.
- Watch-provider data is supplied through TMDB's JustWatch partnership. Follow the attribution requirements
  and link users to the returned TMDB watch page; availability metadata is not a streaming URL.

### Change tracking

Movie, TV and person change lists identify catalog ids whose data changed. Movie, TV, person, season and
episode histories describe individual changes. These calls read TMDB metadata changes; they do not request
changes to that metadata. Season and episode histories take the item's own id, whereas ordinary details
use the series id plus season/episode numbers.

Use `TmdbChangesQuery` or the endpoint's date query to select a range. When both dates are supplied, the
client requires an ordered interval spanning at most 14 days. Change lists are paginated. Callers own
refresh scheduling and cache updates; the client does not poll or maintain a synchronization cursor.

## Models and pagination

Responses use source-generated `System.Text.Json` metadata. Named properties represent documented catalog
data; `AdditionalData` preserves fields the provider adds. Country-indexed certifications, availability and
display priorities use dictionaries. Missing or null lists normalize to empty lists. Response dates that can
be empty remain nullable strings; query dates use `DateOnly`.

`TmdbPage<T>` exposes `Page`, `TotalPages`, `TotalResults` and `Results`. Fetch subsequent pages explicitly
and stop at the reported end or an empty result. TMDB restricts requested page numbers to 1–500 even when
it reports more pages; typed queries validate this range.

Change items retain polymorphic `value` and `original_value` fields as `JsonElement`. Movie and TV
alternative titles use different JSON keys (`titles` and `results`); the established DTO exposes both as
`Titles`. Image paths become URLs using cached configuration, a supported size and
`TmdbImageConfiguration.ImageUrl`. Catalog vote averages and public review scores support decimal values;
these are distinct from reading or writing a user's personal ratings.

## Errors and limits

New explicit catalog operations throw `TmdbException` for HTTP failures, including 404, malformed or null
JSON, and explicit `success: false` even with HTTP 200. `StatusCode` is the HTTP status when available;
`ApiStatusCode` is TMDB's numeric `status_code` when supplied. Error messages use route templates and omit
query values and provider-supplied text. Non-JSON error bodies preserve the HTTP failure.

Pre-existing convenience methods preserve their 404 behavior (nullable details or their established
empty-result fallback) and provider-message handling. They do not populate `ApiStatusCode`.
Network failures remain HTTP exceptions. Response-body deadlines and caller cancellation raise
`OperationCanceledException`; successful and error bodies observe `ResponseBodyTimeout` and are disposed.

The registered standard resilience pipeline retries eligible reads on transient failures and honors
`Retry-After`. Partially read bodies are not retried. TMDB documents a changeable ceiling around 40 requests
per second; this is not a guaranteed allowance. Respect 429 responses. The client does not impose a separate
shared rate limiter.

## Compatibility and limitations

Coverage is limited to the read-only catalog scope above and the reviewed rolling reference. Contract-derived
fixtures and existing recorded catalog responses verify offline behavior; they do not establish live
compatibility for every endpoint. Tests do not contact TMDB or change remote account data.

Known reference gaps are handled deliberately:

- The movie-recommendations schema is an empty object. The client returns the standard movie page
  representation, with an authored fixture for that response.
- Some season vote-average fields are described as integers. The client accepts decimal values, including
  those in recorded catalog responses.
- Several nullable scalar fields have no useful schema type. Known scalar fields remain nullable, while
  genuinely polymorphic change values remain JSON. Unknown object fields are preserved.
- Discovery's `with_release_type` schema says integer while its description permits comma/pipe expressions;
  the query uses a string to preserve those expressions.
- Keyword-movie lookup is deprecated upstream; discovery is the supported replacement.
- The reference describes the public-list `id` as a string and list items as movies; the live API returns
  a numeric `id` and mixes movies and TV series, told apart by `media_type`. It describes the item-status
  `id` as an integer; the live API returns a string. The models follow the observed responses.

TMDB requires attribution, including its logo and prescribed acknowledgement. Watch-provider attribution
has additional JustWatch requirements. See the official references and the package's attribution section.

## Operation diagnostics

The client offers Debug completion events and optional logical-operation tracing with allowlisted fields.
Timing includes response reading and validation. These signals do not establish server-side completion
or mutation rollback. See [logging and operation tracing](observability.md) for opt-in configuration,
privacy boundaries and the default no-replay policy for unsafe HTTP methods.


The standard pipeline is enabled by default and can be skipped through the eager provider-specific
registration callback. Existing overloads retain their defaults. See [resilience registration](resilience-registration.md)
for tuning, opting out and the client/application behaviors that remain active.

## References

### Official documentation

<!-- BEGIN GENERATED API REFERENCES -->
- [v3 OpenAPI document](https://developer.themoviedb.org/openapi/tmdb-api.json)
- [API reference](https://developer.themoviedb.org/reference/intro/getting-started)
- [Application authentication](https://developer.themoviedb.org/docs/authentication-application)
- [Append to response](https://developer.themoviedb.org/docs/append-to-response)
- [Tracking changes](https://developer.themoviedb.org/docs/tracking-content-changes)
- [Error and limit codes](https://developer.themoviedb.org/docs/errors)
- [Rate limiting](https://developer.themoviedb.org/docs/rate-limiting)
- [Keyword movies and its replacement](https://developer.themoviedb.org/reference/keyword-movies)
- [Movie watch providers and JustWatch attribution](https://developer.themoviedb.org/reference/movie-watch-providers)
- [FAQ and attribution](https://developer.themoviedb.org/docs/faq)
<!-- END GENERATED API REFERENCES -->
