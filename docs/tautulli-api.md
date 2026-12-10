# Tautulli API v2 notes

> [!NOTE]
> **Official reference baseline:** API **v2**, pinned to the command documentation and implementation in
> [Tautulli **v2.19.2**](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/webserve.py).
> The [official API reference](https://docs.tautulli.com/api-reference) is rolling; no separate immutable
> documentation edition is recorded here. Reference reviewed on **2026-12-10**.
> Read-only checks were completed against **Tautulli v2.19.1** on **2026-12-10**; the documentation baseline
> remains **v2.19.2**. Header authentication requires **v2.18.0 or later**.

What `Pons.Tautulli` relies on:

- **Docs**: the official API reference linked above.
- **Source**: release-pinned command definitions, [API dispatch/envelopes](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/api2.py),
  [Plex metadata](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/pmsconnect.py) and
  [history data](https://github.com/Tautulli/Tautulli/blob/v2.19.2/plexpy/datafactory.py).
- **Client**: package behavior, not an upstream promise.
- **Fixtures**: representative offline responses in `tests/Pons.Tautulli.Tests/Responses`, plus inline
  edge cases in `ClientTests`. They are not authenticated live-server recordings.

- **Live**: authenticated read-only observations from **2026-12-10**, limited to the cases recorded below.

## Access and command transport

| Fact | Source |
| --- | --- |
| Requests go to the configured Tautulli root plus `/api/v2?cmd=...`; an optional HTTP root remains in the path | Docs; client |
| Tautulli v2.18.0 and later accept `X-Api-Key`; the client uses this header exclusively | Docs; client |
| `out_type=json` selects JSON output | Docs; client |
| `BaseAddress` and `ApiKey` are required and validated at startup; the address excludes `/api/v2` | Client |
| GET does not imply read-only: the API also dispatches management commands through this route | Source |

The client exposes a fixed set of named reads and no public arbitrary-command method. It does not
send restart, refresh, delete, backup, export or notification commands. Read operations may populate
upstream caches; no management change is requested (**Client**).

## Supported commands

The command definitions come from **Docs/Source**; selecting this subset is a **Client** decision.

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

These are requests to Tautulli, not direct calls to Plex. See the
[package README](../src/Pons.Tautulli/README.md) for method names, options and examples.

## Envelope and scalar conventions

The API response is wrapped as follows (**Docs/Source**):

```json
{
  "response": {
    "result": "success",
    "message": null,
    "data": {}
  }
}
```

`data` can be an object or array depending on the command. The package checks `result` before
deserializing the selected data type. An error payload therefore does not need to match the success
schema. Raw provider messages are deliberately excluded from exceptions because they may echo private
values (**Client**).

| Convention | Source and package handling |
| --- | --- |
| Identifiers can be strings in metadata and integers in history | Source; client exposes strings and accepts integer tokens |
| Optional numeric metadata may be an empty string | Source; empty optional integer values become null |
| User/library flags may be booleans, zero/one or their string forms | Source; the client accepts these representations and rejects unknown flag values |
| Watched status can be fractional, including quarter-progress values | History source; preserved as a nullable floating-point value |
| Media duration/offset use milliseconds; history/watch-time duration fields use seconds | Source; property names distinguish the units |
| Missing/null list properties become empty collections; unknown fields are ignored | Client; fixtures |

## Paging and statistics

History uses an inner object containing `recordsTotal`, `recordsFiltered`, duration summaries and
its own `data` array (**Docs/Source**). The package's `TautulliHistoryQuery` uses zero-based `Start`
and positive `Length` (default 50), optional user/library/media/text filters, `IncludeActivity`
(default false), and optional grouping. It requests date-descending history (**Client**).

Recently added reads use zero-based `start` and a positive `count`, defaulting to 50 in the client.
Callers fetch subsequent pages explicitly. Watch-time queries accept an optional lookback in days:
null leaves the server's default periods in place; zero means all time; positive values select a lookback.
Negative lookbacks and blank required identifiers are rejected before sending requests (**Client**).

## Errors, cancellation and ownership

The following are **Client** behaviors verified by offline tests:

- HTTP failures, including 404, throw `TautulliException`. A non-success or missing result envelope
  also throws, even if an intermediary returns HTTP 200. Missing metadata is not represented as null.
- Invalid JSON or a data payload of the wrong shape is wrapped in `TautulliException`.
  Network failures remain `HttpRequestException`; caller cancellation and body deadlines remain
  `OperationCanceledException`.
- Factory-managed standard resilience handles transient HTTP failures. Partially read bodies and
  invalid application payloads are not retried. Body reads have a separate configurable deadline.
- Clients support concurrent reads and capture configuration at construction. A supplied `HttpClient`
  remains caller-owned. API keys stay out of URLs, and factory HTTP loggers are removed.

## Live observations: 2026-12-10

The authenticated server reported **v2.19.1**, one patch earlier than the **v2.19.2** reference baseline.
The real Pons.Tautulli client completed **all nine planned read-command checks**: **9 GET requests**,
all returning **HTTP 200**, with no failures or skipped command checks.

| Observed behavior | Scope |
| --- | --- |
| Header authentication and API-result envelopes worked | get_tautulli_info, including the reported version |
| Activity, library and user responses decoded | get_activity, get_libraries, get_users |
| Bounded history/recent pages and sampled metadata decoded | get_history, get_recently_added, get_metadata |
| One-day statistics decoded for available samples | get_library_watch_time_stats, get_user_watch_time_stats |

A GET-only guard and explicit Tautulli command allowlist were active throughout the run.
No arbitrary command, restart, refresh, delete, export, backup or notification operation was sent.
No response bodies, user records or media-library details were saved.

**Limits:** this establishes sampled read compatibility with **v2.19.1**, not a live test of v2.19.2.
Activity and other collections can be empty, so not every nested field representation is necessarily covered.
The run did not traverse complete histories, cover every filter/grouping/lookback option, or deliberately
trigger authentication, application-error, timeout or quota failures. Offline fixtures remain the evidence
for scalar-conversion, cancellation and malformed-data edge cases.
