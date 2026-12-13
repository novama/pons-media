# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Add immutable ApiClientAbout and ApiReference records for local provider metadata.

### Changed

- Remove the 1.1.0 compatibility baseline for the intentional API reset; package validation remains enabled. Establish a new baseline after the replacement release is published.

## [1.1.0] - 2026-12-12

### Added

- First release, versioned 1.1.0 together with the other Pons packages.
- Shared HTTP address and timer validation, safe query construction, source-generated JSON reads, bounded downloads
  and a composable JSON transport. Requests continue to use the consumer's configured HttpClient pipeline.
