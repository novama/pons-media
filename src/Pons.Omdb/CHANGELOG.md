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

### Added

- Add read-only title search with movie/series filters, release year and explicit pagination.
- Add title and IMDb ID detail lookups with short or full plots.
- Distinguish explicit not-found replies from authentication, quota, broad-query and unknown API errors.
- Normalize unavailable text while preserving provider year intervals and rating scales.
- Add validated DI registration, optional standard resilience, safe logging/tracing and local About metadata.

### Fixed

- Preserve authentication and quota error codes from recognized JSON bodies on HTTP 401, 403 and 429.
