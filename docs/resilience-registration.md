# Resilience registration

All provider clients add the standard HTTP resilience pipeline by default. Applications can tune that
pipeline or opt out of Pons adding it, without using an experimental removal API. `Pons.Http` is unchanged
and remains BCL-only; provider packages own this registration behavior.

## Keep or tune the default

Existing overloads keep their behavior:

```csharp
using Pons.Radarr;

builder.Services.AddRadarr(builder.Configuration, "Radarr");
```

The default includes transient read retries, circuit breaking, rate limiting, and attempt/total request
timeouts. It excludes automatic retries for unsafe HTTP methods. Plex additionally excludes its mutating
legacy scan GET fallback. Body reading has a separate client deadline, and failures after partial body
reads are not replayed by the client. See [operation diagnostics and retry policy](observability.md).

Use named standard options to tune timing or retry limits without replacing the safety predicate:

```csharp
using Microsoft.Extensions.Http.Resilience;

builder.Services.Configure<HttpStandardResilienceOptions>(RadarrClient.HttpClientName + "-standard", options =>
{
    options.Retry.MaxRetryAttempts = 1;
    options.Retry.Delay = TimeSpan.FromMilliseconds(200);
    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(8);
    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(20);
});
```

These settings target the named standard pipeline, when present. Replacing `ShouldHandle` or adding
another policy makes its retry safety application-owned.

## Opt out at registration time

Each provider has its own public sealed registration-options type:

| Package | Registration type |
| --- | --- |
| Pons.Tmdb | TmdbRegistrationOptions |
| Pons.Plex | PlexRegistrationOptions |
| Pons.OpenSubtitles | OpenSubtitlesRegistrationOptions |
| Pons.Radarr | RadarrRegistrationOptions |
| Pons.Sonarr | SonarrRegistrationOptions |
| Pons.Bazarr | BazarrRegistrationOptions |
| Pons.Tautulli | TautulliRegistrationOptions |
| Pons.Seerr | SeerrRegistrationOptions |
| Pons.Omdb | OmdbRegistrationOptions |

Every type exposes `UseStandardResilience`, defaulting to `true`. Both registration styles accept a
separate callback, named `configureRegistration`:

```csharp
builder.Services.AddRadarr(builder.Configuration, "Radarr", registration =>
{
    registration.UseStandardResilience = false;
});
```

Or configure connection settings in code:

```csharp
builder.Services.AddRadarr(connection =>
{
    connection.BaseAddress = serverAddress;
    connection.ApiKey = apiKey;
}, registration =>
{
    registration.UseStandardResilience = false;
});
```

The registration callback runs **once, immediately**, before Pons adds services. Its values are copied
and consumed while building the HTTP registration. Retaining the object and changing it later does not
change the registered pipeline. The object is not bound through `IOptions` or configuration reload.
Connection-options binding/configuration retains its existing deferred execution and startup validation.
No service provider is built during registration. A throwing registration callback propagates before
Pons modifies the service collection; mutations performed by application callback code are application-owned.

With no application-installed resilience, opting out skips the Pons standard handler and its retries,
circuit breaker, rate limiter and attempt/total timeouts. It does not guarantee one HTTP request per
public SDK call: authentication, compatibility fallback, preflight reads and pagination can make
several requests intentionally.

The following remain in effect:

- Application-installed named or application-wide handlers/pipelines, including host/Aspire defaults.
- Caller cancellation, the client's response-body deadline and applicable `HttpClient.Timeout` settings.
- Connection validation, authentication, OpenSubtitles token renewal and request pacing.
- Plex's explicit POST → HTTP 405 → GET scan fallback and lazy pagination.
- Safe Pons operation logging and tracing; HTTP factory loggers remain removed.

## Register once; compose connection settings separately

Prefer one `AddX` call per provider in each service collection. Repeated calls with matching
`UseStandardResilience` values reuse the existing client infrastructure and handlers; their connection
configuration callbacks still compose in registration order. This applies to both registration styles,
including a mixture of configuration sections and connection callbacks. Each registration-options
callback still runs immediately, once per `AddX` call. Existing overloads select `true`.

Conflicting values throw `InvalidOperationException` during registration, before Pons changes the service
collection. For example, a default Radarr registration followed by an opt-out reports:

```text
HttpClient 'Pons.Radarr' was already registered by Pons with UseStandardResilience=True. Register it once, or use matching registration options. Use Configure<TOptions> to adjust connection settings.
```

The opposite ordering also throws. No later call removes or overrides an earlier resilience choice.
The guard is local to each service collection and does not remove or deduplicate application-owned
handlers. Configure additional connection values explicitly through the usual options pattern:

```csharp
builder.Services.Configure<RadarrOptions>(connection =>
{
    connection.ResponseBodyTimeout = TimeSpan.FromSeconds(15);
});
```

## Add an application-owned handler or pipeline

Opt out first, then configure the existing named client. For example, using the application's own
`DelegatingHandler` implementation:

```csharp
builder.Services.AddRadarr(builder.Configuration, "Radarr", registration =>
{
    registration.UseStandardResilience = false;
});
builder.Services.AddTransient<ApplicationResilienceHandler>();
builder.Services.AddHttpClient(RadarrClient.HttpClientName)
    .AddHttpMessageHandler<ApplicationResilienceHandler>();
```

An application can instead use the stable `AddResilienceHandler` builder API to install its own pipeline.
Avoid accidentally stacking retries with queue redelivery, outer policies or host defaults. Disabling Pons
does not remove those policies. Applications own their retry, hedging and timeout decisions: GET alone
is not proof of read-only behavior, particularly for Plex's legacy scan fallback. Do not replay or hedge
mutations after uncertain outcomes. OpenSubtitles keeps its pacing handler inside appended application
handlers so each retry attempt is paced.

For shorter latency on ambiguous Seerr catalog 500s, an application can choose fewer retries, opt out
of Pons resilience, or supply a suitable caller deadline. None of those choices turns a generic 500 into
proof of not-found. No body-based classification or catalog-specific retry override is added by Pons.

## Experimental removal API

The pinned `Microsoft.Extensions.Http.Resilience` 10.11.1 marks `RemoveAllResilienceHandlers()` experimental
with diagnostic `EXTEXP0001`. Use the supported Pons registration opt-out instead of relying on that
removal API or suppressing its diagnostic to replace a Pons-owned pipeline. This opt-out does not remove
application-owned handlers; applications manage those through their own registration design.

## References

- [Standard HTTP resilience and named pipelines](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
- [RemoveAllResilienceHandlers API and experimental annotation](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.resiliencehttpclientbuilderextensions.removeallresiliencehandlers)
