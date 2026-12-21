# Using Pons.Omdb

The client offers three read-only operations. Applications own candidate selection and any fallback
between metadata providers; Pons.Omdb does not depend on another provider package.

## Registration

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pons.Omdb;

services.AddOmdb(configuration, OmdbOptions.SectionName);
```

Configure the required `ApiKey`, for example through `Omdb__ApiKey`. `BaseAddress` defaults to
`https://www.omdbapi.com/` and requires HTTPS. `ResponseBodyTimeout` defaults to 30 seconds.
Settings are captured at client construction, validated on resolution and at host startup.

The registration callback is eager and separate from connection settings:

```csharp
services.AddOmdb(configuration, OmdbOptions.SectionName,
    registration => registration.UseStandardResilience = false);
```

Matching repeat registrations compose connection callbacks without duplicating infrastructure.
Conflicting resilience choices fail immediately. See [resilience configuration](../resilience-registration.md).

## Search for candidates

```csharp
var page = await client.SearchAsync(new OmdbSearchQuery
{
    Title = "The Matrix",
    Type = OmdbMediaType.Movie,
    Year = 1999,
    Page = 1,
}, cancellationToken);
```

Use OmdbMediaType.Series for series. Type and year may be omitted. Each call reads exactly one page;
request another page explicitly, up to OMDb's page limit of 100. Results contain IMDb IDs, title,
year text, type and poster addresses. Preserve the provider identity and compare type/year/title before
choosing a candidate; the first result is not automatically a confirmed match.

## Look up an IMDb ID

```csharp
var title = await client.GetByImdbIdAsync("tt0133093",
    new OmdbDetailsQuery { Plot = OmdbPlot.Full }, cancellationToken);
```

Omitting query requests a short synopsis. IDs retain their `tt` prefix and accept at least seven
ASCII digits, without a seven- or eight-digit fixed-width assumption. A successful reply must identify
the requested title. Explicit provider not-found replies return null.

## Look up a title directly

```csharp
var title = await client.GetByTitleAsync(new OmdbTitleQuery
{
    Title = "The Matrix",
    Year = 1999,
    Type = OmdbMediaType.Movie,
    Plot = OmdbPlot.Brief,
}, cancellationToken);
```

OMDb selects a single match. Prefer candidate search when remakes, localized titles or uncertain years
make identity ambiguous. No lookup guarantees that another provider contains the same title.

## Responses and recovery

Missing text and `N/A` become null. Series year intervals and formatted dates, runtimes, vote counts
and ratings remain text. Ratings retain their source scale. Missing ratings collections become empty.
Poster values are addresses only; the library performs no image requests.

An empty search page/null details means an explicitly recognized provider not-found reply. Other
provider failures throw OmdbException, even if HTTP status is 200. Inspect `ErrorCode` for
AuthenticationFailed, QuotaExceeded, SearchTooBroad or ProviderError, and `StatusCode` for HTTP status.
HTTP 401 can carry either AuthenticationFailed or QuotaExceeded. Inspect the error code to distinguish
them. For HTTP 401, 403 and 429 without a recognized authentication or quota message, the error code is
null and the HTTP status is preserved.
Unknown/malformed success responses fail rather than becoming fabricated empty results. No raw provider
error text is exposed through messages. Cancellation and network errors preserve their standard types.

The free API key currently permits 1,000 daily requests. Avoid fetching details for every search result.
Cache appropriately in the application, and distinguish "not found" from a temporary outage or quota
failure. Do not automatically retry exhausted daily quotas. The default pipeline retries transient
HTTP failures, not provider errors inside HTTP 200 or body-deserialization failures.

## Logging, tracing and metadata

`Pons.Omdb` supports one safe Debug completion per operation and optional ActivitySource tracing.
There are no keys, titles, IMDb IDs, URLs, response bodies or exception objects in these events.
See [observability](../observability.md). `OmdbClientInfo.About` reads local reference/scope metadata
without a request; it does not report connected-service health or live verification.

## Provider data terms

OMDb publishes its data under CC BY-NC 4.0. The package's MIT license covers library code, not the
provider's data. Preserve required attribution and check the provider's terms for the intended usage.

## Related documentation

- [API contract and endpoint coverage](../omdb-api.md)
- [Resilience configuration](../resilience-registration.md)
- [Logging and tracing](../observability.md)
- [Local client metadata](../local-about.md)
