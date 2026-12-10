# Plex Media Server API notes

> [!NOTE]
> **Official reference baseline:** [Plex Media Server API specification **1.2.5**](https://developer.plex.tv/pms/),
> originally consulted on **2026-12-08**; the published version label was checked again on **2026-12-10**.
> This specification version is separate from the **Plex Media Server 1.43.6** application version used
> for the live observations below. The documentation link is rolling, not an archived snapshot.

What `Pons.Plex` relies on, and what a server did when it was called. Each fact says where it comes
from:

- **Spec**: the official [Plex Media Server API document](https://developer.plex.tv/pms/), version 1.2.5,
  read on 2026-12-08.
- **Live**: seen on a Plex Media Server 1.43.6 on Linux (API version 1.2.5) on 2026-12-08; the responses
  recorded then are in `tests/Pons.Plex.Tests/Responses`.

## Access

| Fact | Source |
| --- | --- |
| The server listens on port 32400 of its own host; every call goes there, not to plex.tv | Spec |
| `X-Plex-Token` authenticates. Scans and metadata refreshes need the owner's or an administrator's token ([how to find it](https://support.plex.tv/articles/204059436-finding-an-authentication-token-x-plex-token/)) | Plex support |
| Clients identify themselves with `X-Plex-Client-Identifier` (a stable id), `X-Plex-Product` and `X-Plex-Version` | Spec |
| Answers are XML unless the request has `Accept: application/json` | Spec; live |
| A refused token gets 401 | Spec |

## Shape of the answers

| Fact | Source |
| --- | --- |
| Every answer is an object `MediaContainer`; its lists have capitalized names (`Directory`, `Location`, `Metadata`, `Hub`, `Media`, `Part`, `Guid`, `Genre`, `Role`...) and its fields camel case (`ratingKey`, `addedAt`) | Spec; live |
| Ids are strings: a section's `key` (`"1"`) and an item's `ratingKey` (`"1864"`) | Spec; live |
| Times are seconds since 1970 (`addedAt`, `scannedAt`); the server's `updatedAt` was `-1` | Spec; live |
| Durations are milliseconds (`duration`) | Spec; live |
| Most flags are `true`/`false`, but a section's `hidden` came as `0` | Live |
| `librarySectionID` is spelled with `ID` in capitals | Live |

## Library sections: `GET /library/sections/all`

| Fact | Source |
| --- | --- |
| Each section (`Directory`) has `key`, `type` (`movie`, `show`, `artist`, `photo`), `title`, `agent`, `scanner`, `language`, `uuid`, `refreshing`, `scannedAt` and its folders in `Location` (`id`, `path`) | Spec; live |
| A folder path is the server's own (`/data/movies` on Linux, `D:\Movies` on Windows); to know which section a file belongs to, compare it with these paths | Spec; live |

## Scans and refreshes

| Fact | Source |
| --- | --- |
| `POST /library/sections/{id}/refresh` scans a section; `path=` limits the scan to one folder, `force=1` refreshes metadata of items already there | Spec |
| Server 1.43.6 accepted both `POST` and `GET` for it and answered 200 with an empty body; older servers are documented by the community with `GET` only | Live |
| `DELETE /library/sections/{id}/refresh` cancels a scan; 200 with an empty body | Spec; live |
| A section that does not exist gets 404 | Live |
| `PUT /library/metadata/{ratingKey}/refresh` refreshes one item's metadata; 200 with an empty body | Spec; live |
| A scan of one folder finished in about a second: `refreshing` was already `false` when read 1.5 s later | Live |

## Items

| Fact | Source |
| --- | --- |
| `GET /library/sections/{id}/all` lists a section's items; `X-Plex-Container-Start` and `X-Plex-Container-Size` (as query parameters) page it, and the answer carries `offset`, `size` and `totalSize` | Spec; live |
| `GET /library/metadata/{ratingKey}` gives one item with its people, genres, `Media` and `Part` (with `file` and `size`); an unknown key gets 404 | Spec; live |
| An item's `guid` is the Plex id (`plex://movie/5d77...`); the ids of other catalogs are in the `Guid` list as `imdb://tt0134273`, `tmdb://8224`, `tvdb://2249` | Live |
| A show has `leafCount` (episodes) and `childCount` (seasons) | Spec; live |

## Search: `GET /hubs/search`

| Fact | Source |
| --- | --- |
| `query`, with optional `sectionId` and `limit` (items per hub); the answer has one `Hub` per kind (movie, show, episode, actor, collection, genre...), 17 of them, empty ones included | Spec; live |
| Movies and shows come in `Metadata`; tags (actors, collections) come in `Directory`, with their name in `tag` instead of `title`, and a `key` that lists the items carrying them | Live |
| The query matches inside words: `star` found *Stargate* | Live |
