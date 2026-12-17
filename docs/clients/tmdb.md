# Pons.Tmdb client guide

A resilient client for [The Movie Database (TMDB)](https://www.themoviedb.org/) API v3. It exposes 116
read-only catalog operations:

- movie, TV, season, episode and person details, credits, images, videos, translations and external ids;
- search, discovery, trending, recommendations, reviews, collections, companies, networks and keywords;
- watch providers and regional availability, certifications, configuration and change tracking;
- public list contents and membership, global change feeds and individual metadata change histories.

See the [API notes and endpoint mapping](https://github.com/novama/pons-media/blob/main/docs/tmdb-api.md)
for the reference baseline, supported parameters and compatibility details. User/session management, account
state, personal ratings, favorites, watchlists, list editing and API v4 are outside the current scope.

How it works:

- Built on `IHttpClientFactory` with the standard resilience pipeline of `Microsoft.Extensions.Http.Resilience`
  (Polly): GET reads retry with backoff on 429, 5xx and timeouts, with a circuit breaker and attempt/total timeouts.
  Unsafe HTTP methods are excluded from automatic retries; the client exposes only GET operations.
- `System.Text.Json` source generation: no reflection over the models.
- Authenticated with the application's API Read Access Token (Bearer). All operations send GET requests.
- Existing convenience methods preserve their missing-resource behavior. New explicit operations, including
  `WithOptionsAsync` methods, throw `TmdbException` for HTTP failures, including 404, and for `success: false`.
  They expose `StatusCode` and, when supplied, `ApiStatusCode`; their messages omit private request values.

## Use

```csharp
builder.Services.AddTmdb(builder.Configuration, "Tmdb");
// or: builder.Services.AddTmdb(options => options.AccessToken = token);

var tmdb = app.Services.GetRequiredService<TmdbClient>();
var page = await tmdb.SearchMoviesAsync("Dracula", year: 1931);
var movie = await tmdb.GetMovieAsync(page.Results[0].Id);      // with its IMDb id
var found = await tmdb.FindAsync("tt0021814", "imdb_id");

// One request for the details, the credits and the US certification:
var full = await tmdb.GetMovieAsync(138, TmdbMovieExtras.Credits | TmdbMovieExtras.ReleaseDates);
var director = full!.Credits!.Crew.First(c => c.Job == "Director").Name;
var rating = full.ReleaseDates!.CertificationFor("US");            // NR
var season = await tmdb.GetSeasonAsync(1396, season: 5);         // with its 16 episodes

var images = (await tmdb.GetConfigurationAsync()).Images;          // keep it: it changes rarely
var poster = images.ImageUrl(movie!.PosterPath!, "w500");          // https://image.tmdb.org/t/p/w500/...
```

```json
{ "Tmdb": { "AccessToken": "", "Language": "es-MX" } }
```

Keep the token out of files in a repository: user secrets, environment variables (`Tmdb__AccessToken`) or a secret
store. The options are validated when the host starts.

## Discovery and complete query options

```csharp
var page = await tmdb.DiscoverMoviesAsync(new TmdbDiscoverMoviesQuery
{
    WithGenres = "18|35", // comma means AND; pipe means OR, where supported by TMDB
    PrimaryReleaseYear = 2026,
    SortBy = "vote_average.desc",
    VoteCountGte = 100,
    Page = 1,
});
var person = await tmdb.GetPersonAsync(287);
var providers = await tmdb.GetMovieWatchProvidersAsync(138);
var videos = await tmdb.GetMovieVideosAsync(138);
var detailed = await tmdb.GetMovieWithOptionsAsync(138, new TmdbDetailsQuery
{
    AppendToResponse = "videos,recommendations,images",
    IncludeImageLanguage = "es,en,null",
    Language = "es-MX",
});
```

Typed query records expose the documented filters. Methods ending in `WithOptionsAsync` extend an existing
convenience operation without changing its signatures or defaults. `Language` overrides the configured
language; `UseDefaultLanguage = false` omits that default for one request. Page-based operations return
`TmdbPage<T>`; request each next page explicitly, up to TMDB's page limit of 500. Unknown response fields are
retained in `AdditionalData`; dynamic country keys remain dictionaries.

## Change feeds

```csharp
var changed = await tmdb.GetMovieChangeListAsync(new TmdbChangesQuery
{
    StartDate = new DateOnly(2026, 12, 1),
    EndDate = new DateOnly(2026, 12, 2),
    Page = 1,
});
foreach (var item in changed.Results)
{
    // Inspect the change history, or fetch the latest catalog details to refresh your cache.
    var history = await tmdb.GetMovieChangesAsync(item.Id!.Value);
}
```

Equivalent change lists exist for TV and people. Individual histories also cover seasons and episodes.
When both dates are provided, ranges must be ordered and span at most 14 days. Change feeds are paginated;
the caller owns polling, cache updates and progress tracking. Reading a feed does not modify TMDB data.

## Resilience

`AddTmdb` gives the client's `HttpClient` (named `TmdbClient.HttpClientName`) the standard resilience
pipeline of `Microsoft.Extensions.Http.Resilience`, with its defaults: a total timeout of 30 s, up to 3 retries with
exponential backoff and jitter for 408, 429, 5xx and network errors (honoring `Retry-After`), a circuit breaker and a
timeout of 10 s per attempt.

These pipeline timeouts cover receiving the response headers. Reading each body has its own
`TmdbOptions.ResponseBodyTimeout` (30 s by default). A body deadline or caller cancellation throws
`OperationCanceledException`; partially read responses are not retried. Base addresses must be absolute HTTP(S)
URLs without a query or fragment; a missing trailing slash is added when building requests. Invalid addresses and
nonpositive or unsupported body deadlines fail options validation at startup.

Change it through the named options `<HttpClientName>-standard`:

```csharp
builder.Services.AddTmdb(builder.Configuration, "Tmdb");
builder.Services.Configure<HttpStandardResilienceOptions>(TmdbClient.HttpClientName + "-standard", options =>
{
    options.Retry.MaxRetryAttempts = 5;
    options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(1);
});
```

To replace the Pons pipeline, opt out during registration and then configure the named client:

```csharp
builder.Services.AddTmdb(builder.Configuration, "Tmdb", registration =>
{
    registration.UseStandardResilience = false;
});
builder.Services.AddHttpClient(TmdbClient.HttpClientName)
    .AddResilienceHandler("custom", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(20)));
```

This supported path does not require the experimental removal API. Application-owned policies remain
responsible for retry and hedging safety. See [resilience registration](../resilience-registration.md).

## Attribution

This product uses the TMDB API but is not endorsed or certified by TMDB. Applications that use this package must
follow the [TMDB API terms of use](https://www.themoviedb.org/api-terms-of-use), including this attribution.


## Architecture

This package depends on the BCL-only Pons.Http foundation. Register it as usual and resolve
ITmdbClient for consumer mocks or TmdbClient for the concrete implementation. Both expose
the existing provider operations. The interface uses the same lifetime as the concrete client.



## Related documentation

- [API contract and coverage](../tmdb-api.md)
- [Resilience configuration](../resilience-registration.md)
- [Logging and tracing](../observability.md)
- [Local client metadata](../local-about.md)
