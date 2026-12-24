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

- Add eager OpenSubtitlesRegistrationOptions overloads to skip Pons standard resilience while preserving enabled defaults.
- Add safe Debug operation-completion events and optional ActivitySource tracing across all async entry points.
- Add logger constructor overloads while retaining existing constructors and quiet logging defaults.
- Add local ClientInfo.About metadata generated with the API documentation from one canonical source.

### Fixed

- Prevent duplicate client pipelines and multiplied retries; reject conflicting registration settings while preserving connection-options composition.

## [1.1.0] - 2026-12-12

### Breaking changes

- The default HTTP handler no longer follows redirects, so API credentials stay on the selected host. A redirect
  response now throws OpenSubtitlesException instead of being followed. Use the canonical API and file URLs; a
  replacement primary handler must also disable redirects to keep this protection.

### Added

- Add the IOpenSubtitlesClient interface and its dependency-injection registration.
- Cover discovery, subtitle formats, all documented subtitle/feature search controls, download conversion,
  and lazy bounded subtitle enumeration with cancellation.
- Add explicit AI catalog, account, credit-package, translation, transcription, language detection,
  job-status, recent-media/activity, payment-history and authenticated file operations. They use the
  configured API host even after a VIP login, because the VIP host does not serve the AI routes. Expose the
  underspecified AI download endpoint as a documented multipart form adapter.
- Preserve rich subtitle/uploader/feature fields, login translation allowances, page sizes, download reset
  text and unspecified guessit/AI result data using source-generated JSON models.
- Document all 35 operations across the official v1.0.1 REST references and their contract limitations;
  add offline contract fixtures and request, serialization, validation and pagination tests.

### Dependencies

- Use Pons.Http for shared URI validation and response-body reading.

### Changed

- Package compatibility validation now uses the published 1.0.2 package as its baseline.
- Allow empty subtitle language selections (all languages) and searches without an identifier, matching
  the upstream optional query parameters. Validate identifiers, hashes, filter values and conversion
  settings before sending requests.

## [1.0.2] - 2026-12-08

### Breaking changes

- Incomplete account credentials now fail startup validation instead of silently using anonymous access. Supply
  both `Username` and `Password`, or remove both for anonymous access. Existing configurations with both credentials
  or neither need no credential changes.

### Added

- `OpenSubtitlesOptions.ResponseBodyTimeout`, a separate deadline for reading response bodies and subtitle files
  (30 seconds by default).
- Package compatibility validation against version 1.0.1.

### Changed

- Startup validation rejects malformed user agents, relative or non-HTTP(S) base addresses, queries or fragments,
  and invalid request intervals or body deadlines.

### Fixed

- Subtitle downloads enforce the 10 MiB limit while reading, even with missing or inaccurate length headers.
- JSON, login, logout-error and file response bodies observe the body deadline and caller cancellation.
- Every attempt, including retries, observes the shared request interval, also after replacing the resilience pipeline.
- Request pacing uses monotonic elapsed time and has deterministic clock, cancellation and concurrency tests.
- Subtitle searches reject page numbers below one instead of silently requesting the first page.

## [1.0.1] - 2026-12-07

### Changed

- Internal serialization types moved to the `Pons.OpenSubtitles.Serialization` namespace, one type per file. The public API
  is unchanged.
- The session (login, token, re-login after a refused token, logout) and the spacing of requests moved out of
  `OpenSubtitlesClient` into internal types in `Pons.OpenSubtitles.Http`. Requests now read the token and the address
  the login returned as one value, so a request can no longer pair a new token with the old address.

## [1.0.0] - 2026-12-07

This package targets .NET 10 only.

### Added

- `OpenSubtitlesClient`: `LoginAsync`, `LogoutAsync`, `GetUserInfoAsync` (the quota without spending a download),
  `GetLanguagesAsync`, `GuessFileNameAsync` (title, year, season, episode and quality from a file name),
  `SearchFeaturesAsync` (movies, series and episodes with their subtitle counts), `SearchAsync`,
  `GetDownloadAsync`, `DownloadFileAsync` and `User`. Logs in
  when an account is set and follows the returned server; logs in again once on 401; paces requests.
- `OpenSubtitlesException` with `StatusCode`, `QuotaExceeded`, `QuotaResetsAt` and `LoginRefused`.
- `SubtitleSearch` and `FeatureSearch`, with the query parameters sorted and lowercased as the API requires.
- Models as records with init-only properties, so that fields the API adds can be added without breaking callers.
- `MovieHash.Compute`, the OpenSubtitles hash of a video file or stream.
- `AddOpenSubtitles`, from a configuration section or in code: options validated at start (`ApiKey` and
  `UserAgent` required), one client per application, retries for safe requests only.
