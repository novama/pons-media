# Pons.Plex

[![NuGet](https://img.shields.io/nuget/v/Pons.Plex?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Plex)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

A small, resilient client for the [Plex Media Server API](https://developer.plex.tv/pms/):

- the identity and setup of the server;
- the library sections with their folders, and which section a path belongs to (`PlexLibrarySection.Contains`);
- a scan of a whole section or of one folder of it, and its cancellation;
- the items of a section page by page, an item with its external ids, people and files, and a metadata refresh;
- search across every section or one.

How it works:

- Built on `IHttpClientFactory` with the standard resilience pipeline of `Microsoft.Extensions.Http.Resilience`
  (Polly): transient reads retry with backoff on 429, 5xx and timeouts; circuit breaking and attempt/total timeouts
  still apply. Mutations are not automatically retried. A section scan falls back from POST to GET only after
  HTTP 405; this legacy GET submits work and is explicitly non-retryable in the default pipeline.
- Asks for JSON, sends the token and the client identification headers (`X-Plex-Client-Identifier`,
  `X-Plex-Product`, `X-Plex-Version`) with every request.
- `System.Text.Json` source generation: no reflection over the models.
- An item that does not exist is `null`; any other error throws `PlexException`, never with the token.

It covers what is listed above, not the whole API (no plex.tv sign-in, playback, transcoding, playlists, collections
or users).

## Use

```csharp
builder.Services.AddPlex(builder.Configuration, "Plex");

var plex = app.Services.GetRequiredService<PlexClient>();
var identity = await plex.GetIdentityAsync();                       // version and machine id

var sections = await plex.GetLibrarySectionsAsync();
var folder = "/data/movies/Dracula (1931)";
var movies = sections.First(s => s.Contains(folder));
await plex.RefreshSectionAsync(movies.Id, folder);                 // scans only that folder

var page = await plex.GetSectionItemsAsync(movies.Id, start: 0, size: 50);
var item = await plex.GetMetadataAsync(page.Items[0].RatingKey);
var imdb = item!.ExternalId("imdb");                                // tt0021814
var hubs = await plex.SearchAsync("dracula");
```

```json
{
  "Plex": {
    "BaseAddress": "http://192.168.1.10:32400/",
    "Token": "",
    "ClientIdentifier": "a GUID generated once for this installation",
    "Product": "MyApp",
    "Version": "1.0.0"
  }
}
```

The token is the `X-Plex-Token` of an account with access to the server; calls that change the server, such as a
scan, need the owner's or an administrator's. Plex explains how to find it in
[Finding an authentication token](https://support.plex.tv/articles/204059436-finding-an-authentication-token-x-plex-token/).
Keep it out of files in a repository: user secrets, environment variables (`Plex__Token`) or a secret store. The
options are validated when the host starts.

`RefreshSectionAsync` uses `POST`, as the published API document says (Plex Media Server 1.43 accepts it); a server
that answers 405 to it is asked again with `GET`, as older servers expect.

`PlexLibrarySection.Contains(path)` treats both separators alike and ignores letter case. For a case-sensitive
server, use `Contains(path, caseSensitive: true)`. The comparison follows the server's paths, independently of the
operating system running your application. Root library folders such as `/` and `C:\` are supported.

Search results group items by kind. Besides movies, shows and episodes they can hold tags, such as actors and
collections: such an item has `Type` `tag`, its name in `Title`, and in `Key` the path that lists the items that
carry it.

## Resilience

`AddPlex` gives the client's `HttpClient` (named `PlexClient.HttpClientName`) the standard resilience pipeline of
`Microsoft.Extensions.Http.Resilience`, with its defaults: a total timeout of 30 s, up to 3 retries with exponential
backoff and jitter for 408, 429, 5xx and network errors (honoring `Retry-After`), a circuit breaker and a timeout of
10 s per attempt.

These pipeline timeouts cover receiving the response headers. Reading each body has its own
`PlexOptions.ResponseBodyTimeout` (30 s by default). A body deadline or caller cancellation throws
`OperationCanceledException`; partially read responses are not retried. Base addresses must be absolute HTTP(S)
URLs without a query or fragment. Invalid addresses and nonpositive or unsupported body deadlines fail options
validation at startup.

Change it through the named options `<HttpClientName>-standard`:

```csharp
builder.Services.AddPlex(builder.Configuration, "Plex");
builder.Services.Configure<HttpStandardResilienceOptions>(PlexClient.HttpClientName + "-standard", options =>
{
    options.Retry.MaxRetryAttempts = 5;
    options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(1);
});
```

To replace the Pons pipeline, opt out during registration and then configure the named client:

```csharp
builder.Services.AddPlex(builder.Configuration, "Plex", registration =>
{
    registration.UseStandardResilience = false;
});
builder.Services.AddHttpClient(PlexClient.HttpClientName)
    .AddResilienceHandler("custom", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(20)));
```

This supported path does not require the experimental removal API. Application-owned policies remain
responsible for retry and hedging safety. See [resilience registration](../../docs/resilience-registration.md).

This package is not affiliated with or endorsed by Plex.


## Architecture

This package depends on the BCL-only Pons.Http foundation. Register it as usual and resolve
IPlexClient for consumer mocks or PlexClient for the concrete implementation. Both expose
the existing provider operations. The interface uses the same lifetime as the concrete client.

## Local About metadata

Read `PlexClientInfo.About` without configuring a client or making a network request:

```csharp
var about = PlexClientInfo.About;
Console.WriteLine($"{about.PackageId} {about.PackageVersion}: {about.ApiVersion}");
```

The immutable value describes library scope, capability groups and reference versions/dates. It does not
report connected-server status or full live-test coverage. See [local About metadata](../../docs/local-about.md)
for all fields and the shared source of truth used by the API notes.

## Logging and tracing

Operation completions are Debug-only under `Pons.Plex.PlexClient`, using stable event
`OperationCompleted` (3001; reserved range 3000–3999). ActivitySource `Pons.Plex`
provides optional logical-operation spans. No logging provider, exporter or sampling policy is configured
by the library. Neither signal includes request values or exception objects.

See [logging and operation tracing](../../docs/observability.md) for configuration examples, outcome codes,
privacy boundaries and retry policy. Normal Information-level logging remains quiet for Pons operations.

## Registration options

Standard resilience stays enabled by default. Both registration styles accept an immediate
`Action<PlexRegistrationOptions>` callback to opt out:

```csharp
builder.Services.AddPlex(builder.Configuration, "Plex", registration =>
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
`Configure<PlexOptions>` for additional connection configuration. See the shared resilience guide above.
