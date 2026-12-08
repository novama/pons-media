# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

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
