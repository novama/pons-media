# Pons.Bazarr

[![NuGet](https://img.shields.io/nuget/v/Pons.Bazarr?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Bazarr)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Read-only Bazarr API client for .NET 10. Depends on the BCL-only Pons.Http foundation.
Contract target: **1.6.2**.
Sampled read-only compatibility and its limits are described in the API notes.
Coverage limits are recorded in docs/bazarr-api.md; this does not establish compatibility with later versions.

```csharp
using Pons.Bazarr;

services.AddBazarr(configuration, BazarrOptions.SectionName);
var client = serviceProvider.GetRequiredService<IBazarrClient>();
var status = await client.GetSystemStatusAsync(cancellationToken);
```

Required settings: BaseAddress (server root including reverse-proxy prefix, without /api) and
ApiKey (supply through secrets or environment configuration). No caller-identity defaults.
ResponseBodyTimeout defaults to 30 seconds. Startup validates options.
IHttpClientFactory supplies standard resilience by default. All exposed requests use GET.
Clients support concurrent reads; the supplied HTTP client remains caller-owned.

Supported methods:

- GetHistoryStatisticsAsync
- GetLanguagesAsync
- GetMovieTagsAsync
- GetSeriesTagsAsync
- GetSystemStatusAsync
- GetHealthAsync
- GetJobsAsync
- GetLanguageProfilesAsync
- GetEpisodesAsync
- GetMoviesAsync
- GetSeriesAsync
- GetWantedMoviesAsync
- GetWantedEpisodesAsync
- GetMovieHistoryAsync
- GetEpisodeHistoryAsync

Existing library responses expose selected server fields and ignore unknown fields; new rule/catalog models
preserve extensions as described below. Collections are empty when
missing or null. String statuses preserve future values. Fetch pages explicitly:
start starts at 0; length defaults to 50. Bazarr exposes jobs and wanted subtitles rather than an Arr download queue.

All currently exposed methods treat HTTP 404 as an API error and throw BazarrException with StatusCode.
Malformed or empty JSON also throws BazarrException. Network failures remain HttpRequestException;
cancellation and body deadlines throw OperationCanceledException. Partial reads are never retried.
No writes, commands, automatic subtitle searches or downloads are exposed.

Contract source: [tagged API implementation](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api).

## Extended read-only access

GetMoviesByIdsAsync uses Radarr movie IDs, GetSeriesByIdsAsync uses Sonarr series IDs, and
GetEpisodesByIdsAsync uses Sonarr episode IDs. Each accepts a nonempty IReadOnlyList<int> of positive IDs.
Repeated query keys are preserved. Empty selections are rejected to avoid accidentally requesting an entire
library. A selection returns the matching items; it does not fabricate entries for absent IDs.

GetProviderStatusAsync reads provider status and server-formatted Retry text, including throttling information.
It does not reset providers, start searches or download subtitles. No provider credentials are requested.

GetMoviesPageAsync and GetSeriesPageAsync accept BazarrLibraryQuery. Optional filters include Monitored,
MissingSubtitles, LanguageProfileId, WithoutLanguageProfile, AudioLanguage and Tags.
LanguageProfileId must be positive and cannot be combined with WithoutLanguageProfile.
Tags match any supplied label. SortBy and SortDescending select server-side sorting.
Movie sort fields include title, year, profileId, audioLanguage and createdAtTimestamp.
Series sort fields include title, year, profileId, episodeFileCount, episodeMissingCount and createdAtTimestamp.
Unknown sort keys follow the server's fallback behavior.

```csharp
await foreach (var movie in client.EnumerateMoviesAsync(
    new BazarrLibraryQuery { Monitored = true, MissingSubtitles = true },
    maxPages: 100, cancellationToken: cancellationToken))
{
    Console.WriteLine(movie.RadarrId);
}
```

EnumerateMoviesAsync and EnumerateSeriesAsync preserve library filters across pages.
EnumerateWantedMoviesAsync, EnumerateWantedEpisodesAsync, EnumerateMovieHistoryAsync and
EnumerateEpisodeHistoryAsync accept BazarrPageQuery (Start and Length).
All iterators start at offset zero with length 50 unless overridden and fetch lazily.
Offsets advance by the number actually returned, including server-clamped pages.
Empty pages stop iteration. Cancellation works through the method or WithCancellation and is checked between
yielded items and before subsequent requests. Early disposal does not prefetch.

maxPages defaults to 1000 and must be positive. Reaching it while more results are reported throws BazarrException
rather than silently truncating. Invalid paging metadata also throws. Results are not a transactional snapshot:
concurrent updates may produce missing/duplicate items, and errors can occur after some items have been yielded.
Do not mutate supplied query collections while a request/enumeration is running.
Existing paging method signatures and defaults remain unchanged.

## History statistics, languages and tags

`GetHistoryStatisticsAsync(BazarrHistoryStatisticsQuery)` reads daily movie/episode subtitle-event counts.
Supported time frames are week, month, trimester and year; omitted filters retain server defaults. Dates are
server-local `DateOnly` values. Statistics are a bare response object, while tags use a `data` envelope.

`GetLanguagesAsync` reads the bare language catalog. Set `history: true` to read history languages; their
reported disabled state is an upstream placeholder. `Enabled` is nullable when another language response
does not supply it. `GetMovieTagsAsync` and `GetSeriesTagsAsync` return distinct labels in `BazarrTag.Tag`.
Use these labels with the existing library tag filters.

```csharp
var statistics = await client.GetHistoryStatisticsAsync(new BazarrHistoryStatisticsQuery
{
    TimeFrame = "week",
}, cancellationToken);
var languages = await client.GetLanguagesAsync(cancellationToken: cancellationToken);
var tags = await client.GetMovieTagsAsync(cancellationToken);
```

These four reads do not trigger provider searches or subtitle modifications. New statistics/tag models
retain unmodeled fields in `AdditionalData`. See the [API notes](https://github.com/novama/pons-media/blob/main/docs/bazarr-api.md)
for exact response shapes and sampled compatibility limits.

## Subtitle blacklists

`GetMovieBlacklistAsync` and `GetEpisodeBlacklistAsync` accept `BazarrPageQuery` (Start 0, Length 50
by default) and return lists without a total count. Length must be positive. Entries expose provider,
subtitle ID, language and movie/series identifiers. EpisodeNumber is server-formatted text, not a Sonarr
episode ID. Timestamp and ParsedTimestamp remain server-formatted strings; no timezone is inferred.
There is no standard rejection-reason field. Unknown fields are retained in AdditionalData.

These are read-only offset selections, not a transactional snapshot or automatic retry/unblacklist operation.

Bounded movie-blacklist reads returned HTTP 500 on the sampled Bazarr v1.6.2 server, including a direct GET
outside the client. The client preserves this failure rather than retrying with an unbounded selection.
See the API notes for the pinned implementation issue; populated entries remain contract-fixture tested.

## Coordination settings, scheduler tasks and presence

`GetCoordinationSettingsAsync` exposes only nullable, nonsecret integration/monitoring flags. Movie and
episode Download Only Monitored settings are separate. Sync-only-monitored settings are exposed for
movies, series and episodes. Unknown flags remain null; the full settings document, provider keys and
arbitrary settings extensions are not returned or logged.

`GetScheduledTasksAsync` reads scheduler tasks independently of GetJobsAsync progress jobs. JobId is a
string and IsRunning is nullable; unknown is not false. Timing fields remain server-formatted text.
No task execution, cancellation, subtitle download or settings modification is exposed.

```csharp
var settings = await client.GetCoordinationSettingsAsync(cancellationToken);
var tasks = await client.GetScheduledTasksAsync(cancellationToken);
// Null flags or unknown running state require an application decision, not an assumed idle state.
```

Library movie/episode/series snapshots expose MonitoredState and HasMonitoredValue. Progress jobs expose
ProgressState and HasProgressValue. Existing boolean properties are compatibility views where unknown
reads false. Use nullable state for readiness checks. Subtitle/missing-subtitle/audio-language lists retain
their empty-list behavior, with HasSubtitlesValue, HasMissingSubtitlesValue and HasAudioLanguageValue
indicating whether a non-null list was supplied. Store unknown state explicitly if snapshots are persisted.

The default handler disables redirects; GET retries remain enabled and unsafe-method retries are disabled.
These reads do not provide file leases, transactional snapshots or application handoff/recovery policies.

## Local About metadata

Read `BazarrClientInfo.About` without configuring a client or making a network request:

```csharp
var about = BazarrClientInfo.About;
Console.WriteLine($"{about.PackageId} {about.PackageVersion}: {about.ApiVersion}");
```

The immutable value describes library scope, capability groups and reference versions/dates. It does not
report connected-server status or full live-test coverage. See [local About metadata](../../docs/local-about.md)
for all fields and the shared source of truth used by the API notes.

## Logging and tracing

Operation completions are Debug-only under `Pons.Bazarr.BazarrClient`, using stable event
`OperationCompleted` (6001; reserved range 6000–6999). ActivitySource `Pons.Bazarr`
provides optional logical-operation spans. No logging provider, exporter or sampling policy is configured
by the library. Neither signal includes request values or exception objects.

See [logging and operation tracing](../../docs/observability.md) for configuration examples, outcome codes,
privacy boundaries and retry policy. Normal Information-level logging remains quiet for Pons operations.

## Resilience

Standard resilience stays enabled by default. Both registration styles accept an immediate
`Action<BazarrRegistrationOptions>` callback to opt out:

```csharp
builder.Services.AddBazarr(builder.Configuration, "Bazarr", registration =>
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
`Configure<BazarrOptions>` for additional connection configuration. See the shared resilience guide above.
