# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.6.0] - 2026-12-24

### Added

- Remove individual queue entries with explicit download-client and blocklist actions.
- Include unmatched downloads in queue pages and expose release languages, custom formats and scores.
- Expose movie search timestamps, availability, release dates and release history.

### Changed

- Update the Pons.Http dependency to 1.6.0.

## [1.5.0] - 2026-12-21

### Added

- Add movies by TMDB ID with explicit monitoring settings and opt-in search.
- Search indexers for movie releases and grab a selected cached release.
- Read movie blocklist entries and remove one entry by ID.
- Report recognized add validation failures without exposing server paths or response bodies.

### Changed

- Update the Pons.Http dependency to 1.5.0.

## [1.4.0] - 2026-12-20

### Added

- Add installed-library filtering by TMDB movie ID.
- Add explicit history failure marking and movie search submissions without automatic replay or polling.
- Preserve custom client implementations with unsupported-operation defaults for the new interface members.

### Changed

- Update the Pons.Http dependency to 1.4.0.

### Fixed

- Correct the paged history example to call GetHistoryPageAsync.

## [1.3.0] - 2026-12-17

### Changed

- Restore package compatibility validation against the published 1.2.0 release.
- Update the Pons.Http dependency to the coordinated 1.3.0 release.
- Streamline the package README around setup and essential usage, with focused documentation links.

## [1.2.0] - 2026-12-14

### Added

- Add eager RadarrRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.
- Add explicit queued-command cancellation with 409 refusal semantics and no automatic DELETE replay.
- Add batch movie monitoring with complete identity preflight and one narrow confirmed write.
- Add explicit single-movie monitoring with identity preflight and confirmed-state replies.
- Add command list/detail reads and explicit RescanMovie submission with acceptance identities.
- Add nullable monitoring state and presence checks while preserving existing boolean API members.

### Changed

- Disable automatic redirects and unsafe-method retries in the default HTTP pipeline; GET retries remain enabled.
- Document uncertain mutation outcomes, snapshot limitations and caller-owned file-version checks.

### Fixed

- Prevent duplicate client pipelines and multiplied retries; reject conflicting registration settings while preserving connection-options composition.

## [1.1.0] - 2026-12-12

### Added

- First release, versioned 1.1.0 together with the other Pons packages.
- Read-only Radarr client with validated options, the IRadarrClient interface and dependency-injection registration.
- Movies and movie lookup, collections (all, by TMDb ID and single), files (per movie, single and batch) and embedded file metadata.
- Queue status, details and filtered/sorted pages; history pages and history since a date; missing and cutoff-unmet
  movies, with download diagnostics, languages, custom formats and signed scores.
- Calendar with typed filters, disk space, custom formats, quality definitions, quality profiles with custom-format
  and minimum upgrade scores, root folders, tags, system status and health.
- Lazy async pagination with cancellation, bounded pages and explicit page-limit failures.
- Source-generated JSON models that preserve additional response fields, and offline contract tests.

### Dependencies

- Pons.Http for shared URI validation, query construction and response-body reading.
