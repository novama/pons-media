# Changelog

## [Unreleased]

- Add the initial Seerr client with catalog, media/request/user status, quotas and service-profile reads.
- Add explicit request creation, editing, deletion, approval, decline and retry operations.
- Add validated options, provider interface, source-generated JSON, Pons.Http composition and offline contract tests.
- Disable automatic redirects and automatic retries for mutations in the default HTTP pipeline.
- Document that Seerr answers HTTP 500, not 404, for unknown TMDb movie, series and season IDs, so those
  reads throw SeerrException instead of returning null.
