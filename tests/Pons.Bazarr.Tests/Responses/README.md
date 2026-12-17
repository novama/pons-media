# Offline response fixtures

These representative responses were authored from the release-pinned
[Bazarr v1.6.2 API implementation](https://github.com/morpheus65535/bazarr/tree/v1.6.2/bazarr/api).
They are not live-server recordings and contain no personal media-library data.
Additional inline fixtures in `ReadOnlyExtensionTests` exercise query, model and pagination handling.

CatalogReads.json contains synthetic bare history-statistic and language payloads plus enveloped tag lists,
authored from Bazarr v1.6.2 history/stats.py, system/languages.py, movies/tags.py and series/tags.py, checked
on 2026-12-12. Daily dates are server-local. These are synthetic fixtures; populated tag objects exercise the contract independently of installed catalog contents. Tests make no network calls and send body-free GETs.

- `DiagnosticReads.json`: synthetic movie/episode blacklist envelopes derived from the pinned
  blacklist implementations linked in the API notes. Covers wire aliases, language objects, display
  timestamps and future fields, without a fabricated total count or live library data.

CoordinationTests author inline settings/task responses from the pinned settings/configuration/scheduler
implementation linked in the API notes. Secret-looking values are synthetic privacy sentinels, not credentials.
Tests verify whitelist-only projection, unknown versus false/empty, discarded parser details and invalid tasks.
No tests run tasks, alter settings or call a live provider.
