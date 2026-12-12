# Changelog

## [Unreleased]

- Add typed episode selection by series/season, episode IDs or file ID, with optional related data and conflicting-selector validation.
- Document the sampled upstream HTTP 500 for nonexistent episode-ID selections.

- Add read-only queue status, queue details and history-since operations with typed filters.
- Expose queue/history languages, custom formats and signed scores, plus queue protocol/added time and history cutoff state.

- Add read-only calendar, disk-space, custom-format and quality-definition operations with typed calendar filters.
- Expose quality-profile custom-format scores and minimum upgrade scores, preserving negative scores.
- Add calendar date/embedded-data fields and source-generated rule/storage models with extension-data preservation.
- Add offline contract tests and package-consumer checks for the new reads.

- Document sampled read-only live checks against Sonarr 4.0.20.3014 and their coverage limits.

- Add typed file details, per-resource and batch file reads, and embedded file metadata.
- Add missing and cutoff-unmet reads, filtered/sorted queue and history queries, and detailed download diagnostics.
- Add lazy async pagination with cancellation, bounded pages and explicit page-limit failures.

- Add the initial read-only Sonarr client, validated options, interface and contract-fixture tests.
