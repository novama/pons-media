# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Add the ITmdbClient interface and its dependency-injection registration.

### Dependencies

- Use Pons.Http for shared URI validation and response-body reading.

### Changed

- Package compatibility validation now uses the published 1.0.2 package as its baseline.

## [1.0.2] - 2026-12-08

### Added

- `TmdbOptions.ResponseBodyTimeout`, a separate deadline for reading response bodies (30 seconds by default).
- Package compatibility validation against version 1.0.1.

### Fixed

- Successful and error response bodies now observe the body deadline and caller cancellation.
- Custom base addresses without a trailing slash preserve the API path when resolving endpoints.
- Startup validation rejects relative or non-HTTP(S) base addresses, queries or fragments, and invalid body deadlines.

## [1.0.1] - 2026-12-07

### Changed

- Internal serialization types moved to the `Pons.Tmdb.Serialization` namespace, one type per file. The public API
  is unchanged.

## [1.0.0] - 2026-12-07

This package targets .NET 10 only.

### Added

- `TmdbClient`: `SearchMoviesAsync` and `SearchTvAsync` (with a page number), `FindAsync` (IMDb or TVDB id),
  `GetMovieAsync` and `GetTvAsync` (with external ids), `GetSeasonAsync` (with its episodes), `GetEpisodeAsync`,
  `GetMovieImagesAsync` and `GetTvImagesAsync` (every language), `GetMovieGenresAsync`, `GetTvGenresAsync`,
  `GetConfigurationAsync`, credits, external ids, alternative titles and translations of movies and series,
  `GetMovieReleaseDatesAsync` and `GetTvContentRatingsAsync` (certifications by country).
- `GetMovieAsync` and `GetTvAsync` with `TmdbMovieExtras` or `TmdbTvExtras`: credits, images, other titles,
  translations and certifications in the same request (`append_to_response`).
- `TmdbReleaseDates.CertificationFor` and `TmdbContentRatings.RatingFor`. A resource that does not exist is `null`; other errors throw
  `TmdbException` with TMDB's message, never the token.
- Models as records with init-only properties, so that fields TMDB adds can be added without breaking callers:
  synopsis, tagline, status, genres, collection, seasons, art paths and votes. `TmdbImageConfiguration.ImageUrl` builds
  the address of an image.
- `TmdbClient.HttpClientName`, to configure or replace the resilience pipeline by name.
- `AddTmdb`, from a configuration section or in code: options validated at start, `HttpClient` with the standard
  resilience pipeline.
