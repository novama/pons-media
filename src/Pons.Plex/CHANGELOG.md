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

### Added

- Add `QuerySectionItemsAsync` with `PlexSectionItemsQuery` for opt-in external ids and movie/show/season/episode filters.
- Add paged `GetChildrenAsync` and `GetAllLeavesAsync` with `PlexItemsQuery`, including optional external ids.
- Preserve existing custom `IPlexClient` implementations through explicit not-supported default implementations for the new methods. Implement them to use the new listings; existing section-listing behavior is unchanged.

### Changed

- Restore package compatibility validation against the published 1.2.0 release.
- Update the Pons.Http dependency to the coordinated 1.3.0 release.
- Streamline the package README around setup and essential usage, with focused documentation links.

## [1.2.0] - 2026-12-14

### Added

- Add eager PlexRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.

### Changed

- Disable unsafe-method retries in the default HTTP pipeline while retaining transient read retries.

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
