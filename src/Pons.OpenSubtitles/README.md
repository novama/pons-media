# Pons.OpenSubtitles

[![NuGet](https://img.shields.io/nuget/v/Pons.OpenSubtitles?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.OpenSubtitles)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

A client for the [OpenSubtitles.com](https://www.opensubtitles.com/) REST API: subtitle and feature search,
discovery, download conversion, account quotas, languages/formats, filename parsing and explicit AI operations.

See the [API notes](../../docs/opensubtitles-api.md) for reference versions, endpoint coverage,
contract limitations and the scope of offline versus live verification.

- Logs in when an account is set, and follows the server the login returns (VIP accounts get their own server).
  AI operations stay on the configured server, which is the only one that serves them.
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
- All documented search controls, discovery lists, output formats and download conversion settings.
- Lazy subtitle enumeration with cancellation and a page limit; AI jobs are submitted and polled explicitly.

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

## Discovery, search and conversion

```csharp
var popular = await client.GetPopularFeaturesAsync(new SubtitleDiscoveryQuery { Language = "en", Type = "movie" });
var latest = await client.GetLatestSubtitlesAsync();
var mostDownloaded = await client.GetMostDownloadedSubtitlesAsync();
var formats = await client.GetFormatsAsync();
var titles = await client.SearchFeaturesAsync(new FeatureSearch
{
    Query = "Dracula", QueryMatch = "exact", FullSearch = true,
});
await foreach (var subtitle in client.EnumerateSubtitlesAsync(new SubtitleSearch
{
    Languages = ["en"], FeatureId = 530075, OrderBy = "download_count", OrderDirection = "desc",
}, maxPages: 10, cancellationToken: cancellationToken))
{
    Console.WriteLine(subtitle.Attributes.Release);
}
var converted = await client.GetDownloadWithOptionsAsync(fileId, new SubtitleDownloadOptions
{
    SubFormat = "webvtt", FileName = "subtitle.vtt", InFps = 23.976, OutFps = 25, Timeshift = -1.5,
}, cancellationToken);
```

Use `Languages = []` for all languages. `UploaderId` lists a user's uploads without other search filters;
paging and sorting can still be used. `MovieHashMatchesOnly` requires a valid 16-character `MovieHash`.
Season zero is allowed for specials. Frame-rate conversion requires two finite positive frame rates.
`GetDownloadWithOptionsAsync` spends the same download quota as `GetDownloadAsync`.

Enumeration starts at `SubtitleSearch.Page`, requests only the next needed page and stops at an empty or
final page. It throws if more pages remain at `maxPages` (default 1000); it does not silently truncate.
Collection inputs are captured before enumeration starts. Results can shift as the server's catalog changes.

## AI operations

AI job and account operations require both configured account credentials. Provider catalogs can be read
without an account. Listing credit packages returns checkout links and does not make a purchase.

```csharp
var services = await client.GetTranslationServicesAsync(cancellationToken);
var credits = await client.GetAiCreditsAsync(cancellationToken);
var packages = await client.GetAiCreditPackagesAsync(cancellationToken);
// Choose a provider and language from the returned catalog before submitting a paid job.
var job = await client.TranslateAsync(new AiTranslationRequest
{
    Api = providerName,
    TranslateTo = "de",
    File = new AiFile { FileName = "example.srt", Content = subtitleBytes },
}, cancellationToken);
// Poll on the caller's schedule (the official reference suggests 3-5 seconds).
var status = await client.GetTranslationStatusAsync(job.CorrelationId!, usePost: true,
    cancellationToken: cancellationToken);
// Only after COMPLETED, use the media id and returned file name to retrieve the result:
byte[] output = await client.DownloadAiFileAsync(mediaFileId, resultFileName, cancellationToken);
```

`TranscribeAsync`, `DetectLanguageAsync`, `DetectAudioLanguageAsync` and `DetectSubtitleLanguageAsync`
also require credits. Submissions are single operations; no implicit polling or resubmission occurs.
`AiJob.Status` retains all provider states, including `ERROR` and `TIMEOUT`, with errors in `AiJob.Errors`.
HTTP failures throw `OpenSubtitlesException`; an AI account operation without credentials throws
`InvalidOperationException` before sending a request. Translation and transcription status methods support
both documented GET and POST variants using `usePost`. Result billing and language fields are typed;
quality/readability reports, task details and unspecified payment fields remain JSON. `AdditionalData`
preserves fields unknown to the current models and is mutable; do not mutate models during concurrent use.

Recent media, account identity, activities and payment history have dedicated read methods. The official
`/ai/download` request schema is absent: `StartAiDownloadAsync` accepts explicit `AiDownloadRequest.Fields`
and an optional file as a multipart form adapter, with no claim of a verified end-to-end workflow.
AI upload buffers are caller-owned, must remain unchanged until completion and are limited to 100,000,000
bytes. AI file responses have the same size cap and can be raw content or JSON; inspect the returned bytes.

## Configuration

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
timeout of 10 s per attempt. Retries are off for POST, including login, downloads, AI submissions and POST status calls;
every HTTP attempt, including a retry, observes the shared `MinRequestInterval` through an inner pacing handler.
Pacing uses elapsed time, so changing the system clock does not change the interval. The pacing handler stays
inside the retry handler when the resilience pipeline is replaced after registration.

These pipeline timeouts cover receiving the response headers. Reading each body, including a subtitle file, has
its own `OpenSubtitlesOptions.ResponseBodyTimeout` (30 s by default). A body deadline or caller cancellation
throws `OperationCanceledException`; partially read bodies are not retried. Subtitle files are limited to 10 MiB,
including responses with missing or inaccurate `Content-Length` headers.

Automatic redirects are disabled by default so the API key cannot follow a redirect to another host.
Redirect responses throw `OpenSubtitlesException`. A replacement primary handler should also disable redirects.
Login-selected VIP hosts are still supported. AI operations stay on the configured API host, because the VIP host
does not serve them. `DownloadAiFileAsync` sends authentication only to that host, with a path constructed from its
id and file name; it does not fetch arbitrary job-result URLs with credentials.
One 401-triggered reauthentication is still supported, including recreation of multipart bodies. A transient
POST failure is surfaced to the caller; resolve an uncertain job outcome before submitting a paid job again.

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

To replace the Pons pipeline, opt out during registration and then configure the named client:

```csharp
builder.Services.AddOpenSubtitles(builder.Configuration, "OpenSubtitles", registration =>
{
    registration.UseStandardResilience = false;
});
builder.Services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
    .AddResilienceHandler("custom", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(20)));
```

This supported path does not require the experimental removal API. Application-owned policies remain
responsible for retry and hedging safety. See [resilience registration](../../docs/resilience-registration.md).

This package is not affiliated with or endorsed by OpenSubtitles.


## Architecture

This package depends on the BCL-only Pons.Http foundation. Register it as usual and resolve
IOpenSubtitlesClient for consumer mocks or OpenSubtitlesClient for the concrete implementation. Both expose
the existing provider operations. The interface uses the same lifetime as the concrete client.

## Local About metadata

Read `OpenSubtitlesClientInfo.About` without configuring a client or making a network request:

```csharp
var about = OpenSubtitlesClientInfo.About;
Console.WriteLine($"{about.PackageId} {about.PackageVersion}: {about.ApiVersion}");
```

The immutable value describes library scope, capability groups and reference versions/dates. It does not
report connected-server status or full live-test coverage. See [local About metadata](../../docs/local-about.md)
for all fields and the shared source of truth used by the API notes.

## Logging and tracing

Operation completions are Debug-only under `Pons.OpenSubtitles.OpenSubtitlesClient`, using stable event
`OperationCompleted` (2001; reserved range 2000–2999). ActivitySource `Pons.OpenSubtitles`
provides optional logical-operation spans. No logging provider, exporter or sampling policy is configured
by the library. Neither signal includes request values or exception objects.

See [logging and operation tracing](../../docs/observability.md) for configuration examples, outcome codes,
privacy boundaries and retry policy. Normal Information-level logging remains quiet for Pons operations.

## Registration options

Standard resilience stays enabled by default. Both registration styles accept an immediate
`Action<OpenSubtitlesRegistrationOptions>` callback to opt out:

```csharp
builder.Services.AddOpenSubtitles(builder.Configuration, "OpenSubtitles", registration =>
{
    registration.UseStandardResilience = false;
});
```

The callback runs once during registration and its values are copied; connection settings remain deferred
and validated at startup. This skips only Pons's pipeline. Application handlers, caller/body deadlines,
authentication, pacing, compatibility fallback, pagination and operation diagnostics remain applicable.
See [resilience registration](../../docs/resilience-registration.md) for tuning, the connection-action
overload, application-owned replacement handlers and retry safety.

Register once per provider. Repeated calls with matching resilience settings reuse client infrastructure
and compose connection settings in order; conflicting settings throw during registration. Use
`Configure<OpenSubtitlesOptions>` for additional connection configuration. See the shared resilience guide above.
