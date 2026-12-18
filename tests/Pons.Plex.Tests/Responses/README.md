# Plex Media Server responses for the tests

Recorded from a real Plex Media Server 1.43.6 (API version 1.2.5) on Linux, with
`Accept: application/json`. Changes made to every file:

1. The server name is `Pons Test Server`, the machine id is `0123456789abcdef0123456789abcdef01234567`
   and the country is `usa`.
2. Folders start with `/data/library/` or `/data/discs/`, and section UUIDs are made up.
3. Left out: the owner's account name, the list of owner features, the certificate and diagnostics
   flags, and what was watched (`viewCount`, `lastViewedAt`, `viewOffset`, `userRating`, `skipCount`).
4. `sections.json` leaves out one section of the server.

| File | Answer to |
| --- | --- |
| `identity.json` | `GET /identity` |
| `server-info.json` | `GET /` |
| `sections.json` | `GET /library/sections/all` |
| `section-1-page.json` | `GET /library/sections/1/all?X-Plex-Container-Start=0&X-Plex-Container-Size=3` |
| `section-4-page.json` | `GET /library/sections/4/all?X-Plex-Container-Start=0&X-Plex-Container-Size=2` |
| `metadata-1864.json` | `GET /library/metadata/1864` (a movie) |
| `metadata-5555.json` | `GET /library/metadata/5555` (a show) |
| `hubs-search-star.json` | `GET /hubs/search?query=star&limit=3` (movies, a collection and actors) |
| `hubs-search-angry-section-1.json` | `GET /hubs/search?query=angry&sectionId=1&limit=2` |

On that server, `POST`, `PUT` and `DELETE` on the refresh calls answered 200 with an empty body,
and `GET /library/sections/{id}/refresh` was also accepted.

## Catalog and hierarchy listings

`catalog-movies.json`, `catalog-seasons.json` and `catalog-episodes.json` are authored contract fixtures.
They exercise numeric type filters, page offsets, absent catalog ids and episode hierarchy without
implying that synthetic identifiers were returned by a server.

`live-catalog-movies.json`, `live-catalog-seasons.json` and `live-catalog-episodes.json` are sanitized
responses from Plex Media Server 1.43.6 for section `all?includeGuids=1&type=1`, item `children` and
item `allLeaves`, respectively, with explicit pagination. Only the first two metadata entries are kept.
Titles and local rating/parent keys are replaced; media paths, server identifiers, account/watch state,
artwork and unrelated fields are omitted. External catalog ids and season/episode numbers retain their
wire representation. The retained `totalSize` describes the source page, not the trimmed fixture length.
