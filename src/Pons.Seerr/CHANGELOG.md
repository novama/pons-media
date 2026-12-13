# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Package compatibility validation now uses the published 1.1.0 package as its baseline.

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
