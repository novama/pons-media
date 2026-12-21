# OMDb API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Omdb` searches title candidates and reads movie/series details by title or IMDb ID. Candidate selection and provider fallback remain application-owned.

| Item | Value |
| --- | --- |
| API | Query API |
| Base path | `/` |
| Documentation | Swagger 2.0 document (info.version: 1.0; rolling) |
| Last checked | 2026-12-20 |
| Capability groups | `catalog.search`, `catalog.read` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client implements three read-only operations: paginated title search, lookup by IMDb ID and single
title lookup. It does not select a search candidate, call another provider, download posters or expose
season/episode listing operations. Movie and series filters are exposed; when omitted, the server
chooses eligible types and response type strings remain open-ended.

## Authentication

Requests use HTTPS with the required `apikey` query parameter and `r=json`. The service root defaults
to `https://www.omdbapi.com/`; a configured proxy prefix is preserved. Addresses with HTTP, user
information, queries or fragments are rejected. Factory handlers disable redirects to avoid forwarding
credentials, and remove request loggers to reduce noise and private URL exposure.

## Operations

| Request parameters | Client method | Result |
| --- | --- | --- |
| `s`, optional `type`/`y`, `page` | SearchAsync | One candidate page and total count |
| `i`, `plot` | GetByImdbIdAsync | A title with the requested IMDb ID |
| `t`, optional `type`/`y`, `plot` | GetByTitleAsync | The provider-selected title match |

The official reference defines all three as GET requests to the service root. The Swagger document
describes title lookup as the most popular match; it is not an exact-identity guarantee.
Search supports pages 1 through 100. Pons fetches only the requested page, even when the reported total
exceeds the reachable pages. Synopsis options map to `short` and `full`.

Client validation rejects blank titles, invalid enum values, years outside 1–9999 and invalid pages.
IMDb title IDs use lowercase `tt` followed by at least seven ASCII digits; eight-digit and longer IDs
are accepted. ID lookups require the returned identity to match the request. Successful candidates
and details must contain a valid IMDb ID and nonblank title. Partial detail fields are otherwise allowed.

## Models and unavailable values

Search results retain title, IMDb ID, year, provider type and poster address. Details additionally
include synopsis, release/runtime text, genres, credits, languages, countries, awards, ratings and
series season-count text when available.

The provider's `N/A` string becomes null. Year intervals, dates, runtime units, vote-count separators,
season-count text and rating scales are preserved as text rather than guessed or coerced to zero.
Missing/null ratings collections become empty. Unknown fields are ignored; unknown media types remain
strings. No image is downloaded and no Poster API access is required by the client.

## Errors and limits

OMDb's published Swagger document omits response schemas. A live request with a synthetic invalid
key returned HTTP 401 and an `Invalid API key!` error in the JSON body. Offline fixtures cover the
other error shapes below.

Only `Response: "False"` with exactly `Movie not found!`, `Series not found!` or `Episode not found!`
is treated as absence: an empty search page or null details. HTTP 404 by itself is an HTTP failure,
not a confirmed missing title. Missing/unknown response markers, invalid JSON, missing identity or
incomplete successful search pages throw OmdbException.

| Provider error text | Safe OmdbException.ErrorCode |
| --- | --- |
| `Invalid API key!`, `No API key provided.` | AuthenticationFailed |
| `Request limit reached!`, `Daily request limit reached!` | QuotaExceeded |
| `Too many results.` | SearchTooBroad |
| Other provider rejections in a successful HTTP response | ProviderError |

Rejections preserve the original HTTP status. For HTTP 401, 403 and 429, the client inspects up to
4 KiB for a JSON failure envelope and assigns a code when it recognizes the authentication or quota
message. An empty, invalid, oversized or unrecognized body yields the HTTP status with a null error
code. Raw provider text is excluded from exception messages and diagnostics.
Network errors remain HttpRequestException. Caller cancellation and body deadlines remain
OperationCanceledException. The free API key currently has a 1,000-request daily allowance.

The standard pipeline retries transient HTTP/network failures on reads; it does not retry a successful
HTTP response carrying a provider error or a failed body read. Connection settings and a separate body
deadline remain active when Pons resilience is disabled. See [resilience registration](resilience-registration.md)
and [observability](observability.md).

## Compatibility and limitations

Live verification with an active OMDb key exercised all three operations through `IOmdbClient`:

| Operation | Request | Observed result |
| --- | --- | --- |
| `SearchAsync` | *The Matrix*, movie, 1999, page 1 | Six candidates and six total results. The page included *The Matrix* (1999), `tt0133093`. |
| `GetByImdbIdAsync` | `tt0133093`, full plot | Returned *The Matrix* with the requested IMDb ID, a synopsis and three ratings. |
| `GetByTitleAsync` | *Breaking Bad*, series, 2008 | Returned `tt0903747`, the 2008–2013 year interval and five seasons. |

These observations apply to the sampled titles. Search counts and ratings can change as OMDb updates
its catalog. Quota failures remain covered by offline fixtures.
A larger or different catalog does not establish higher matching accuracy for a particular title.
Automatic provider fallback, candidate scoring and caching belong to the consuming application.

The package code is MIT licensed. OMDb's data is separately offered under CC BY-NC 4.0; API access
does not remove those terms. OMDb is not the official IMDb API.

## References

### Official documentation

<!-- BEGIN GENERATED API REFERENCES -->
- [OMDb parameter reference](https://www.omdbapi.com/)
- [Published Swagger document](https://www.omdbapi.com/swagger.json)
- [API keys and free quota](https://www.omdbapi.com/apikey.aspx)
<!-- END GENERATED API REFERENCES -->
