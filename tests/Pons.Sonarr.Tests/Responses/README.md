# Offline response fixtures

FileDetails.json is a representative response authored from the pinned Sonarr OpenAPI contract.
It is not a live-server recording and contains no personal media-library data.

Source: https://github.com/Sonarr/Sonarr/blob/v4.0.20.3014/src/Sonarr.Api.V3/openapi.json

CatalogReads.json contains synthetic calendar, disk-space, custom-format, quality-definition and enriched
quality-profile responses authored from the same pinned OpenAPI contract, checked on 2026-12-12. It includes
64-bit byte counts, fractional and null size limits, dynamic specification values and negative format scores.
These fixtures are not live recordings. Empty live calendars/formats/profile mappings do not establish
populated payload compatibility. Tests make no network calls and send GET requests without bodies.

- `DiagnosticReads.json`: synthetic queue summary/detail and history-since responses derived from the
  release-pinned Sonarr OpenAPI and queue/history implementation linked in the API notes. Includes
  two distinct events sharing a timestamp, signed scores and future fields; contains no live library data.

- `FilteredEpisodes.json`: authored from the pinned episode schema/controller, including specials, two episodes sharing one file and optional series/file/artwork data.
  Synthetic data only; no live library details or credentials. See the corresponding API notes for pinned sources.

HandoffTests and HandoffResponseBodyTests author inline responses from the pinned command, rescan and
episode-monitor contracts linked in the API notes. They cover exact selection, nullable monitoring,
unknown command states, partial acknowledgments, failed/cancelled dispatch, body deadlines and no write replay.
Fixtures are synthetic; tests do not mutate a live server or assert a transactional file lease.

QueuedCancellationTests use authored empty responses and synthetic failures derived from the pinned
command controller/queue manager. They cover 200/204 handling, 409 refusal, disposal, uncertain network
outcomes and no DELETE replay.
