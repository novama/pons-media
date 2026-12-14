# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Add eager SeerrRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.
- Add background-job listing and explicit run/cancel methods with source-generated job snapshots.
- Preserve nullable running state, future interval/type values and actual cron-schedule fields.
- Document immediate acknowledgments, optional cancellation handlers and provider running-state fallbacks.


### Changed

- Clarify ambiguous catalog 500 responses and latency; retain and test the default GET retry policy.
- Expand the provider interface with the new operations; custom implementations must implement these members.
- Remove the 1.1.0 compatibility baseline for the intentional API reset; package validation remains enabled. Establish a new baseline after the replacement release is published.

### Fixed

- Prevent duplicate client pipelines and multiplied retries; reject conflicting registration settings while preserving connection-options composition.

## [1.1.0] - 2026-12-12

### Added

- First release, versioned 1.1.0 together with the other Pons packages.
- Seerr client with catalog, media/request/user status, quotas and service-profile reads.
- Explicit request creation, editing, deletion, approval, decline and retry operations.
- Validated options, the ISeerrClient interface, source-generated JSON and offline contract tests.
- Automatic redirects and automatic retries for mutations are disabled in the default HTTP pipeline.
- Document that Seerr answers HTTP 500, not 404, for unknown TMDb movie, series and season IDs, so those
  reads throw SeerrException instead of returning null.

### Dependencies

- Pons.Http for shared URI validation, query construction and response-body reading.
