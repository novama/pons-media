# Plex Media Server API notes

<!-- BEGIN GENERATED API METADATA -->
`Pons.Plex` accesses paged library metadata, external catalog ids, item children and episode leaves, with search and explicit library scans and metadata refreshes.

| Item | Value |
| --- | --- |
| API | Plex Media Server API |
| Documentation | API specification 1.2.5 (rolling) |
| Last checked | 2026-12-17 |
| Capability groups | `status.read`, `library.read`, `catalog.read`, `library.scan`, `metadata.refresh` |
<!-- END GENERATED API METADATA -->

## Scope and coverage

The client exposes server identity/information, library sections, paged items, metadata and search, plus
explicit section scans, scan cancellation and metadata refreshes. Catalog listings can request external ids
and filter video kinds; child and leaf listings expose the show/season/episode hierarchy. It does not cover the entire server API. See
the [client guide](clients/plex.md) for public methods and examples. The latest reference check is
limited to the added listing routes and parameters; it is not a new review of every existing operation.

## Authentication

| Fact | Evidence |
| --- | --- |
| The server listens on port 32400 of its own host; every call goes there, not to plex.tv | Official |
| `X-Plex-Token` authenticates. Scans and metadata refreshes need the owner's or an administrator's token ([how to find it](https://support.plex.tv/articles/204059436-finding-an-authentication-token-x-plex-token/)) | Official |
| Clients identify themselves with `X-Plex-Client-Identifier` (a stable id), `X-Plex-Product` and `X-Plex-Version` | Official |
| Answers are XML unless the request has `Accept: application/json` | Official; Observed |

## Operations

### Library sections

Endpoint: `GET /library/sections/all`.

| Fact | Evidence |
| --- | --- |
| Each section (`Directory`) has `key`, `type` (`movie`, `show`, `artist`, `photo`), `title`, `agent`, `scanner`, `language`, `uuid`, `refreshing`, `scannedAt` and its folders in `Location` (`id`, `path`) | Official; Observed |
| A folder path is the server's own (`/data/movies` on Linux, `D:\Movies` on Windows); to know which section a file belongs to, compare it with these paths | Official; Observed |

### Scans and refreshes

| Fact | Evidence |
| --- | --- |
| `POST /library/sections/{id}/refresh` scans a section; `path=` limits the scan to one folder, `force=1` refreshes metadata of items already there | Official |
| Section-scan HTTP-method support can vary by server release; both `POST` and `GET` acceptance have been observed | Observed |
| `DELETE /library/sections/{id}/refresh` cancels a scan; 200 with an empty body | Official; Observed |
| A section that does not exist gets 404 | Observed |
| `PUT /library/metadata/{ratingKey}/refresh` refreshes one item's metadata; 200 with an empty body | Official; Observed |

The client attempts a section scan with POST, then falls back once to GET only after HTTP 405. The GET
fallback remains a mutation and carries an internal non-retryable marker honored by the default pipeline,
including after network failures and timeouts. Ordinary GET reads retain transient retries. A failure after
dispatch does not establish that the scan was rejected or undone; replacement pipelines own their policy.

### Items

| Fact | Evidence |
| --- | --- |
| `GET /library/sections/{id}/all` lists a section's items; `X-Plex-Container-Start` and `X-Plex-Container-Size` (as query parameters) page it, and the answer carries `offset`, `size` and `totalSize` | Official; Observed |
| `GET /library/metadata/{ratingKey}` gives one item with its people, genres, `Media` and `Part` (with `file` and `size`); an unknown key gets 404 | Official; Observed |
| An item's `guid` is the Plex id (`plex://movie/5d77...`); the ids of other catalogs are in the `Guid` list as `imdb://tt0134273`, `tmdb://8224`, `tvdb://2249` | Observed |
| A show has `leafCount` (episodes) and `childCount` (seasons) | Official; Observed |

### Catalog ids and episode listings

| Method | Endpoint | Parameters |
| --- | --- | --- |
| `GetSectionItemsAsync` | `GET /library/sections/{id}/all` | Existing `start`/`size` behavior, without additional filters |
| `QuerySectionItemsAsync` | `GET /library/sections/{id}/all` | `PlexSectionItemsQuery`: `Start`, `Size`, `IncludeGuids`, optional `Type` |
| `GetChildrenAsync` | `GET /library/metadata/{ratingKey}/children` | `PlexItemsQuery`: `Start`, `Size`, `IncludeGuids` |
| `GetAllLeavesAsync` | `GET /library/metadata/{ratingKey}/allLeaves` | The same page options; every episode below a show, one page per call |

`Type` uses `PlexMetadataType`: Movie=1, Show=2, Season=3 and Episode=4. In a show section,
Episode requests episodes directly rather than show summaries (**Official; Observed**).
`IncludeGuids=true` sends `includeGuids=1`; false omits it, preserving server defaults.
The extra ids are mapped by the existing `Guids` and `ExternalId(catalog)` members (**Client; Observed**).
The optional response flag is described by [Plexopedia](https://www.plexopedia.com/plex-media-server/api/library/tvshows/)
(**Community**) and verified with section, child and leaf responses (**Observed**).

Direct children are seasons of a show or episodes of a season; all leaves of a show are episodes.
Episode `ParentIndex`, `Index` and `GrandparentTitle` describe season, episode and show, with the
episode's own external ids in `Guid` (**Official; Observed**). Numeric catalog ids belong to the
returned entity: a TMDB episode id is not the series id (**Client**).

On the checked server, a section filter `guid=tmdb://<existing-id>` returns no items even though the
same movie's `Guid` list contains that id. Filtering with its `plex://movie/...` id returns the movie;
a nonexistent external-id control returns no items (**Observed**). External-id filtering is therefore
not exposed. Build an index from paged listings instead. This observation is not a universal server guarantee.

### Search

Endpoint: `GET /hubs/search`.

| Fact | Evidence |
| --- | --- |
| `query`, with optional `sectionId` and `limit` (items per hub); the answer has one `Hub` per kind (movie, show, episode, actor, collection, genre...), including empty hubs | Official; Observed |
| Movies and shows come in `Metadata`; tags (actors, collections) come in `Directory`, with their name in `tag` instead of `title`, and a `key` that lists the items carrying them | Observed |
| Text search can match within words: `star` can match *Stargate* | Observed |

## Models and pagination

| Fact | Evidence |
| --- | --- |
| Every answer is an object `MediaContainer`; its lists have capitalized names (`Directory`, `Location`, `Metadata`, `Hub`, `Media`, `Part`, `Guid`, `Genre`, `Role`...) and its fields camel case (`ratingKey`, `addedAt`) | Official; Observed |
| Ids are strings: a section's `key` (`"1"`) and an item's `ratingKey` (`"1864"`) | Official; Observed |
| Times use seconds since 1970 (`addedAt`, `scannedAt`); `updatedAt` can be `-1` | Official; Observed |
| Durations are milliseconds (`duration`) | Official; Observed |
| Most flags are `true`/`false`, but a section's `hidden` can be `0` | Observed |
| `librarySectionID` is spelled with `ID` in capitals | Observed |

Section-item requests use `X-Plex-Container-Start` and `X-Plex-Container-Size`; responses report `offset`,
`size` and `totalSize`. Callers request subsequent pages explicitly (**Official; Client**).
The new query records default to Start=0, Size=50 and IncludeGuids=false; section Type defaults to null.
Child/leaf queries may be omitted or null to use defaults. Section queries are required. Negative section ids
or starts, nonpositive sizes, undefined video types and empty item keys are rejected before HTTP dispatch.
An empty page ends enumeration. The client preserves the response's total and offset, falling back to the
requested start and returned count when pagination fields are absent (**Client**).

Catalog ids are optional, including for unmatched items and metadata agents that do not provide them.
An empty `Guids` list is not evidence that the item is absent from the library. Duplicate catalog ids can
refer to multiple local items. Paging does not freeze a changing library (**Client**).

## Errors and limits

| Fact | Evidence |
| --- | --- |
| A refused token gets 401 | Official |

Missing-resource handling depends on the operation: metadata reads can return null, section-item, child and leaf reads can
return an empty page, and rejected scan/refresh operations throw `PlexException` (**Client**).

## Compatibility and limitations

The API specification version is distinct from the server application version. Scan HTTP-method compatibility
can vary between server releases; observed timing and search category counts are not guarantees.

Existing custom implementations of `IPlexClient` remain compatible: the new members have default
implementations that fail with `NotSupportedException`. Implement the members to support these operations;
there is no silent per-item metadata fallback. The concrete client implements all three reads.

## Operation diagnostics

The client offers Debug completion events and optional logical-operation tracing with allowlisted fields.
Timing includes response reading and validation. These signals do not establish server-side completion
or mutation rollback. See [logging and operation tracing](observability.md) for opt-in configuration,
privacy boundaries and the default no-replay policy for unsafe HTTP methods.


The standard pipeline is enabled by default and can be skipped through the eager provider-specific
registration callback. Existing overloads retain their defaults. See [resilience registration](resilience-registration.md)
for tuning, opting out and the client/application behaviors that remain active.

## References

### Official documentation

<!-- BEGIN GENERATED API REFERENCES -->
- [API specification](https://developer.plex.tv/pms/)
- [X-Plex-Token authentication](https://support.plex.tv/articles/204059436-finding-an-authentication-token-x-plex-token/)
<!-- END GENERATED API REFERENCES -->

### Community references

- [Plexopedia: TV-show listing parameters](https://www.plexopedia.com/plex-media-server/api/library/tvshows/)
