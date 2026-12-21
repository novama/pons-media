# Logging and operation tracing

Pons emits one Debug completion event per logical asynchronous operation. It adds no Information,
Warning or Error events, quota alerts, header/body dumps or per-attempt logs. Applications choose
logging providers and filters. At the usual Information threshold, Pons operation logging is quiet.
HTTP/resilience components retain their own independent telemetry and configuration. In particular,
Polly emits an Information event for successful HTTP attempts, even when no retry occurs. Wiring a
logging provider at Information can therefore produce per-attempt logs despite Pons itself being quiet.

## Enable diagnostic logging

Clients registered through `AddTmdb`, `AddPlex`, `AddOpenSubtitles`, `AddRadarr`, `AddSonarr`, `AddBazarr`,
`AddTautulli` or `AddSeerr` receive the application's logger. No provider or sink is configured by Pons.
For example, enable only Radarr operation logs in the application's logging configuration:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Pons.Radarr": "Debug",
      "Polly": "Warning"
    }
  }
}
```

The `Polly` filter is an application-wide choice for that logging category, not a filter installed by
Pons. It suppresses healthy-attempt Information events while retaining Warning/Error events. With the
currently pinned Polly 8.4.2 defaults:

| Event | Level | Retained by Warning filter? |
| --- | --- | --- |
| Successful execution attempt | Information | No |
| OnRetry | Warning | Yes |
| OnCircuitOpened | Error | Yes |
| OnCircuitHalfOpened | Warning | Yes |
| OnCircuitClosed | Information | No |

This filter intentionally hides circuit recovery/closed notifications; it does not retain every
circuit transition. Failed-attempt events can also be Warning/Error. Applications that customize Polly
telemetry severity should adjust filters accordingly.

For an application that configures Serilog from `appsettings.json`, the equivalent provider configuration is:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Pons.Radarr": "Debug",
        "Polly": "Warning"
      }
    }
  }
}
```

Use the configuration section consumed by the application's logging setup. Serilog and its configuration
integration belong to the application; Pons neither references them nor configures its providers.

The category is the concrete client type, such as `Pons.Radarr.RadarrClient`. The package prefix filters
that category. Use `Pons` to include all clients. Applications still need a logging provider to collect
events. Existing constructors use `NullLogger<T>`; standalone callers can use the new overload accepting
`ILogger<TClient>`. Tracing works independently of whether a logger is supplied.

| Package | Event ID range | OperationCompleted event ID | ActivitySource |
| --- | --- | --- | --- |
| Pons.Tmdb | 1000–1999 | 1001 | Pons.Tmdb |
| Pons.OpenSubtitles | 2000–2999 | 2001 | Pons.OpenSubtitles |
| Pons.Plex | 3000–3999 | 3001 | Pons.Plex |
| Pons.Radarr | 4000–4999 | 4001 | Pons.Radarr |
| Pons.Sonarr | 5000–5999 | 5001 | Pons.Sonarr |
| Pons.Bazarr | 6000–6999 | 6001 | Pons.Bazarr |
| Pons.Tautulli | 7000–7999 | 7001 | Pons.Tautulli |
| Pons.Seerr | 8000–8999 | 8001 | Pons.Seerr |
| Pons.Omdb | 9000–9999 | 9001 | Pons.Omdb |

`OperationCompleted` has only `Provider`, `Operation`, `Outcome` and `DurationMs` structured fields,
plus the logging framework's original message template. Operation names are fixed public method names,
including the `Async` suffix. Elapsed milliseconds use a monotonic clock. No exception object is attached;
the application owns exception logging. These are diagnostic events, not a replacement for handling results
or exceptions, and a successful command submission acknowledges acceptance rather than background completion.

## Lightweight tracing

Each provider exposes a BCL `ActivitySource` with the name shown above, also available as the client's
`HttpClientName` constant. No listener, exporter, sampling policy or OpenTelemetry package is installed
by Pons. If the application already uses OpenTelemetry, subscribe to the desired names with `AddSource`,
for example `AddSource(RadarrClient.HttpClientName)`, in its existing tracing configuration.

Alternatively, a standalone application can subscribe directly with the BCL:

```csharp
using System.Diagnostics;
using Pons.Radarr;

using var listener = new ActivityListener
{
    ShouldListenTo = source => source.Name == RadarrClient.HttpClientName,
    Sample = (ref ActivityCreationOptions<ActivityContext> options) => ActivitySamplingResult.AllDataAndRecorded,
    ActivityStopped = activity => Console.WriteLine(
        $"{activity.OperationName}: {activity.GetTagItem("pons.outcome")}"),
};
ActivitySource.AddActivityListener(listener);
// Keep the listener alive while calling the client.
```

The span kind is Internal: it represents a library operation that may contain several HTTP requests.
Its name is the public method name and its only Pons-added tags are `pons.provider`, `pons.operation`
and `pons.outcome`. Existing parent context is preserved; built-in HTTP spans can appear underneath it.
There are no Pons-added exception events, descriptions, payload tags or custom metrics. Failure outcomes
mark the span Error; success, caller cancellation and abandoned enumeration leave its status Unset.

Timing covers authentication, retries, preflight requests, response-body reading, deserialization and
client validation. Internal composition produces one completion for the public operation rather than
additional completions for its helper calls. Synchronous properties, construction and `Dispose` are not
remote operations and produce no events. Ordinary argument failures on task-returning operations retain
their synchronous/asynchronous exception behavior and can be recorded as InvalidArgument.

Lazy enumerations start diagnostics only when enumeration starts. Completing and disposing an enumeration
records Success; disposing it early records Abandoned, or Canceled if its cancellation token was requested.
Enumeration duration includes consumer pauses between items and disposal, so it is not pure server time.
No prefetching or buffering is introduced. Failures record once, and later disposal does not duplicate
the event. Dispose enumerators, normally through `await foreach`, to close their lifetime. Validation that
fails before a lazy enumeration is created does not start an operation span.

## Outcomes and privacy

| Outcome | Meaning |
| --- | --- |
| Success | The client returned its documented result, including an allowed null/empty result |
| Canceled | OperationCanceledException with the caller/enumeration token requested |
| Timeout | A timeout exception, or OperationCanceledException without the operation token requested, including body deadlines |
| HttpFailure | A provider HTTP failure, or HttpRequestException with a status code |
| NetworkFailure | HttpRequestException without a status code |
| ApiFailure | A provider rejection reported with a non-error HTTP status |
| InvalidResponse | Malformed, empty, oversized or inconsistent provider data |
| InvalidArgument | An argument exception from a task-returning operation |
| Failure | Another nonfatal exception; its type, message and data are not recorded |
| Abandoned | An enumeration was disposed before completion |

Outcomes are diagnostics, not a server-side state machine or proof that cancellation undid a mutation.
Pons records no URLs, hosts, paths, route values, query values, resource IDs, titles, credentials, headers, bodies,
exception objects or user state. It creates no logging scopes or baggage. Stable operation names and
outcomes keep the tags bounded. Logs and activities are tested with private input, malformed responses,
authentication failures, retries and cancellation.

The privacy boundary covers fields emitted by Pons. Applications control ambient scopes/baggage,
logging enrichment, HTTP instrumentation, resilience telemetry and exception logging separately.
`RemoveAllLoggers()` removes factory request loggers; it does not disable those independent channels.

## HTTP logging and retry policy

Pons keeps factory request logging removed to control noise and avoid concrete paths with private IDs.
Modern .NET already redacts query strings and header values by default. Applications needing HTTP-level
details can consider Microsoft's extended HTTP logging and redaction services. Pons does not add those
dependencies or enable header/body logging. Because named Pons clients remove factory loggers, deliberately
configure the desired client logging and verify registration ordering and redaction in the application.

With standard resilience enabled, all default provider registrations disable retries for POST, PUT, PATCH, DELETE and CONNECT while keeping
transient read retries. Plex scan submission, metadata refresh and scan cancellation do not receive
automatic transient retries. A section scan can fall back from POST to GET only after HTTP 405; that
legacy GET still submits work, so it is explicitly marked non-retryable by the default Plex pipeline.
Ordinary Plex GET reads retain transient retries. Tautulli exposes only an allowlist of read commands, since
its upstream API also has mutating GET commands. These restrictions apply to the default registration;
applications supplying a replacement handler/pipeline own its policy. Body parsing/partial-read failures
are not replayed by the client. OpenSubtitles retains its explicit one-time token renewal after a rejected
401 response; that authentication flow is separate from transient HTTP retries and belongs to one operation.

Use the eager registration callback to skip Pons's standard pipeline without changing operation logging
or tracing. See [resilience registration](resilience-registration.md) for the supported opt-out, retained
timeouts/client behavior and application-owned policies.

## Implementation conventions

Provider packages use `Microsoft.Extensions.Logging.Abstractions` and source-generated `LoggerMessage`
methods. `src/Shared/ClientOperationDiagnostics.cs` is linked internally into provider assemblies, not
Pons.Http. No public client base class, cross-provider dependency, OpenTelemetry SDK or logging dependency
is added to the BCL-only foundation.

Public async entry points in `*Client.Operations.cs` supply fixed names and static delegates with value
state to the helper, avoiding per-call captured delegates. Existing implementations are private `Core*`
methods. Internal composition calls those implementations directly. When adding an operation, follow the
same boundary and keep validation/result semantics intact; do not build log arguments from requests.
The disabled task path returns the original task without an instrumentation frame or timing state.
Only enabled listeners/loggers cause operation recording; enumeration checks enablement when iterated.

## References

- [HttpClientFactory query redaction](https://learn.microsoft.com/en-us/dotnet/core/compatibility/networking/9.0/query-redaction-logs)
- [Default header redaction](https://learn.microsoft.com/en-us/dotnet/core/compatibility/networking/9.0/redact-headers)
- [Extended HTTP logging and redaction setup](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-logging)
- [HTTP resilience and unsafe-method retries](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
- [ActivitySource instrumentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
- [Polly retry telemetry](https://www.pollydocs.org/strategies/retry.html#telemetry)
- [Polly 8.4.2 circuit-transition levels](https://github.com/App-vNext/Polly/blob/8.4.2/src/Polly.Core/CircuitBreaker/Controller/CircuitStateController.cs)
