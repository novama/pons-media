# OpenSubtitles API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.OpenSubtitles` searches subtitle catalogs, requests download conversions and manages explicit AI translation, transcription and language-detection jobs. AI job submissions require account credits.

| Item | Value |
| --- | --- |
| API | REST v1 |
| Base path | `/api/v1` |
| Documentation | v1.0.1 (rolling) |
| Last checked | 2026-12-11 |
| Capability groups | `subtitles.search`, `subtitles.download`, `account.read`, `ai-jobs.read`, `ai-jobs.submit`, `ai-jobs.manage` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The following maps all **35 method/path operations** listed in the expanded reference to the client. The
Stoplight document lists 23 of these operations. This is REST API v1 coverage; the legacy XML-RPC API and
separate services are outside this package. No subtitle-upload, voting or deletion route is documented in
either REST reference, so this client does not invent one.

| Method and path                                  | Client operation                                             |
| ------------------------------------------------ | ------------------------------------------------------------ |
| `POST /login`                                    | `LoginAsync` (also automatic with configured credentials)    |
| `DELETE /logout`                                 | `LogoutAsync`                                                |
| `GET /infos/user`                                | `GetUserInfoAsync`                                           |
| `GET /infos/languages`                           | `GetLanguagesAsync`                                          |
| `GET /infos/formats`                             | `GetFormatsAsync`                                            |
| `GET /features`                                  | `SearchFeaturesAsync`                                        |
| `GET /subtitles`                                 | `SearchAsync`, `EnumerateSubtitlesAsync`                     |
| `GET /utilities/guessit`                         | `GuessFileNameAsync`                                         |
| `GET /discover/popular`                          | `GetPopularFeaturesAsync`                                    |
| `GET /discover/latest`                           | `GetLatestSubtitlesAsync`                                    |
| `GET /discover/most_downloaded`                  | `GetMostDownloadedSubtitlesAsync`                            |
| `POST /download`                                 | `GetDownloadAsync`, `GetDownloadWithOptionsAsync`            |
| `GET /ai/credits`                                | `GetAiCreditsAsync`                                          |
| `GET /ai/credits/buy`                            | `GetAiCreditPackagesAsync`                                   |
| `POST /ai/credits/buy`                           | `GetAiCreditPackagesForReceiptAsync`                         |
| `GET /ai/info/translation`                       | `GetTranslationServicesAsync`                                |
| `GET /ai/info/transcription`                     | `GetTranscriptionServicesAsync`                              |
| `POST /ai/translate`                             | `TranslateAsync`                                             |
| `GET /ai/translate/{correlation_id}`             | `GetTranslationStatusAsync`                                  |
| `POST /ai/translation/{correlation_id}`          | `GetTranslationStatusAsync(usePost: true)`                   |
| `POST /ai/transcribe`                            | `TranscribeAsync`                                            |
| `GET /ai/transcribe/{correlation_id}`            | `GetTranscriptionStatusAsync`                                |
| `POST /ai/transcribe/{correlation_id}`           | `GetTranscriptionStatusAsync(usePost: true)`                 |
| `POST /ai/detect_language_text`                  | `DetectSubtitleLanguageAsync`                                |
| `POST /ai/detect_language_audio`                 | `DetectAudioLanguageAsync`                                   |
| `GET /ai/detect_language_audio/{correlation_id}` | `GetAudioLanguageDetectionStatusAsync`                       |
| `POST /ai/detect_language`                       | `DetectLanguageAsync`                                        |
| `POST /ai/detectLanguage/{correlation_id}`       | `GetLanguageDetectionStatusAsync`                            |
| `POST /ai/recent_media`                          | `GetAiRecentMediaAsync`                                      |
| `POST /ai/userinfo`                              | `GetAiUserInfoAsync`                                         |
| `POST /ai/payment_history`                       | `GetAiPaymentHistoryAsync`                                   |
| `POST /ai/recent_activities`                     | `GetAiRecentActivitiesAsync`                                 |
| `POST /ai/download`                              | `StartAiDownloadAsync` (form adapter; see limitations below) |
| `GET /ai/download/{correlation_id}`              | `GetAiDownloadStatusAsync`                                   |
| `GET /ai/files/{media_file_id}/{file_name}`      | `DownloadAiFileAsync`                                        |

## Authentication

| Fact                                                                                                                                                                                                           | Evidence                         |
| -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------- |
| Base URL `https://api.opensubtitles.com/api/v1`; VIP users `https://vip-api.opensubtitles.com/api/v1`                                                                                                          | Official                         |
| `Api-Key: <key>` on every request; the key comes from the developer's profile on opensubtitles.com                                                                                                             | Official                         |
| `Authorization: Bearer <token>` from `/login` for user requests (download, user info, logout)                                                                                                                  | Official                         |
| `User-Agent` documented on every endpoint as `<app name> v<version>`, not marked required. Third-party guides say generic agents may be blocked, so the client requires one (`OpenSubtitlesOptions.UserAgent`) | Official; Community; Unconfirmed |
| JSON responses; JSON login/download bodies; multipart AI uploads                                                                                                                                               | Official                         |
| A wrong API key gets 403 `You cannot consume this service`                                                                                                                                                     | Observed                         |

### Sessions and account information

| Fact                                                                                                                                                                                       | Evidence                                               |
| ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------ |
| `POST /login` with `{ "username", "password" }` returns `token`, `base_url`, `status` and `user` (`allowed_downloads`, `allowed_translations`, `level`, `user_id`, `vip`, `ext_installed`) | Official                                               |
| Later requests go to the returned `base_url`, which can select `vip-api.opensubtitles.com` and can be a hostname without a scheme or path                                                  | Official; Observed                                     |
| `vip-api.opensubtitles.com` does not serve `/ai/*` (HTML 404); the client keeps AI requests on the configured host with the VIP token                                                      | Observed                                               |
| Login limit: 1 request per second, 10 per minute, 30 per hour. After a 401, stop sending the same credentials                                                                              | Official                                               |
| `DELETE /logout` destroys the token; a later request with it gets 401                                                                                                                      | Official; Observed                                     |
| `GET /infos/user` returns `allowed_downloads`, `downloads_count`, `remaining_downloads`, `level`, `vip` and `reset_time_utc` without spending a download                                   | Official; Observed                                     |
| Token lifetime                                                                                                                                                                             | Unconfirmed: the client logs in again once after a 401 |

- **Authentication and billing:** AI account and job operations require configured username/password,
  then send the API key and bearer token to the configured API host, also after a VIP login selects
  `vip-api.opensubtitles.com` for other requests. Provider catalog lists can be read anonymously. Job submission and language detection require account credits. Listing checkout
  links does not execute a purchase. There is no automatic submission, polling or payment.

## Operations

### Subtitle search

- **Search:** every documented query parameter is exposed. `Languages = []` omits the language filter;
  language-only and unfiltered searches are supported. `UploaderId` is a separate listing mode, as the
  specification requests: use it without other search filters, with paging and sorting if needed.
  Feature search also supports `query_match` and `full_search`.

Parameters (Official):

| Parameter                                                             | Use                                                                                                                                    |
| --------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| `tmdb_id`, `imdb_id`                                                  | The movie or episode. IMDb as a number, without `tt` and leading zeros                                                                 |
| `id`, `parent_feature_id`, `uploader_id`                              | Feature id, series feature id, or standalone uploader listing                                                                          |
| `parent_tmdb_id`, `parent_imdb_id`, `season_number`, `episode_number` | An episode by its series ("Use parent_imdb_id for TV Shows")                                                                           |
| `type`                                                                | `movie`, `episode` or `all` (default)                                                                                                  |
| `languages`                                                           | Comma-separated codes, sorted alphabetically: `en,es`, `pt-br`, `zh-cn`                                                                |
| `moviehash`                                                           | 16 hex characters (OpenSubtitles hash of the file); "send it along" when it can be computed. The response then marks `moviehash_match` |
| `moviehash_match`                                                     | `include` (default) or `only`                                                                                                          |
| `hearing_impaired`                                                    | `include` (default), `exclude`, `only`                                                                                                 |
| `foreign_parts_only`                                                  | `include` (default), `exclude`, `only`                                                                                                 |
| `machine_translated`                                                  | `exclude` (default), `include`                                                                                                         |
| `ai_translated`                                                       | `include` (default), `exclude`                                                                                                         |
| `trusted_sources`                                                     | `include` (default), `only`                                                                                                            |
| `query`, `year`                                                       | Text search                                                                                                                            |
| `order_by`, `order_direction`, `page`                                 | Sorting on the server is "expensive"                                                                                                   |

Request rules (Official): parameters sorted, lowercase, without default values, to avoid an HTTP redirect.
Observed: unsorted parameters get a 301, so `SubtitleSearch` and `FeatureSearch` sort and lowercase them;
pages hold 50 results (`per_page`), with `total_pages` and `total_count`.

### Download conversion

- **Downloads:** conversion supports `sub_format`, `file_name`, paired `in_fps`/`out_fps`, signed
  `timeshift` and `force_download`. Existing `GetDownloadAsync(int, CancellationToken)` calls are unchanged.

| Fact                                                                                                                                                            | Evidence |
| --------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------- |
| Body: `file_id` (required); optional `sub_format` (from `/infos/formats`: `srt`, `webvtt`...), `file_name`, `in_fps` + `out_fps`, `timeshift`, `force_download` | Official |
| Response: `link`, `file_name`, `requests`, `remaining`, `message`, `reset_time`, `reset_time_utc`                                                               | Official |
| The download is counted when this request is made, not when the link is fetched                                                                                 | Official |
| The link is temporary (at most 3 hours); do not cache it                                                                                                        | Official |
| `Api-Key` always; the `Authorization` header picks whose quota is used. Without login: 5 downloads per IP per 24 hours                                          | Official |
| Files are UTF-8                                                                                                                                                 | Official |

### AI requests and status routes

- **AI wire format:** the expanded official reference documents multipart form uploads, correcting
  Stoplight's query-string file parameters and multipart *response* media types. The client follows
  the expanded reference and parses JSON responses. It retains both documented status-method variants;
  translation's POST status path is **`translation`**, while its GET path is **`translate`**.

### Catalog and utility endpoints

| Endpoint                 | Fact                                                                                                                                                                                                                                                                                                                                                  | Evidence           |
| ------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------ |
| `GET /infos/languages`   | `{ "data": [ { "language_code", "language_name" } ] }`. Language codes include regional variants: Spanish `es`, `ea` (Latin America) and `sp` (Europe); Portuguese `pt-pt`, `pt-br` and `pm`; Chinese `zh-cn`, `zh-tw`, `ze` (bilingual) and `zh-ca` (Cantonese). Use the returned catalog rather than inferring language coverage from sample counts | Official; Observed |
| `GET /infos/formats`     | Output formats                                                                                                                                                                                                                                                                                                                                        | Official           |
| `GET /features`          | Movies, series and episodes by title or id, with `subtitles_counts` per language. Observed: a series has `seasons` (with their episodes) but no `seasons_count`; `year` can come as a string                                                                                                                                                          | Official; Observed |
| `GET /utilities/guessit` | What a file name tells (title, year, season, episode, resolution, source, group), as guessit reads it. Numbers can come as numbers, strings, empty strings or lists, and text as a string or a list, so the client reads them leniently                                                                                                               | Official; Observed |

## Models and pagination

Each result is `{ "id", "type": "subtitle", "attributes": { ... } }` with `language`, `download_count`,
`new_download_count`, `hearing_impaired`, `hd`, `fps`, `votes`, `ratings`, `points`, `from_trusted`,
`foreign_parts_only`, `ai_translated`, `machine_translated`, `release`, `upload_date`, `uploader`,
`feature_details` (`imdb_id`, `tmdb_id`, `parent_*`, `season_number`, `episode_number`, `year`, `title`) and
`files` (`file_id`, `file_name`, `cd_number`) (Official).

- **Files:** AI uploads and AI file responses have a 100,000,000-byte limit. Upload buffers belong to
  the caller and must remain unchanged until completion. Ordinary subtitle-link downloads retain the
  existing 10 MiB cap. `DownloadAiFileAsync` takes an id and file name and uses the configured API host;
  it does not attach credentials to arbitrary job result URLs. The official file route may return content or
  JSON, so the method returns the actual response bytes without assuming text or rewriting the payload.

- **Enumeration:** subtitle pages are fetched lazily from the requested starting page. Cancellation is
  checked between items and requests. Empty pages and the reported final page stop enumeration;
  inconsistent page metadata throws. `maxPages` defaults to 1000 and throws when reached with more
  results remaining. Results are not a snapshot, so concurrent uploads can change page membership.

## Errors and limits

| Fact                                                                                                                                            | Evidence                                                                                                                                                                    |
| ----------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| About 5 requests per second per IP                                                                                                              | Official; Community                                                                                                                                                         |
| `/features`: at most 40 requests per 10 seconds                                                                                                 | Official                                                                                                                                                                    |
| HTTP 429 when a limit is exceeded                                                                                                               | Community                                                                                                                                                                   |
| Responses can include `RateLimit-Limit`, `RateLimit-Remaining`, `RateLimit-Reset` (seconds) and `X-RateLimit-*-Second`; use the returned values | Observed                                                                                                                                                                    |
| Official examples give different daily allowances; read `allowed_downloads` and `remaining` at runtime instead of assuming a fixed quota        | Official; Unconfirmed                                                                                                                                                       |
| Error body or status when the daily quota is used up                                                                                            | Unconfirmed: the client takes a 406, or any refusal of `/download` with `remaining` ≤ 0, as "quota used up until `reset_time_utc`" (`OpenSubtitlesException.QuotaExceeded`) |

- **Transport:** the default registered handler rejects redirects, preventing the API key from following
  redirects. Consumers replacing the primary handler must preserve that behavior. A refused token
  triggers one reauthentication and a recreated request body. Transient POST failures are not retried;
  callers should resolve an uncertain job outcome before submitting again.

## Compatibility and limitations

- **Discovery:** the popular route is described as features but references a standalone `Subtitle`
  schema in Stoplight. The client uses a feature envelope, consistent with the operation's description
  and with the live response (Observed). Latest and most-downloaded results use subtitle pages. Discovery
  does not document a page parameter; the client does not fabricate one.

- **Incomplete upstream schemas:** `/ai/download` does not describe its submission fields, so
  `AiDownloadRequest.Fields` forwards explicit caller-supplied multipart fields without claiming a
  verified workflow. Payment records remain `JsonElement` values because the only official example
  is an empty list. AI job error payloads, quality/readability reports and task parameters remain JSON;
  common output/billing/language fields are typed, and extension data preserves additional fields.

AI job, upload, account-history and file operations have not been live-verified; the AI credit,
credit-package and service-catalog reads have. Authored contract fixtures verify client handling; they do
not establish server acceptance of every route variant or unspecified field.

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
- [OpenAPI document](https://opensubtitles.stoplight.io/api/v1/projects/opensubtitles/opensubtitles-api/nodes/open_api.json)
- [Expanded API reference](https://ai.opensubtitles.com/api-docs)
- [Help center](https://opensubtitles.tawk.help/article/about-the-api)
<!-- END GENERATED API REFERENCES -->

### Community references

- [API discussions](https://forum.opensubtitles.com/t/does-the-client-need-to-wait-after-a-successful-login/2247)
