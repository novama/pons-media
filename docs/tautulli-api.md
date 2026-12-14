# Tautulli API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Tautulli` reads Plex activity and viewing statistics through Tautulli, including playback history and library/user data.

| Item | Value |
| --- | --- |
| API | v2 |
| Base path | `/api/v2` |
| Documentation | Rolling command reference |
| Pinned release | Tautulli v2.19.2 |
| Last checked | 2026-12-10 |
| Capability groups | `status.read`, `activity.read`, `history.read`, `statistics.read`, `library.read`, `users.read` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client exposes a fixed set of named reads and no public arbitrary-command method. It does not send
restart, refresh, delete, backup, export or notification commands. Read operations may populate upstream
caches; no management change is requested (**Client**).

## Authentication

| Fact | Evidence |
| --- | --- |
| Requests go to the configured Tautulli root plus `/api/v2?cmd=...`; an optional HTTP root remains in the path | Official; Client |
| Tautulli v2.18.0 and later accept `X-Api-Key`; the client uses this header exclusively | Official; Client |
| `out_type=json` selects JSON output | Official; Client |
| `BaseAddress` and `ApiKey` are required and validated at startup; the address excludes `/api/v2` | Client |
| GET does not imply read-only: the API also dispatches management commands through this route | Evidence |

## Operations

The command definitions come from **Official; Source**; selecting this subset is a **Client** decision.

| Command | Data used by the package |
| --- | --- |
| `get_tautulli_info` | Tautulli version and environment |
| `get_activity` | Current sessions, stream counts and reported bandwidth |
| `get_history` | Filtered playback history and totals |
| `get_libraries` | Plex library identifiers, names/types and counts |
| `get_users` | Plex users and shared library identifiers |
| `get_recently_added` | Recently added metadata |
| `get_metadata` | Metadata selected by Plex rating key |
| `get_library_watch_time_stats` | Library playback counts and watch time |
| `get_user_watch_time_stats` | User playback counts and watch time |

These are requests to Tautulli, not direct calls to Plex. See the [package
README](../src/Pons.Tautulli/README.md) for method names, options and examples.

## Models and pagination

### Envelope and scalar conventions

The API response is wrapped as follows (**Official; Source**):

```json
{
  "response": {
    "result": "success",
    "message": null,
    "data": {}
  }
}
```

`data` can be an object or array depending on the command. The package checks `result` before deserializing
the selected data type. An error payload therefore does not need to match the success schema. Raw provider
messages are deliberately excluded from exceptions because they may echo private values (**Client**).

| Convention | Evidence |
| --- | --- |
| Identifiers can be strings in metadata and integers in history | Source; Client exposes strings and accepts integer tokens |
| Optional numeric metadata may be an empty string | Source; Client converts empty optional integer values to null |
| User/library flags may be booleans, zero/one or their string forms | Source; Client accepts these representations and rejects unknown flag values |
| Watched status can be fractional, including quarter-progress values | Source; Client preserves a nullable floating-point value |
| Media duration/offset use milliseconds; history/watch-time duration fields use seconds | Source; property names distinguish the units |
| Missing/null list properties become empty collections; unknown fields are ignored | Client |

### Paging and statistics

History uses an inner object containing `recordsTotal`, `recordsFiltered`, duration summaries and its own
`data` array (**Official; Source**). The package's `TautulliHistoryQuery` uses zero-based `Start` and positive
`Length` (default 50), optional user/library/media/text filters, `IncludeActivity` (default false), and
optional grouping. It requests date-descending history (**Client**).

Recently added reads use zero-based `start` and a positive `count`, defaulting to 50 in the client. Callers
fetch subsequent pages explicitly. Watch-time queries accept an optional lookback in days: null leaves the
server's default periods in place; zero means all time; positive values select a lookback. Negative lookbacks
and blank required identifiers are rejected before sending requests (**Client**).

## Errors and limits

The following are **Client** behaviors:

- HTTP failures, including 404, throw `TautulliException`. A non-success or missing result envelope
  also throws, even if an intermediary returns HTTP 200. Missing metadata is not represented as null.
- Invalid JSON or a data payload of the wrong shape is wrapped in `TautulliException`.
  Network failures remain `HttpRequestException`; caller cancellation and body deadlines remain
  `OperationCanceledException`.
- Factory-managed standard resilience handles transient HTTP failures. Partially read bodies and
  invalid application payloads are not retried. Body reads have a separate configurable deadline.
- Clients support concurrent reads and capture configuration at construction. A supplied `HttpClient`
  remains caller-owned. API keys stay out of URLs, and factory HTTP loggers are removed.

## Compatibility and limitations

Header authentication requires Tautulli v2.18.0 or later. The reference release itself has not been
live-verified; sampled read compatibility covers v2.19.1. Empty collections do not establish
all nested payload representations or query combinations.

## Operation diagnostics

The client offers Debug completion events and optional logical-operation tracing with allowlisted fields.
Timing includes response reading and validation. These signals do not establish server-side completion
or mutation rollback. See [logging and operation tracing](observability.md) for opt-in configuration,
privacy boundaries and the default no-replay policy for unsafe HTTP methods.


The standard pipeline is enabled by default and can be skipped through the eager provider-specific
registration callback. Existing overloads retain their defaults. See [resilience registration](resilience-registration.md)
for tuning, opting out and the client/application behaviors that remain active.

## References

### Official documentation

<!-- BEGIN GENERATED API REFERENCES -->
- [API reference](https://docs.tautulli.com/api-reference)
<!-- END GENERATED API REFERENCES -->

### Upstream implementation

- [Command definitions](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/webserve.py)
- [API dispatch and response envelopes](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/api2.py)
- [Plex metadata handling](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/pmsconnect.py)
- [History data handling](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/datafactory.py)
