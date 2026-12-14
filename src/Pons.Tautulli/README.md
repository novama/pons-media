# Pons.Tautulli

[![NuGet](https://img.shields.io/nuget/v/Pons.Tautulli?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Tautulli)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Read-only Tautulli API v2 client for .NET 10, composed with the BCL-only Pons.Http foundation.
Contract target: **Tautulli v2.19.2**. Header authentication requires **v2.18.0 or later**.
All nine supported read commands passed sampled live checks on Tautulli v2.19.1 on 2026-12-10.
The v2.19.2 reference baseline itself has not been live-tested; scope and limits are recorded in docs/tautulli-api.md.

Register through `AddTautulli(configuration, TautulliOptions.SectionName)`, or the `Action<TautulliOptions>`
overload. Resolve `ITautulliClient` (for application abstractions/mocks) or `TautulliClient`.
Required options are BaseAddress and ApiKey. BaseAddress is the Tautulli root, including any reverse-proxy
prefix, without /api/v2. Supply ApiKey through user secrets or environment configuration.
ResponseBodyTimeout defaults to 30 seconds. Settings are validated at host startup and during direct construction.

```csharp
using Pons.Tautulli;

services.AddTautulli(configuration, TautulliOptions.SectionName);
var client = serviceProvider.GetRequiredService<ITautulliClient>();
var activity = await client.GetActivityAsync(cancellationToken);
var history = await client.GetHistoryAsync(
    new TautulliHistoryQuery { Start = 0, Length = 25, UserId = "42" }, cancellationToken);
```

Supported operations:

| Method | Tautulli command | Purpose |
| --- | --- | --- |
| GetServerInfoAsync | get_tautulli_info | Version and environment |
| GetActivityAsync | get_activity | Current sessions and stream counts |
| GetHistoryAsync | get_history | Filtered playback history and totals |
| GetLibrariesAsync | get_libraries | Plex libraries |
| GetUsersAsync | get_users | Plex users and shared library identifiers |
| GetRecentlyAddedAsync | get_recently_added | A bounded page of recently added media |
| GetMetadataAsync | get_metadata | Metadata for a Plex rating key |
| GetLibraryWatchTimeStatsAsync | get_library_watch_time_stats | Library watch time and play counts |
| GetUserWatchTimeStatsAsync | get_user_watch_time_stats | User watch time and play counts |

History uses an immutable TautulliHistoryQuery: Start is zero-based, Length defaults to 50 and must be
positive. UserId, SectionId, RatingKey, Search and MediaType filter the page. IncludeActivity defaults
to false; Grouping can override the server setting. Results are ordered by date descending.
Fetch subsequent pages explicitly using RecordsFiltered and the number of returned Data entries.
Recently added paging uses start/count with the same bounded default of 50. Watch-time days may be
null (server default periods), zero (all time) or positive (lookback). TotalTimeSeconds is in seconds;
media duration and playback offset properties explicitly use milliseconds.

Only named read commands are exposed. Tautulli also has mutating commands that accept GET, so this client
has no generic command endpoint, restart, refresh, deletion, backup, export or notification operations.
Read operations may populate server caches; they do not request management changes.

Authentication uses X-Api-Key exclusively; keys never enter query strings. HTTP loggers are removed.
Exceptions deliberately exclude raw provider messages, response bodies and query values.
All HTTP failures (including 404), non-success API envelopes and malformed/missing JSON data throw
TautulliException. StatusCode is available for HTTP/API envelope errors. Network failures retain
HttpRequestException; body deadlines and caller cancellation retain OperationCanceledException.
A missing metadata item is an API error, not a null result.

IHttpClientFactory supplies the standard resilience pipeline. Only read commands are sent, and partial body
reads are never retried. Clients support concurrent reads and capture options at construction.
Callers retain ownership of supplied HttpClient instances. No other provider package is referenced.

JSON uses source generation. Models expose selected fields and ignore unknown fields. List properties are
empty when omitted or null. Identifiers are strings even when the server emits integer IDs; JSON integers
in string fields are converted using invariant formatting. Numeric fields accept JSON numbers or quoted
numbers; empty optional integer values become null. WatchedStatus preserves fractional progress between zero and one.
Nullable flags accept true/false or 0/1 and their string forms; unknown flag values are rejected.
Status/media-type strings preserve future values.

[Official API documentation](https://docs.tautulli.com/api-reference) ·
[Pinned command implementation](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/webserve.py)

Default transient retries apply to exposed read commands. Unsafe HTTP methods are not automatically
retried; upstream mutating GET commands are not exposed by this client.

## Local About metadata

Read `TautulliClientInfo.About` without configuring a client or making a network request:

```csharp
var about = TautulliClientInfo.About;
Console.WriteLine($"{about.PackageId} {about.PackageVersion}: {about.ApiVersion}");
```

The immutable value describes library scope, capability groups and reference versions/dates. It does not
report connected-server status or full live-test coverage. See [local About metadata](../../docs/local-about.md)
for all fields and the shared source of truth used by the API notes.

## Logging and tracing

Operation completions are Debug-only under `Pons.Tautulli.TautulliClient`, using stable event
`OperationCompleted` (7001; reserved range 7000–7999). ActivitySource `Pons.Tautulli`
provides optional logical-operation spans. No logging provider, exporter or sampling policy is configured
by the library. Neither signal includes request values or exception objects.

See [logging and operation tracing](../../docs/observability.md) for configuration examples, outcome codes,
privacy boundaries and retry policy. Normal Information-level logging remains quiet for Pons operations.

## Resilience

Standard resilience stays enabled by default. Both registration styles accept an immediate
`Action<TautulliRegistrationOptions>` callback to opt out:

```csharp
builder.Services.AddTautulli(builder.Configuration, "Tautulli", registration =>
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
`Configure<TautulliOptions>` for additional connection configuration. See the shared resilience guide above.
