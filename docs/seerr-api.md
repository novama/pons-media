# Seerr API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Seerr` reads discovery, media availability, requests, user quotas and service profiles, and exposes explicit request and background-job management. Actions can trigger downloads, scans and notifications.

| Item | Value |
| --- | --- |
| API | v1 |
| Base path | `/api/v1` |
| Documentation | OpenAPI 3.0.2 document (info.version: 1.0.0) |
| Pinned release | Seerr v3.5.2 |
| Last checked | 2026-12-12 |
| Capability groups | `status.read`, `catalog.read`, `requests.read`, `requests.manage`, `users.read`, `profiles.read`, `jobs.read`, `jobs.run`, `jobs.cancel` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client exposes 28 methods covering status, search, basic movie/TV discovery, trending,
movie/TV/season details, media availability, requests and counts, users and quotas, service selections,
explicit request mutations and background-job listing/run/cancel operations. Discovery currently exposes page and language parameters; it does not
expose every upstream discovery filter. This is not full Seerr API coverage.

User administration, session login, general application settings, notification setup, job-schedule edits,
issues, watchlists, media-status changes and media-file deletion are outside this scope. The client has
no dependency on Pons.Tmdb, Pons.Radarr, Pons.Sonarr or any other provider package.

## Authentication

| Fact | Evidence |
| --- | --- |
| Requests use the configured server root plus `/api/v1`, preserving a reverse-proxy prefix | Official; Client |
| The client authenticates using `X-Api-Key`; cookie login is not implemented | Official; Client |
| The API key grants administrator access; applications must protect it and any private returned user/server data | Official: general settings documentation |
| BaseAddress and ApiKey are required and validated at startup; the root excludes `/api/v1` and cannot contain credentials, a query or fragment | Client |
| Automatic redirects and HTTP request logging are disabled in the default registration | Client |

The server enforces permissions, quotas and request transitions. A supplied creation/update UserId is an
explicit operation field, not a global impersonation setting. Reading user records can expose private
information; response models and AdditionalData should not be logged indiscriminately.

## Operations

Paths are relative to `/api/v1`. Contracts come from Official documentation unless Source is noted.
Names and argument validation are Client decisions; examples are in the package README.

| Endpoint | Client method and use |
| --- | --- |
| `GET /status` | GetSystemStatusAsync: version and status; optional update checking |
| `GET /search` | SearchAsync: movie, TV and person results |
| `GET /discover/movies`, `/discover/tv` | DiscoverMoviesAsync / DiscoverTvAsync: page and language |
| `GET /discover/trending` | GetTrendingAsync: page, language, media type and time window |
| `GET /movie/{id}`, `/tv/{id}`, `/tv/{id}/season/{number}` | GetMovieAsync / GetTvAsync / GetSeasonAsync: TMDb details with Seerr availability |
| `GET /media` | GetMediaAsync: offset-selected availability records |
| `GET /request`, `/request/count`, `/request/{id}` | GetRequestsAsync / GetRequestCountsAsync / GetRequestAsync |
| `GET /user`, `/user/{id}`, `/user/{id}/quota` | GetUsersAsync / GetUserAsync / GetUserQuotaAsync |
| `GET /service/radarr`, `/service/sonarr` | GetRadarrServersAsync / GetSonarrServersAsync: sanitized server summaries (Source) |
| `GET /service/radarr/{id}`, `/service/sonarr/{id}` | GetRadarrServerAsync / GetSonarrServerAsync: profiles, folders and tags (Source) |
| `POST /request` | CreateRequestAsync: explicit creation; approval rules can immediately dispatch work |
| `PUT /request/{id}` | UpdateRequestAsync: edit a pending request |
| `DELETE /request/{id}` | DeleteRequestAsync: delete a request, without directly deleting media files |
| `POST /request/{id}/approve`, `/request/{id}/decline` | ApproveRequestAsync / DeclineRequestAsync: explicit transitions |
| `POST /request/{id}/retry` | RetryRequestAsync: explicitly retry a failed request |

### Request creation and management

CreateRequestAsync requires MediaType (`movie` or `tv`) and a positive TMDb MediaId. TV creation also
requires explicit Seasons: `SeerrSeasonSelection.FromSeasons([0, 1])` or `SeerrSeasonSelection.All`, which
serializes as an integer array or the string `"all"`. Season zero denotes specials. Explicit selections
must be nonempty, distinct and nonnegative. The client requires this TV choice before HTTP rather than
relying on an omitted upstream season selection. Movie mutations reject season selections.

UpdateRequestAsync takes an existing Seerr request ID and MediaType. TV updates require explicit season
numbers; the update contract does not accept `"all"`. Optional server/profile/root-folder/language/user
fields are sent only when supplied. ServerId is zero-based and may be zero; other supplied identifiers
must be positive. Is4k and creation IgnoreQuota preserve explicit false. Quota overrides and ownership
changes remain subject to server permissions. Null optional fields are omitted, so the client does not
expose clearing a field by explicitly sending JSON null.

The pinned implementation permits edits and approve/decline transitions only for pending requests and
retry only for failed requests. Conflict responses remain API errors. Creation, approval and retry may
dispatch work to Radarr/Sonarr; the client does not implement their state machine locally. Deleting a
request does not directly call the separate media-file deletion route.

All mutations require explicit method calls. There is no automatic submission, approval, polling or
retry action. Cancellation or an HTTP failure after dispatch does not prove that a mutation was undone;
inspect request state before repeating an action with an uncertain outcome.

### Background jobs

| Endpoint | Client method | Use |
| --- | --- | --- |
| `GET /settings/jobs` | GetJobsAsync | Unpaginated recurring-job snapshots |
| `POST /settings/jobs/{jobId}/run` | RunJobAsync | Explicitly invoke the selected job |
| `POST /settings/jobs/{jobId}/cancel` | CancelJobAsync | Request its cancellation handler, when one exists |

Job IDs are opaque strings selected by the caller, escaped as one path segment. Blank IDs, path
separators, control characters and dot segments are rejected before HTTP. The client submits no body
for run/cancel, changes no schedule and performs no automatic polling or action replay. Mutating replies
must identify the requested job; missing/mismatched identity leaves the outcome unconfirmed.

The pinned implementation invokes the job and immediately returns a snapshot. This is not a completed
scan or synchronization acknowledgment. Cancellation calls cancelFn only when the job has one and still
returns HTTP 200 if it does not; success therefore does not prove a running job stopped. The server also
reports running=false when no running observer exists. Treat Running as a server report, not a global
idle guarantee or proof that work finished. These limitations come from Source, not client inference.

SeerrJob exposes nullable Running, optional NextExecutionTime, raw Type/Interval strings and CronSchedule.
Missing/null Running remains unknown. The schema lists short/long/fixed intervals, while the implementation
uses categories such as minutes/hours and includes cronSchedule. The client follows Source and preserves
future values. Null entries or invalid root arrays are rejected rather than treated as idle snapshots.

## Models and pagination

### Identifiers, states and response shapes

- Catalog Id values and creation MediaId identify TMDb items. SeerrMediaInfo.Id, SeerrMediaRequest.Id and
  SeerrUser.Id are separate local identities. Service IDs belong to Seerr's service configuration and
  are not identifiers from the Radarr/Sonarr clients.
- Search/trending results use SeerrMediaResult with MediaType and optional Title/Name fields. The model
  preserves movie, TV and person results without assuming all results are movies.
- Media availability codes describe standard/4K state separately. The pinned implementation uses
  1 unknown, 2 pending, 3 processing, 4 partially available, 5 available, 6 blocklisted and 7 deleted.
  The OpenAPI description instead labels 6 deleted. Request states use 1 pending, 2 approved,
  3 declined, 4 failed and 5 completed. Numeric values remain open to future codes; they are not a
  shared closed enum. These code mappings come from Source.
- Request-season codes and media-season availability use separate models. ModifiedBy retains JSON
  because the reference allows a user object, string or null.
- Models expose a selected typed subset and preserve additional fields. Missing/null list properties
  are empty. AdditionalData can contain private fields; preservation does not imply every field is typed.

These are Official/Source contract distinctions; model selection and normalization are Client behavior.

### Page conventions

Search/discovery/trending use one-based Page (default 1) and return Page, TotalPages, TotalResults and
Results. Request/media/user lists use Take and Skip (defaults 20 and 0), and return PageInfo with Page,
Pages and Results (the total record count), plus a separate Results array. Take must be positive and
Skip nonnegative. Request/media/user filters and sorts are validated against the pinned contract.

The first client materializes one page per call and does not include async enumeration or checkpoint
storage. Service lists are unpaginated. Multiple pages are not a transactional snapshot; concurrent
changes can cause missing or duplicate records. Returned paths and artwork URLs describe server
resources; the client does not download files automatically.

## Errors and limits

Single-resource GET methods for movies, TV, seasons, requests, users and individual service selections
translate HTTP 404 to null. List reads, quotas and every mutation preserve 404 and other failures in
SeerrException.StatusCode.

The movie, TV and season routes do not answer 404 for an unknown TMDb ID. They catch every failure to read
the item from TMDb, including TMDb not knowing it, and answer HTTP 500 with `Unable to retrieve movie.`,
`Unable to retrieve series.` or `Unable to retrieve season.` (Source; Observed). GetMovieAsync, GetTvAsync and
GetSeasonAsync therefore throw SeerrException with StatusCode 500 for an unknown ID, after the default
pipeline's GET retries, rather than returning null. The response does not distinguish an unknown ID from a
TMDb outage. Missing requests and users do answer 404 (`Request not found.`, `User not found.`) and return
null (Observed). A successful mutation requiring JSON must return a non-null response; the
delete method handles the documented empty 204 response without attempting JSON deserialization.

These generic catalog 500 responses retain the default transient GET retry policy. The client does not
interpret their message as proof of not-found, or disable 500 retries for by-ID reads: an upstream outage
can produce the same response and recover on a later attempt. Actual HTTP 404 still returns null without
retrying a single-resource lookup. Repeated 500s remain HTTP failures, including the HttpFailure diagnostic
outcome. Error bodies are not inspected to decide this policy.

Retries add latency. Elapsed time depends on backoff, jitter, server response timing and the application's
resilience/deadline settings; it is not a fixed duration. Latency-sensitive applications can supply an
appropriate caller deadline or customize the named Seerr pipeline (`SeerrClient.HttpClientName`). Faster
failure does not make an ambiguous 500 equivalent to not-found.

Malformed JSON and missing required root values throw SeerrException. Provider exception messages
exclude raw bodies, keys and query/body values. Network errors and cancellation retain their .NET
types. The factory-managed standard resilience handler may retry GET failures, but automatic retries
are disabled for POST, PUT and DELETE. A consumer-supplied pipeline can change this behavior.

ResponseBodyTimeout is a separate configurable deadline for JSON response bodies; partial reads are
not retried. The default primary handler disables redirects so API credentials remain on the selected
host. Replacement handlers should preserve this policy.

## Compatibility and limitations

The service endpoints return sanitized server summaries and arrays of profiles, root folders, language
profiles and tags in the pinned implementation. The OpenAPI service schemas instead reference full
settings and describe profiles as an object. The client follows Source and does not expose settings
endpoints to compensate for that discrepancy. The TV schema also spells the season-count property
`numberOfSeason`; the implementation uses `numberOfSeasons`.

Offline authored fixtures verify routes, serialization, validation, deadlines and resilience behavior.
Status, catalog, request, media, user and service reads, including request/media/user filter and sort
values, have been checked against a live Seerr v3.5.2 server. Job reads/actions and request creation/management
have not been live-verified. These checks do not establish
every permission combination or every server-side request transition. Legacy Overseerr/Jellyseerr compatibility is not claimed.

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
- [Release-pinned OpenAPI document](https://github.com/seerr-team/seerr/blob/v3.5.2/seerr-api.yml)
- [API-key settings](https://docs.seerr.dev/using-seerr/settings/general/)
<!-- END GENERATED API REFERENCES -->

### Upstream implementation

- [Movie details and their error response](https://github.com/seerr-team/seerr/blob/v3.5.2/server/routes/movie.ts)
- [TV and season details and their error responses](https://github.com/seerr-team/seerr/blob/v3.5.2/server/routes/tv.ts)
- [Request operations](https://github.com/seerr-team/seerr/blob/v3.5.2/server/routes/request.ts)
- [Service selection responses](https://github.com/seerr-team/seerr/blob/v3.5.2/server/routes/service.ts)
- [User reads](https://github.com/seerr-team/seerr/blob/v3.5.2/server/routes/user/index.ts)
- [Availability and request-state codes](https://github.com/seerr-team/seerr/blob/v3.5.2/server/constants/media.ts)
- [TV response mapping](https://github.com/seerr-team/seerr/blob/v3.5.2/server/models/Tv.ts)

- [Job read/run/cancel routes](https://github.com/seerr-team/seerr/blob/v3.5.2/server/routes/settings/index.ts)
- [Scheduled job definitions and optional status/cancellation callbacks](https://github.com/seerr-team/seerr/blob/v3.5.2/server/job/schedule.ts)
