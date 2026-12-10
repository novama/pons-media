# OpenSubtitles REST API notes

> [!NOTE]
> **Official reference baseline:** OpenSubtitles REST API **v1**. The linked
> [official OpenAPI document](https://opensubtitles.stoplight.io/api/v1/projects/opensubtitles/opensubtitles-api/nodes/open_api.json)
> reports **`info.version: 1.0.1`**, checked on **2026-12-10**. The original specification review was on
> **2026-12-07**; its exact revision was not archived. The current metadata does not establish that every
> historical observation below was made against that same documentation revision.

What `Pons.OpenSubtitles` relies on, and what the API did when it was called. Each fact says where it
comes from:

- **Spec**: the official OpenAPI document behind the documentation site
  ([open_api.json](https://opensubtitles.stoplight.io/api/v1/projects/opensubtitles/opensubtitles-api/nodes/open_api.json)),
  read on 2026-12-07. The documentation pages themselves render only in a browser. Facts marked
  *(spec, summarized)* come from a summary of a section that was not read word for word.
- **Help**: the OpenSubtitles help center ([About the API](https://opensubtitles.tawk.help/article/about-the-api)).
- **Forum**: posts on [forum.opensubtitles.com](https://forum.opensubtitles.com/t/does-the-client-need-to-wait-after-a-successful-login/2247).
- **Live**: seen when calling the API on 2026-12-07 and 2026-12-08, with an API key alone and with a VIP account.
- **Unconfirmed**: not found in an official source; the client does not depend on it.

## Servers and headers

| Fact | Source |
| --- | --- |
| Base URL `https://api.opensubtitles.com/api/v1`; VIP users `https://vip-api.opensubtitles.com/api/v1` | Spec |
| `Api-Key: <key>` on every request; the key comes from the developer's profile on opensubtitles.com | Spec |
| `Authorization: Bearer <token>` from `/login` for user requests (download, user info, logout) | Spec |
| `User-Agent` documented on every endpoint as `<app name> v<version>`, not marked required. Third-party guides say generic agents may be blocked, so the client requires one (`OpenSubtitlesOptions.UserAgent`) | Spec; third-party, unconfirmed |
| JSON in and out (`Content-Type: application/json`) | Spec |
| A wrong API key gets 403 `You cannot consume this service` | Live |

## Login and user

| Fact | Source |
| --- | --- |
| `POST /login` with `{ "username", "password" }` returns `token`, `base_url`, `status` and `user` (`allowed_downloads`, `allowed_translations`, `level`, `user_id`, `vip`, `ext_installed`) | Spec |
| Later requests go to the returned `base_url`. For a VIP account it was `vip-api.opensubtitles.com`, a host without scheme or path | Spec; live |
| Login limit: 1 request per second, 10 per minute, 30 per hour. After a 401, stop sending the same credentials | Spec |
| `DELETE /logout` destroys the token; a later request with it gets 401 | Spec; live |
| `GET /infos/user`: `allowed_downloads`, `downloads_count`, `remaining_downloads`, `level`, `vip`, `reset_time_utc`; it does not spend a download. A VIP account had 1000 downloads a day | Spec; live |
| Token lifetime | Unconfirmed: the client logs in again once after a 401 |

## Search: `GET /subtitles`

Parameters *(spec, summarized)*:

| Parameter | Use |
| --- | --- |
| `tmdb_id`, `imdb_id` | The movie or episode. IMDb as a number, without `tt` and leading zeros |
| `parent_tmdb_id`, `parent_imdb_id`, `season_number`, `episode_number` | An episode by its series ("Use parent_imdb_id for TV Shows") |
| `type` | `movie`, `episode` or `all` (default) |
| `languages` | Comma-separated codes, sorted alphabetically: `en,es`, `pt-br`, `zh-cn` |
| `moviehash` | 16 hex characters (OpenSubtitles hash of the file); "send it along" when it can be computed. The response then marks `moviehash_match` |
| `hearing_impaired` | `include` (default), `exclude`, `only` |
| `foreign_parts_only` | `include` (default), `exclude`, `only` |
| `machine_translated` | `exclude` (default), `include` |
| `ai_translated` | `include` (default), `exclude` |
| `trusted_sources` | `include` (default), `only` |
| `query`, `year` | Text search |
| `order_by`, `order_direction`, `page` | Sorting on the server is "expensive" |

Request rules *(spec, summarized)*: parameters sorted, lowercase, without default values, to avoid an
HTTP redirect. Live: unsorted parameters get a 301, so `SubtitleSearch` and `FeatureSearch` sort and
lowercase them; pages hold 50 results (`per_page`), with `total_pages` and `total_count`.

Each result is `{ "id", "type": "subtitle", "attributes": { ... } }` with `language`,
`download_count`, `new_download_count`, `hearing_impaired`, `hd`, `fps`, `votes`, `ratings`, `points`,
`from_trusted`, `foreign_parts_only`, `ai_translated`, `machine_translated`, `release`, `upload_date`,
`uploader`, `feature_details` (`imdb_id`, `tmdb_id`, `parent_*`, `season_number`, `episode_number`,
`year`, `title`) and `files` (`file_id`, `file_name`, `cd_number`) (spec).

## Download: `POST /download`

| Fact | Source |
| --- | --- |
| Body: `file_id` (required); optional `sub_format` (from `/infos/formats`: `srt`, `webvtt`...), `file_name`, `in_fps` + `out_fps`, `timeshift`, `force_download` | Spec, summarized |
| Response: `link`, `file_name`, `requests`, `remaining`, `message`, `reset_time`, `reset_time_utc` | Spec, summarized |
| The download is counted when this request is made, not when the link is fetched | Spec |
| The link is temporary (at most 3 hours); do not cache it | Spec |
| `Api-Key` always; the `Authorization` header picks whose quota is used. Without login: 5 downloads per IP per 24 hours | Spec, summarized |
| Files are UTF-8 | Spec, summarized |

## Limits and quotas

| Fact | Source |
| --- | --- |
| About 5 requests per second per IP | Help, forum |
| The developer's consumers page (2026-12-08): an API key alone gives 5 downloads per 24 hours and 5 requests per second per IP; `dev_mode` allows up to 100 downloads a day for testing; paid packages from 2,000 a day; consumers unused for 60 days are removed | Developer's account page |
| `/features`: at most 40 requests per 10 seconds | Spec |
| HTTP 429 when a limit is exceeded | Forum reports |
| Every answer carries `RateLimit-Limit` (5), `RateLimit-Remaining`, `RateLimit-Reset` (seconds) and `X-RateLimit-*-Second` | Live |
| An API key in `dev_mode` without login: `remaining` started at 99 after the first download | Live |
| Daily downloads by account level: the help center gave 20 for a free account, the spec example shows 100 for a "Sub leecher" account, and older reports mention cuts | Contradictory: read `allowed_downloads` and `remaining` at run time instead of assuming a number |
| Error body or status when the daily quota is used up | Unconfirmed: the client takes a 406, or any refusal of `/download` with `remaining` ≤ 0, as "quota used up until `reset_time_utc`" (`OpenSubtitlesException.QuotaExceeded`) |

## Other endpoints

| Endpoint | Fact | Source |
| --- | --- | --- |
| `GET /infos/languages` | `{ "data": [ { "language_code", "language_name" } ] }`. The spec's example has variants only for Portuguese (`pt-pt`, `pt-br`) and Chinese (`zh-cn`, `zh-tw`, `ze` bilingual). Live: 105 languages; Spanish also has `ea` (Latin America) and `sp` (Europe), Portuguese `pm` (Mozambique), Chinese `zh-ca` (Cantonese). Most Spanish subtitles are still filed under `es` (The Matrix: 62 `es`, 2 `ea`, 0 `sp`) | Spec; live |
| `GET /infos/formats` | Output formats | Spec |
| `GET /features` | Movies, series and episodes by title or id, with `subtitles_counts` per language. Live: a series has `seasons` (with their episodes) but no `seasons_count`; `year` can come as a string | Spec; live |
| `GET /utilities/guessit` | What a file name tells (title, year, season, episode, resolution, source, group), as guessit reads it. Numbers can come as numbers, strings, empty strings or lists, and text as a string or a list, so the client reads them leniently | Spec; live |
