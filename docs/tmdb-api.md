# TMDB API notes

`Pons.Tmdb` retrieves movie and TV metadata, localized titles, artwork and certifications from TMDB.

| Item | Value |
| --- | --- |
| API | v3 |
| Documentation | Rolling reference |
| Last checked | 2026-12-10 |

## Scope and coverage

The client exposes read operations for movie/series search, external-id lookup, movie/series/season/episode
details, credits, translations, certifications, images and configuration. It does not cover the entire
upstream API. See the [package README](../src/Pons.Tmdb/README.md) for public methods and examples.

## Authentication

| Fact | Evidence |
| --- | --- |
| Base URL `https://api.themoviedb.org/3` | Official |
| Authentication with the API Read Access Token (`Authorization: Bearer <token>`), from the account's API settings; the older `api_key` query parameter also works, but puts the key in the address | Official |

## Operations

| Fact | Evidence |
| --- | --- |
| `language` (such as `es-MX`) picks the language of titles, synopses and genre names | Official; Observed |
| `append_to_response` adds sub-resources (`external_ids`, `credits`, `images`, `alternative_titles`, `translations`, `release_dates`, `content_ratings`) to a movie or series request, so one request brings everything | Official; Observed |
| With `language` set, appended `images` are limited to that language unless `include_image_language` lists more; the client sends `<language>,en,null` (`null` for images without text) | Official |
| `search/movie` takes `year`, `search/tv` takes `first_air_date_year`; both rank matches of that year first and still return others. Pages hold 20 results, with `page`, `total_pages` and `total_results` | Official; Observed |
| `find/{id}?external_source=imdb_id` (or `tvdb_id`) answers `movie_results`, `tv_results`, `tv_episode_results`, `tv_season_results` and `person_results` | Official; Observed |

### Images

| Fact | Evidence |
| --- | --- |
| Image paths (`/abc.jpg`) become addresses with `configuration`: `secure_base_url` (`https://image.tmdb.org/t/p/`) + a size (`w92` ... `w780`, `original`) + the path | Official; Observed |
| Each image has `iso_639_1` (the language of its text, `null` without text), `width`, `height`, `aspect_ratio` and votes; posters can be several thousand pixels high | Observed |

## Models and pagination

| Fact | Evidence |
| --- | --- |
| `alternative_titles` of a movie lists its titles under `titles`; of a series, under `results` | Observed |
| External ids: a movie has `imdb_id` (and `wikidata_id`...); a series also has `tvdb_id` | Observed |
| Certifications: a movie has `release_dates`, per country, each with a `certification` and a release `type` (1 premiere, 2 limited theatrical, 3 theatrical, 4 digital, 5 physical, 6 TV); a series has `content_ratings`, one `rating` per country | Official; Observed |
| A certification can be an empty string, and a country can list several release dates with different ones | Observed |

Search responses contain `page`, `total_pages` and `total_results`; callers request subsequent pages
explicitly.

## Errors and limits

| Fact | Evidence |
| --- | --- |
| A resource that does not exist answers 404 with `status_code` 34 in the body | Observed |
| The legacy limit of 40 requests every 10 seconds no longer applies | Community ([TMDB staff](https://www.themoviedb.org/talk/5317af69c3a3685c4a0003b1?page=1)) |
| The current ceiling is about 50 requests per second and 20 connections per IP, counted per IP address, not per key; it can change | [Official](https://developer.themoviedb.org/docs/rate-limiting); Community |
| A request over the limit gets 429 | Community |

Resource-detail methods return null for missing resources; other API failures throw `TmdbException`
(**Client**).

## Compatibility and limitations

The official reference is rolling. Observed response representations inform client handling but do not
establish complete upstream API compatibility.

### Attribution

TMDB asks applications that use its data to show its logo and the notice "This product uses the TMDB API but
is not endorsed or certified by TMDB" ([FAQ](https://developer.themoviedb.org/docs/faq)).

## References

### Official documentation

- [API reference](https://developer.themoviedb.org/reference/intro/getting-started)
- [Developer documentation](https://developer.themoviedb.org/docs/getting-started)
- [Rate limiting](https://developer.themoviedb.org/docs/rate-limiting)
- [FAQ](https://developer.themoviedb.org/docs/faq)

### Community references

- [TMDB support discussions](https://www.themoviedb.org/talk)
- [Rate-limit discussion (TMDB staff)](https://www.themoviedb.org/talk/5317af69c3a3685c4a0003b1?page=1)
