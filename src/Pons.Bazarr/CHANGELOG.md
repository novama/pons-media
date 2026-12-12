# Changelog

## [Unreleased]

- Add bounded read-only movie and episode subtitle-blacklist operations and typed entries.
- Document the sampled upstream bounded movie-blacklist HTTP 500 without adding an unbounded fallback.

- Add read-only subtitle-history statistics with validated filters and server-local daily dates.
- Add language-catalog and movie/series tag reads using the correct bare and enveloped response shapes.
- Expose nullable language enabled state and preserve extension fields in statistics/tag models.
- Add offline contract tests and package-consumer checks for the new reads.

- Document sampled read-only live checks against Bazarr 1.6.2 and their coverage limits.

- Add targeted movie/series/episode ID queries and provider status with retry information.
- Add typed movie/series filters for monitoring, missing subtitles, language profiles, audio language, tags and sorting.
- Add lazy async pagination for libraries, wanted subtitles and history with cancellation and explicit page limits.

- Add the initial read-only Bazarr client, validated options, interface and contract-fixture tests.
