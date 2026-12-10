# TMDB API v3 notes

> [!NOTE]
> **Official reference baseline:** [TMDB API v3](https://developer.themoviedb.org/reference/intro/getting-started).
> This is a rolling reference; no immutable documentation revision was recorded for the original review.
> API-version identification checked on **2026-12-10**. Live observations below remain dated
> **2026-12-07/08** and are not new compatibility checks.

What `Pons.Tmdb` relies on, and what the API did when it was called. Each fact says where it comes
from:

- **Docs**: the official [TMDB API documentation](https://developer.themoviedb.org/docs/getting-started)
  and [reference](https://developer.themoviedb.org/reference/intro/getting-started).
- **Forum**: answers of TMDB staff on [themoviedb.org/talk](https://www.themoviedb.org/talk).
- **Live**: seen in the responses recorded on 2026-12-07 and 2026-12-08 (`tests/Pons.Tmdb.Tests/Responses`).

## Access

| Fact | Source |
| --- | --- |
| Base URL `https://api.themoviedb.org/3` | Docs |
| Authentication with the API Read Access Token (`Authorization: Bearer <token>`), from the account's API settings; the older `api_key` query parameter also works, but puts the key in the address | Docs |
| A resource that does not exist answers 404 with `status_code` 34 in the body | Live |
| `language` (such as `es-MX`) picks the language of titles, synopses and genre names | Docs; live |

## Limits

| Fact | Source |
| --- | --- |
| The old limit of 40 requests every 10 seconds was disabled in December 2019 | Forum ([TMDB staff](https://www.themoviedb.org/talk/5317af69c3a3685c4a0003b1?page=1)) |
| The current ceiling is about 50 requests per second and 20 connections per IP, counted per IP address, not per key; it can change | [Docs](https://developer.themoviedb.org/docs/rate-limiting); forum |
| A request over the limit gets 429 | Forum |

## Requests

| Fact | Source |
| --- | --- |
| `append_to_response` adds sub-resources (`external_ids`, `credits`, `images`, `alternative_titles`, `translations`, `release_dates`, `content_ratings`) to a movie or series request, so one request brings everything | Docs; live |
| With `language` set, appended `images` are limited to that language unless `include_image_language` lists more; the client sends `<language>,en,null` (`null` for images without text) | Docs |
| `search/movie` takes `year`, `search/tv` takes `first_air_date_year`; both rank matches of that year first and still return others. Pages hold 20 results, with `page`, `total_pages` and `total_results` | Docs; live |
| `find/{id}?external_source=imdb_id` (or `tvdb_id`) answers `movie_results`, `tv_results`, `tv_episode_results`, `tv_season_results` and `person_results` | Docs; live |

## Shapes that differ between movies and series

| Fact | Source |
| --- | --- |
| `alternative_titles` of a movie lists its titles under `titles`; of a series, under `results` | Live |
| External ids: a movie has `imdb_id` (and `wikidata_id`...); a series also has `tvdb_id` | Live |
| Certifications: a movie has `release_dates`, per country, each with a `certification` and a release `type` (1 premiere, 2 limited theatrical, 3 theatrical, 4 digital, 5 physical, 6 TV); a series has `content_ratings`, one `rating` per country | Docs; live |
| A certification can be an empty string, and a country can list several release dates with different ones | Live |

## Images

| Fact | Source |
| --- | --- |
| Image paths (`/abc.jpg`) become addresses with `configuration`: `secure_base_url` (`https://image.tmdb.org/t/p/`) + a size (`w92` ... `w780`, `original`) + the path | Docs; live |
| Each image has `iso_639_1` (the language of its text, `null` without text), `width`, `height`, `aspect_ratio` and votes; posters can be several thousand pixels high | Live |

## Attribution

TMDB asks applications that use its data to show its logo and the notice "This product uses the TMDB
API but is not endorsed or certified by TMDB" ([FAQ](https://developer.themoviedb.org/docs/faq)).
