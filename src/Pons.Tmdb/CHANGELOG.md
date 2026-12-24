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

- Add eager TmdbRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.

### Changed

- Clarify that default transient retries apply to GET reads, with unsafe HTTP methods excluded.
- Disable unsafe-method retries in the default HTTP pipeline while retaining transient read retries.

### Fixed

- Prevent duplicate client pipelines and multiplied retries; reject conflicting registration settings while preserving connection-options composition.

## [1.1.0] - 2026-12-12

### Added

- Add the ITmdbClient interface and its dependency-injection registration.
- Expand TMDB v3 coverage to 116 read-only catalog operations, including people, discovery, trending,
  collections, companies, networks, videos, reviews, watch providers, configuration and public list reads.
- Add global movie, TV and person change feeds, plus movie, TV, person, season and episode change histories.
- Add typed catalog queries, extended DTOs, typed appended resources, dynamic country maps and preservation
  of additional response fields. User/session management, account state and writes remain outside scope.
- Expose TMDB's numeric API status code separately from the HTTP status on new explicit operation failures.
- Read public lists as the live API returns them: a numeric list `id`, movie and TV items as `TmdbMediaResult`,
  and a string `id` on item status, where the OpenAPI document describes other types.

### Dependencies

- Use Pons.Http for shared URI validation and response-body reading.

### Changed

- Package compatibility validation now uses the published 1.0.2 package as its baseline.
- New explicit catalog operations throw on HTTP errors including 404 and on `success: false`, with sanitized error
  messages. Existing convenience methods retain their signatures and missing-resource behavior.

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
