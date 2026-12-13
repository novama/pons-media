# Seerr response fixtures

`contract.json` contains authored, synthetic responses derived from Seerr v3.5.2's `seerr-api.yml` and
the release-pinned request, service and user route implementations linked in [the API notes](../../../docs/seerr-api.md).
No live server responses, credentials or private user/library details are included.

Service fixtures follow the implementation's sanitized server summaries and profile/folder/tag arrays
instead of the conflicting settings/profile schemas. Catalog results include movie, TV and person
records, decimal ratings, distinct TMDb/local IDs and standard/4K availability. Request fixtures include
season zero, a string ModifiedBy value, a zero service ID and future fields. Counts and quotas are synthetic.

Tests also author mutation payloads, HTTP failures, null lists, future state codes and streamed-body
responses. They verify client behavior without making network calls or submitting requests to a server.

JobTests author synthetic job snapshots from the pinned settings routes and schedule definitions linked
in the API notes, including cronSchedule and actual interval categories. Tests cover nullable running
state, opaque IDs, immediate action replies that still report running, malformed snapshots and no POST
replay after HTTP/network failures. No tests invoke or cancel a live job.
