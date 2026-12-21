# Shared HTTP infrastructure and provider-specific clients

Status: Accepted for implementation

## Context

Pons contains independently released API clients. Eight providers now need consistent URI validation,
response deadlines, cancellation, JSON reading and dependency-injection entry points. Their authentication,
session state, resource identities, pagination and error contracts differ.

## Decision

Introduce Pons.Http as a small foundation with no runtime NuGet dependencies. Clients compose its transport
and response readers. It does not know provider DTOs, credentials, options, retries or API exceptions.
Do not introduce a universal client interface or a client base class: neither represents useful shared behavior.

Each provider exposes its own interface alongside its existing concrete client. Interfaces belong in their
provider package, since consumers need that provider's DTOs too. Existing concrete registrations remain usable.
OpenSubtitles retains its singleton lifetime and session; its interface resolves that same instance.
Other clients remain transient factory-managed clients. Consumers can register their own interface implementation.

Dependency direction is application → provider package → Pons.Http. Providers never reference one another.
Provider-specific pagination models remain separate even where the wire formats look alike.
Status strings remain strings to preserve unknown future server values. Response models expose a curated,
typed subset of the wire contract. Missing/null collections become empty collections.

Radarr and Sonarr use API v3 with server-specific models. Bazarr keeps its data envelopes, offset pagination,
language profiles, jobs and wanted-subtitle lists. Bazarr and Tautulli expose reads only. Radarr/Sonarr additionally expose explicit monitoring and rescan
operations, using narrow provider payloads and retries disabled for unsafe methods.
Seerr additionally exposes explicit request/job mutations; its factory pipeline disables retries for unsafe
HTTP methods and disables redirects. Tautulli additionally uses a fixed allowlist of named read
commands because its API also accepts mutating commands over GET. Its credentials use headers only
(requiring Tautulli 2.18.0 or newer), and result envelopes are checked before typed payload deserialization.
HTTP 404 is null only for a single-resource lookup. Other unsuccessful responses preserve the status in the
provider exception. Network and cancellation exceptions keep their standard .NET types.
Provider-specific errors exclude raw response bodies and credential-bearing query values.

All clients use source-generated JSON. Standard resilience belongs in IHttpClientFactory registration;
the shared transport does not retry a partially read response body. The response-body deadline is separate
from HTTP pipeline deadlines. Callers own supplied HttpClient instances and request messages.

## Compatibility and verification

Existing public members and behavior are retained. Adding provider interfaces is additive. The existing
packages acquire a transitive Pons.Http dependency; applications still install only the provider they use.
PublicAPI files track new members; package validation remains enabled for all packages.
The handoff/job batch intentionally adds required operations to the published Radarr, Sonarr, Bazarr
and Seerr interfaces. This requires custom implementations to add those members. The maintainer confirmed
there are no external consumers to migrate. Keep these operations as required contracts rather than adding
unsupported default implementations. The maintainer approved an intentional API reset: remove the 1.1.0
compatibility baselines and their suppression files while retaining package validation. The replacement
release will establish the new supported contract. After publication, set each package's baseline to its
replacement version so future releases are checked against that contract. Deprecating 1.1.0 is a separate
publication action; it does not change the compatibility of these interface additions.
Offline fixture tests verify routes and selected fields, with separate streamed-body cancellation tests.
The packed consumer restores all packages from an isolated local feed. These checks do not establish
live-server compatibility; fixtures for the new clients are authored from pinned upstream contracts.

Provider observability remains outside Pons.Http: an internally linked operation helper composes with
provider clients, and each provider owns its source-generated logging methods and event range. Public
async boundaries encompass authentication, retries and body processing, with separate lazy-enumeration
lifetimes. Only fixed operation/outcome fields are emitted. ActivitySource uses BCL APIs, and applications
own listeners, logging providers and exporters. See [observability](../observability.md).

Each provider also owns a sealed registration-options type and eager callback overloads. Their scalar
values are snapshotted before services are registered; connection options retain deferred binding and startup
validation. Existing overloads retain standard resilience by default. Opting out skips only Pons's standard
handler and never removes application-owned handlers. An internally linked registration helper centralizes
installation and unsafe-method protection, with provider-specific safety composed into it. Pons.Http remains
unchanged. See [resilience registration](../resilience-registration.md).

## Consequences

Foundation changes require regression checks across all provider clients. Keep it focused: add a shared abstraction
only after multiple real clients need the same behavior. Do not centralize authentication or service models
merely to reduce line counts. Avoid speculative caching and generic repository patterns in HTTP clients.

Package releases now have dependency ordering. Publish a stable Pons.Http version before dependent stable
clients. Inspect each packed nuspec to ensure its foundation dependency is already available and stable.
MinVer advances prerelease versions with repository commits, including commits outside a package; do not
assume an unchanged project reference still packs against the last stable version. Release preparation must
resolve that version explicitly before tagging a dependent package. No release is part of this change.

## Incremental read-only coverage

Query-based methods use distinct names alongside existing signatures, avoiding optional-overload ambiguity.
Typed query records retain provider-specific parameter names and semantics. Pagination implementation stays inside
each provider: Radarr/Sonarr use page numbers and reported page sizes; Bazarr uses record offsets.
Public async iterators have cancellation and configurable page limits, do not prefetch and do not claim snapshot
consistency. Server errors, invalid paging metadata and limit exhaustion propagate to the consumer.

## Explicit provider coordination

Monitoring mutations preflight resource identity, send narrow ID/state payloads and require a confirmed
response. These checks are not atomic file-version guards. Rescan submissions return command acceptance;
separate command reads expose status without automatic polling. Unknown status and lost command history
are not successful completion. No mutation is automatically replayed by the default resilience pipeline.

Presence-aware nullable state coexists with shipped compatibility booleans. Subtitle-list presence remains
separate from collection normalization. Bazarr system settings are deserialized into a nonsecret whitelist
without raw JSON or extension-data retention. Provider operations do not implement consumer readiness,
path mapping, file operations, leases, publication journals or recovery policy.

Cancellation stays provider-specific. Radarr/Sonarr only cancel queued commands and can refuse with 409
once work starts. Seerr invokes an optional job cancellation callback and can acknowledge a request even
when no callback exists. Neither contract is a universal stop/rollback operation. Batch movie monitoring
uses selected identity reads followed by one narrow write; it adds no transaction or stale-file guarantee.
