# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Add eager PlexRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.

### Changed

- Disable unsafe-method retries in the default HTTP pipeline while retaining transient read retries.
- Remove the 1.1.0 compatibility baseline for the intentional API reset; package validation remains enabled. Establish a new baseline after the replacement release is published.

### Fixed

- Prevent duplicate client pipelines and multiplied retries; reject conflicting registration settings while preserving connection-options composition.
- Prevent automatic retries of the legacy section-scan GET fallback while preserving ordinary read retries.

## [1.1.0] - 2026-12-12

### Added

- Add the IPlexClient interface and its dependency-injection registration.

### Dependencies

- Use Pons.Http for shared URI validation and response-body reading.

### Changed

- Package compatibility validation now uses the published 1.0.2 package as its baseline.

## [1.0.2] - 2026-12-08

### Added

- `PlexOptions.ResponseBodyTimeout`, a separate deadline for reading response bodies (30 seconds by default).
- `PlexLibrarySection.Contains(path, caseSensitive)` for servers with case-sensitive paths; the existing overload
  continues to ignore case.
- Package compatibility validation against version 1.0.1.

### Fixed

- Response bodies now observe the body deadline and caller cancellation.
- Root library folders are recognized by `PlexLibrarySection.Contains`.
- Out-of-range server dates and durations now throw `PlexException`, with the JSON conversion error as its cause.
- Startup validation rejects relative or non-HTTP(S) base addresses, queries or fragments, and invalid body deadlines.

## [1.0.1] - 2026-12-07

### Changed

- Internal serialization types moved to the `Pons.Plex.Serialization` namespace, one type per file. The public API
  is unchanged.

## [1.0.0] - 2026-12-07

This package targets .NET 10 only.

### Added

- `PlexClient`: `GetIdentityAsync`, `GetServerInfoAsync`, `GetLibrarySectionsAsync` (with their folders),
  `RefreshSectionAsync` (a whole section or one folder) and `CancelSectionRefreshAsync`, `GetSectionItemsAsync`
  (paged), `GetMetadataAsync`, `RefreshMetadataAsync` and `SearchAsync`. An item that does not exist is `null`; other
  errors throw `PlexException`, never with the token.
- `PlexLibrarySection.Contains`, to find the section of a path, and `PlexMetadata.ExternalId` (IMDb, TMDB, TVDB).
- `AddPlex`, from a configuration section or in code: options validated at start (`BaseAddress`, `Token`,
  `ClientIdentifier` and `Product` required), `HttpClient` named `PlexClient.HttpClientName` with the standard
  resilience pipeline.
- Responses read as the server writes them: flags as `true`/`false`, 0/1 or strings, times in seconds, durations in
  milliseconds, and tags (actors, collections) in search results.
