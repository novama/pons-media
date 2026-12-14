# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Add eager BazarrRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.
- Add whitelisted nonsecret coordination-settings reads and nullable scheduler task execution snapshots.
- Add nullable monitoring/progress state and subtitle-list presence indicators, preserving existing members.

### Changed

- Expand the provider interface with the new operations; custom implementations must implement these members.
- Remove the 1.1.0 compatibility baseline for the intentional API reset; package validation remains enabled. Establish a new baseline after the replacement release is published.
- Disable automatic redirects and unsafe-method retries in the default HTTP pipeline; exposed methods remain GET-only.
- Exclude parser details from secret-bearing settings errors.

### Fixed

- Prevent duplicate client pipelines and multiplied retries; reject conflicting registration settings while preserving connection-options composition.

## [1.1.0] - 2026-12-12

### Added

- First release, versioned 1.1.0 together with the other Pons packages.
- Read-only Bazarr client with validated options, the IBazarrClient interface and dependency-injection registration.
- Movies, series and episodes with targeted ID queries and typed filters for monitoring, missing subtitles, language
  profiles, audio language, tags and sorting; wanted subtitles; history and subtitle-history statistics.
- Bounded movie and episode subtitle blacklists, language catalog and profiles, movie and series tags, provider
  status with retry information, jobs, system status and health.
- Lazy async pagination for libraries, wanted subtitles and history with cancellation and explicit page limits.
- Source-generated JSON models that preserve additional response fields, and offline contract tests.
- Document that Bazarr can answer HTTP 500 for a bounded movie-blacklist read; the client adds no unbounded fallback.

### Dependencies

- Pons.Http for shared URI validation, query construction and response-body reading.
