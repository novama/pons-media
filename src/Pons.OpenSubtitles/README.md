# Pons.OpenSubtitles

[![NuGet](https://img.shields.io/nuget/v/Pons.OpenSubtitles?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.OpenSubtitles)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

A client for the [OpenSubtitles.com](https://www.opensubtitles.com/) REST API: search subtitles and download them,
find movies and series with their subtitle counts, check the account's quota, list the languages and
read what a video file name tells (guessit).

- Logs in when an account is set, and follows the server the login returns (VIP accounts get their own server).
  Logs in again once when the session expires.
- Download quota as data: every download link tells how many are left, and `OpenSubtitlesException` says when the
  quota is used up (`QuotaExceeded`) and when it resets (`QuotaResetsAt`), or that the login was refused
  (`LoginRefused`).
- Paces its requests (the API allows about 5 per second) and sends query parameters sorted and lowercased, as the
  API requires.
- `MovieHash.Compute` gives the OpenSubtitles hash of a video, to find subtitles made for that very file.
- Built on `IHttpClientFactory` with the standard resilience pipeline of `Microsoft.Extensions.Http.Resilience`
  (Polly), with retries for safe requests only: a login or a download is never sent twice.
- `System.Text.Json` source generation: no reflection over the models.

## Use

You need an API key: create a consumer in your profile on opensubtitles.com. Each application sends its own
`User-Agent` (`<app name> v<version>`), which is required.

```csharp
builder.Services.AddOpenSubtitles(builder.Configuration, "OpenSubtitles");

var client = app.Services.GetRequiredService<OpenSubtitlesClient>();
var page = await client.SearchAsync(new SubtitleSearch
{
    Languages = ["es", "en"],
    TmdbId = 138,
    MovieHash = MovieHash.Compute("Dracula (1931).mp4"),
});
var file = page.Data[0].Attributes.Files[0];
var link = await client.GetDownloadAsync(file.FileId);           // counts against the quota
byte[] srt = await client.DownloadFileAsync(link);
Console.WriteLine($"{link.Remaining} downloads left");

var quota = await client.GetUserInfoAsync();                      // no download spent
var languages = await client.GetLanguagesAsync();                 // the codes SubtitleSearch takes
var titles = await client.SearchFeaturesAsync(new FeatureSearch { Query = "Dracula", Year = 1931 });
var guess = await client.GuessFileNameAsync("Breaking.Bad.S05E14.720p.HDTV.x264-EVOLVE.mkv");   // S5, E14, 720p
await client.LogoutAsync();                                       // a later request logs in again
```

```json
{ "OpenSubtitles": { "ApiKey": "", "UserAgent": "MyApp v1.0", "Username": "", "Password": "" } }
```

Without `Username` and `Password`, downloads count against the API key's quota; with them, against the account's
(1000 a day for a VIP account). Keep the key and the password out of files in a repository: user secrets,
environment variables (`OpenSubtitles__ApiKey`) or a secret store. The options are validated when the host starts.

## Resilience

`AddOpenSubtitles` gives the client's `HttpClient` (named `OpenSubtitlesClient.HttpClientName`) the standard resilience
pipeline of `Microsoft.Extensions.Http.Resilience`, with its defaults: a total timeout of 30 s, up to 3 retries with
exponential backoff and jitter for 408, 429, 5xx and network errors (honoring `Retry-After`), a circuit breaker and a
timeout of 10 s per attempt. Retries are off for POST (login and download), so a download is never counted twice;
every HTTP attempt, including a retry, observes the shared `MinRequestInterval` through an inner pacing handler.
Pacing uses elapsed time, so changing the system clock does not change the interval. The pacing handler stays
inside the retry handler when the resilience pipeline is replaced after registration.

These pipeline timeouts cover receiving the response headers. Reading each body, including a subtitle file, has
its own `OpenSubtitlesOptions.ResponseBodyTimeout` (30 s by default). A body deadline or caller cancellation
throws `OperationCanceledException`; partially read bodies are not retried. Subtitle files are limited to 10 MiB,
including responses with missing or inaccurate `Content-Length` headers.

Options validation rejects relative or non-HTTP(S) base addresses, queries or fragments on the base address,
malformed user agents, negative request intervals, and nonpositive or unsupported body deadlines. Request intervals
and body deadlines must fit the timer range (at most 4294967294 milliseconds). Supply both `Username` and `Password`,
or leave both empty for anonymous access. Subtitle page numbers must be at least one.
If an existing configuration supplies only one credential, add the other or remove both before upgrading.

Change it through the named options `<HttpClientName>-standard`:

```csharp
builder.Services.AddOpenSubtitles(builder.Configuration, "OpenSubtitles");
builder.Services.Configure<HttpStandardResilienceOptions>(OpenSubtitlesClient.HttpClientName + "-standard", options =>
{
    options.Retry.MaxRetryAttempts = 5;
    options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(1);
});
```

Or replace it with a pipeline of your own (`RemoveAllResilienceHandlers` is still marked experimental, EXTEXP0001):

```csharp
builder.Services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
    .RemoveAllResilienceHandlers()
    .AddResilienceHandler("custom", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(20)));
```

This package is not affiliated with or endorsed by OpenSubtitles.


## Architecture

This package depends on the BCL-only Pons.Http foundation. Register it as usual and resolve
IOpenSubtitlesClient for consumer mocks or OpenSubtitlesClient for the concrete implementation. Both expose
the existing provider operations. The interface uses the same lifetime as the concrete client.
