# TMDB response fixtures

`v3-contract.json` contains synthetic responses for the 116 supported read-only catalog operations. They were authored
from the [official OpenAPI document](https://developer.themoviedb.org/openapi/tmdb-api.json), `info.version: 3`,
checked on 2026-12-12. The reviewed document's SHA-256 is
`1c709375fe994e58c5a35aba7c9abfa7f28aa7103ed6c2052ea5ab0b62af081b`.
Fixtures contain synthetic catalog values, not real people or movie descriptions. Contract tests verify GET
requests without bodies, routes, query parameters and response-field preservation using source-generated
metadata. They make no network calls and contain no account or session fixtures.

The empty movie-recommendations schema is represented by an authored movie page. Country maps use synthetic
availability data; catalog vote fields include decimals to cover overly narrow upstream integer schemas.
The public-list fixtures follow observed responses where the document differs: list details use a numeric `id`
and mixed movie and TV items, and item status uses a string `id`.
Additional behavior tests cover polymorphic change values, query validation, safe error messages, failed
responses, body deadlines, cancellation and retries. These are offline compatibility checks; they do not
establish live compatibility for every supported endpoint.

## Recorded catalog responses

Bodies of real TMDB API v3 responses, recorded on 2026-12-07 and 2026-12-08 with the owner's Read Access Token
(the token is not in the files: it travels in the request header). They are replayed by
`RecordedTmdbHandler`, so the tests run offline.

| File | Request |
| --- | --- |
| `search-movie-dracula-1931.json` | `search/movie?query=Dracula&year=1931` |
| `search-movie-nothing.json` | `search/movie` with a title TMDB does not have |
| `search-tv-breaking-bad-2008.json` | `search/tv?query=Breaking Bad&first_air_date_year=2008` |
| `find-imdb-tt0021814.json` | `find/tt0021814?external_source=imdb_id` |
| `find-tvdb-81189.json` | `find/81189?external_source=tvdb_id` |
| `movie-138.json` | `movie/138?append_to_response=external_ids` |
| `tv-1396.json` | `tv/1396?append_to_response=external_ids` |
| `tv-1396-season-5-episode-14.json` | `tv/1396/season/5/episode/14` |
| `tv-1396-season-5.json` | `tv/1396/season/5` |
| `search-movie-dracula-page-2.json` | `search/movie?query=Dracula&page=2` |
| `movie-138-images.json` | `movie/138/images` |
| `tv-1396-images.json` | `tv/1396/images` |
| `genre-movie-list-es-MX.json` | `genre/movie/list?language=es-MX` |
| `genre-tv-list.json` | `genre/tv/list` |
| `configuration.json` | `configuration` |
| `movie-138-credits.json` | `movie/138/credits` |
| `movie-138-external-ids.json` | `movie/138/external_ids` |
| `movie-138-alternative-titles.json` | `movie/138/alternative_titles` |
| `movie-138-translations.json` | `movie/138/translations` |
| `movie-138-release-dates.json` | `movie/138/release_dates` |
| `tv-1396-credits.json` | `tv/1396/credits` |
| `tv-1396-external-ids.json` | `tv/1396/external_ids` |
| `tv-1396-alternative-titles.json` | `tv/1396/alternative_titles` |
| `tv-1396-translations.json` | `tv/1396/translations` |
| `tv-1396-content-ratings.json` | `tv/1396/content_ratings` |
| `movie-138-everything-es-MX.json` | `movie/138?append_to_response=external_ids,credits,images,alternative_titles,translations,release_dates&include_image_language=es,en,null&language=es-MX` |
| `tv-1396-everything.json` | `tv/1396?append_to_response=external_ids,credits,images,alternative_titles,translations,content_ratings` |
