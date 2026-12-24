# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.6.0] - 2026-12-24

### Changed

- Update the Pons.Http dependency to 1.6.0.

## [1.5.0] - 2026-12-21

### Changed

- Update the Pons.Http dependency to 1.5.0.

## [1.4.0] - 2026-12-20

### Changed

- Update the Pons.Http dependency to 1.4.0.

## [1.3.0] - 2026-12-17

### Changed

- Restore package compatibility validation against the published 1.2.0 release.
- Update the Pons.Http dependency to the coordinated 1.3.0 release.
- Streamline the package README around setup and essential usage, with focused documentation links.

## [1.2.0] - 2026-12-14

### Added

- Add eager TautulliRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.

### Changed

- Clarify transient-read retry policy and the exclusion of upstream mutating GET commands.
- Disable unsafe-method retries in the default HTTP pipeline while retaining transient read retries.

### Fixed

- Prevent duplicate client pipelines and multiplied retries; reject conflicting registration settings while preserving connection-options composition.

## [1.1.0] - 2026-12-12

### Added

- First release, versioned 1.1.0 together with the other Pons packages.
- Read-only Tautulli API v2 client: server information, current activity, libraries, users,
  paged history, recently added media, item metadata and library/user watch-time statistics.
- Validated options, dependency injection, provider interface and source-generated JSON.
- Header-only API-key authentication, explicit safe commands, bounded paging and offline contract tests.

### Dependencies

- Pons.Http for shared URI validation, query construction and response-body reading.
