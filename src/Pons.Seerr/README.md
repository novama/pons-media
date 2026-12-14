# Pons.Seerr

[![NuGet](https://img.shields.io/nuget/v/Pons.Seerr?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Seerr)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Seerr catalog, availability, request and background-job management client using source-generated JSON and factory-managed HTTP resilience.

See the [API notes](https://github.com/novama/pons-media/blob/main/docs/seerr-api.md) for the reference baseline,
supported operations, identifiers, request side effects and compatibility limits.

## Installation and registration

```shell
dotnet add package Pons.Seerr
```

It depends on Pons.Http and never on other provider packages.

```csharp
services.AddSeerr(configuration, "Seerr");
// Or configure directly using a key supplied by your application's secret store:
services.AddSeerr(options =>
{
    options.BaseAddress = new Uri("http://localhost:5055");
    options.ApiKey = seerrApiKey;
});
```

Choose one registration form. Resolve `ISeerrClient` or `SeerrClient` from dependency injection. Options
are validated at startup; clients support concurrent calls and capture settings at construction.
BaseAddress is your server root, including a reverse-proxy prefix if needed, without `/api/v1`.
Environment configuration can supply `Seerr__BaseAddress` and `Seerr__ApiKey`. The API key grants
administrator access: keep it in your application's secret store, not client-side code or source control.
No server address, key or caller identity is provided by default.

## Discovery and status

```csharp
var status = await client.GetSystemStatusAsync(checkUpdateAvailable: false, cancellationToken);
var results = await client.SearchAsync("Example", cancellationToken: cancellationToken);
var movie = await client.GetMovieAsync(550, cancellationToken: cancellationToken);
var requests = await client.GetRequestsAsync(new SeerrRequestQuery
{
    Filter = "pending", Take = 20, Skip = 0,
}, cancellationToken);
var quotas = await client.GetUserQuotaAsync(userId, cancellationToken);
var servers = await client.GetRadarrServersAsync(cancellationToken);
```

Other reads include movie/TV discovery, trending, TV/season details, request counts, media availability,
users and Sonarr service selections. Service-detail reads expose profiles, root folders and tags without
calling full application-settings endpoints. Service IDs may be zero; media/request/user IDs must be positive.
Catalog identifiers refer to TMDb, while media availability and request records have separate Seerr IDs.

Catalog results use Page/TotalPages/TotalResults. Request/media/user reads use Take/Skip and PageInfo.
Default pages are 1 for catalogs and Take 20 / Skip 0 for offset lists. Each call fetches one page;
there is no background polling or automatic enumeration. Discovery currently exposes page and language,
not every upstream discovery filter. Missing/null lists are empty; additional fields are retained.

## Explicit request creation and management

```csharp
var request = await client.CreateRequestAsync(new SeerrCreateRequest
{
    MediaType = "tv",
    MediaId = 1396, // TMDb TV identifier
    Seasons = SeerrSeasonSelection.FromSeasons([1, 2]),
    // Or Seasons = SeerrSeasonSelection.All
}, cancellationToken);
```

Creation follows server approval rules and may immediately dispatch a download. Movie creation uses
MediaType `movie` and omits Seasons. TV creation requires explicit season numbers or All; season zero
selects specials. ServerId, ProfileId, RootFolder, LanguageProfileId, UserId and Is4k are optional and
retain server defaults when omitted. Creation also supports TvdbId and the permission-controlled IgnoreQuota.

`UpdateRequestAsync` edits a pending request. TV updates require explicit season numbers rather than
All. `ApproveRequestAsync`, `DeclineRequestAsync`, `RetryRequestAsync` and `DeleteRequestAsync` are
separate explicit operations. Approval and retry can trigger downloads/notifications. Delete removes a
request; it does not directly delete media files. The server enforces quotas, permissions and transitions.
No live mutation is performed by tests or by registration.

## Errors and resilience

Single-resource GET reads return null for HTTP 404. Other reads and all mutations throw SeerrException
with StatusCode on HTTP failures; raw bodies and credentials are excluded from messages. Seerr answers
HTTP 500, not 404, when TMDb does not know a movie, series or season ID, and also when TMDb cannot be
reached: GetMovieAsync, GetTvAsync and GetSeasonAsync then throw SeerrException with StatusCode 500
instead of returning null. Malformed or
missing JSON throws SeerrException. Delete accepts a successful empty response. Network and cancellation
exceptions retain their .NET types.

The default factory pipeline retries transient GET failures, with retries disabled for POST, PUT and
DELETE. It disables redirects and HTTP request logging. A replacement pipeline or handler must preserve
these policies if required by your application. JSON response bodies have a separate configurable
ResponseBodyTimeout (default 30 seconds). Partial bodies are not retried.

Cancellation or an HTTP failure after sending a mutation does not establish that the server rolled it
back. Inspect request state before deciding to repeat an uncertain action. Returned user data and
AdditionalData may be private; do not log responses indiscriminately.

The client targets Seerr's pinned API contract. Live checks cover the status/catalog/request/media/user/service
reads described in the API notes; mutations and background-job operations remain contract-tested.
This package is not affiliated with Seerr.

## Background-job status and explicit actions

`GetJobsAsync` returns recurring jobs with opaque Id, Name, Type, Interval, CronSchedule, nullable
NextExecutionTime and nullable Running. Raw strings preserve provider changes; omitted/null running
state remains unknown. No automatic polling or job-schedule editing is implemented.

```csharp
var jobs = await client.GetJobsAsync(cancellationToken);
// Explicit mutation examples; select an intended job from the returned IDs:
var invoked = await client.RunJobAsync(jobId, cancellationToken);
var cancellationReply = await client.CancelJobAsync(jobId, cancellationToken);
```

Running a job can initiate scans, synchronization or other server work. Run replies are immediate
snapshots, not completion. The pinned server may return success for cancel even when no cancellation
handler exists, and may report Running=false when there is no running observer. Neither is proof of
global idleness, stopped work or rollback. Both POST actions are explicit and never automatically retried
by the default pipeline. Inspect state before repeating an uncertain action. These job operations are
contract-tested and have not been exercised against a live Seerr server.

## Local About metadata

Read `SeerrClientInfo.About` without configuring a client or making a network request:

```csharp
var about = SeerrClientInfo.About;
Console.WriteLine($"{about.PackageId} {about.PackageVersion}: {about.ApiVersion}");
```

The immutable value describes library scope, capability groups and reference versions/dates. It does not
report connected-server status or full live-test coverage. See [local About metadata](../../docs/local-about.md)
for all fields and the shared source of truth used by the API notes.

## Logging and tracing

Operation completions are Debug-only under `Pons.Seerr.SeerrClient`, using stable event
`OperationCompleted` (8001; reserved range 8000–8999). ActivitySource `Pons.Seerr`
provides optional logical-operation spans. No logging provider, exporter or sampling policy is configured
by the library. Neither signal includes request values or exception objects.

See [logging and operation tracing](../../docs/observability.md) for configuration examples, outcome codes,
privacy boundaries and retry policy. Normal Information-level logging remains quiet for Pons operations.

## Resilience

Standard resilience stays enabled by default. Both registration styles accept an immediate
`Action<SeerrRegistrationOptions>` callback to opt out:

```csharp
builder.Services.AddSeerr(builder.Configuration, "Seerr", registration =>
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
`Configure<SeerrOptions>` for additional connection configuration. See the shared resilience guide above.
