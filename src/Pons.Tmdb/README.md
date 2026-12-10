# Pons.Tmdb

[![NuGet](https://img.shields.io/nuget/v/Pons.Tmdb?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Tmdb)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

A small, resilient client for [The Movie Database (TMDB)](https://www.themoviedb.org/) API v3, for identifying
and describing movies and TV series:

- search movies and series by title, page by page, and find them by IMDb or TVDB id;
- movie, series, season and episode details: synopsis, dates, runtime, genres, collection, seasons, external ids;
- cast and crew, other titles by country, translations, and certifications by country (`PG-13`, `TV-MA`), on their
  own or brought with the details in the same request (`TmdbMovieExtras`, `TmdbTvExtras`);
- posters, backdrops and logos in every language, the genre lists, and the configuration that turns an image path
  into an address (`TmdbImageConfiguration.ImageUrl`).

How it works:

- Built on `IHttpClientFactory` with the standard resilience pipeline of `Microsoft.Extensions.Http.Resilience`
  (Polly): retries with backoff on 429, 5xx and timeouts, a circuit breaker, timeouts per attempt and in total.
- `System.Text.Json` source generation: no reflection over the models.
- Authenticated with the API Read Access Token (Bearer).
- A resource that does not exist is `null`; any other error throws `TmdbException` with TMDB's own message.

It covers what is listed above, not the whole API (no people, videos, reviews, discover, trending,
watch providers or accounts). For the whole API, see [TMDbLib](https://github.com/jellyfin/TMDbLib).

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

Or replace it with a pipeline of your own (`RemoveAllResilienceHandlers` is still marked experimental, EXTEXP0001):

```csharp
builder.Services.AddHttpClient(TmdbClient.HttpClientName)
    .RemoveAllResilienceHandlers()
    .AddResilienceHandler("custom", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(20)));
```

## Attribution

This product uses the TMDB API but is not endorsed or certified by TMDB. Applications that use this package must
follow the [TMDB API terms of use](https://www.themoviedb.org/api-terms-of-use), including this attribution.


## Architecture

This package depends on the BCL-only Pons.Http foundation. Register it as usual and resolve
ITmdbClient for consumer mocks or TmdbClient for the concrete implementation. Both expose
the existing provider operations. The interface uses the same lifetime as the concrete client.
