# Pons.Plex client guide

A small, resilient client for the [Plex Media Server API](https://developer.plex.tv/pms/):

- the identity and setup of the server;
- the library sections with their folders, and which section a path belongs to (`PlexLibrarySection.Contains`);
- a scan of a whole section or of one folder of it, and its cancellation;
- section items page by page, optionally with external ids and video-type filtering;
- seasons/episodes through item children and all leaves, plus item details and metadata refresh;
- search across every section or one.

How it works:

- Built on `IHttpClientFactory` with the standard resilience pipeline of `Microsoft.Extensions.Http.Resilience`
  (Polly): transient reads retry with backoff on 429, 5xx and timeouts; circuit breaking and attempt/total timeouts
  still apply. Mutations are not automatically retried. A section scan falls back from POST to GET only after
  HTTP 405; this legacy GET submits work and is explicitly non-retryable in the default pipeline.
- Asks for JSON, sends the token and the client identification headers (`X-Plex-Client-Identifier`,
  `X-Plex-Product`, `X-Plex-Version`) with every request.
- `System.Text.Json` source generation: no reflection over the models.
- An item that does not exist is `null`; any other error throws `PlexException`, never with the token.

It covers what is listed above, not the whole API (no plex.tv sign-in, playback, transcoding, playlists, collections
or users).

## Use

```csharp
builder.Services.AddPlex(builder.Configuration, "Plex");

var plex = app.Services.GetRequiredService<PlexClient>();
var identity = await plex.GetIdentityAsync();                       // version and machine id

var sections = await plex.GetLibrarySectionsAsync();
var folder = "/data/movies/Dracula (1931)";
var movies = sections.First(s => s.Contains(folder));
await plex.RefreshSectionAsync(movies.Id, folder);                 // scans only that folder

var page = await plex.GetSectionItemsAsync(movies.Id, start: 0, size: 50);
var item = await plex.GetMetadataAsync(page.Items[0].RatingKey);
var imdb = item!.ExternalId("imdb");                                // tt0021814
var hubs = await plex.SearchAsync("dracula");
```

```json
{
  "Plex": {
    "BaseAddress": "http://192.168.1.10:32400/",
    "Token": "",
    "ClientIdentifier": "a GUID generated once for this installation",
    "Product": "MyApp",
    "Version": "1.0.0"
  }
}
```

The token is the `X-Plex-Token` of an account with access to the server; calls that change the server, such as a
scan, need the owner's or an administrator's. Plex explains how to find it in
[Finding an authentication token](https://support.plex.tv/articles/204059436-finding-an-authentication-token-x-plex-token/).
Keep it out of files in a repository: user secrets, environment variables (`Plex__Token`) or a secret store. The
options are validated when the host starts.

`RefreshSectionAsync` uses `POST`, as the published API document says (Plex Media Server 1.43 accepts it); a server
that answers 405 to it is asked again with `GET`, as older servers expect.

`PlexLibrarySection.Contains(path)` treats both separators alike and ignores letter case. For a case-sensitive
server, use `Contains(path, caseSensitive: true)`. The comparison follows the server's paths, independently of the
operating system running your application. Root library folders such as `/` and `C:\` are supported.

Search results group items by kind. Besides movies, shows and episodes they can hold tags, such as actors and
collections: such an item has `Type` `tag`, its name in `Title`, and in `Key` the path that lists the items that
carry it.

## Build a movie index by catalog id

Use `QuerySectionItemsAsync` with `IncludeGuids=true` to obtain external ids in the same requests as
the listing. The existing `GetSectionItemsAsync` retains its request shape. This helper assumes a movie
section id obtained from `GetLibrarySectionsAsync`; it does not rely on localized titles or call metadata
once per item. Keep a list per id because several Plex items may share one catalog identity.

```csharp
using Pons.Plex;

static async Task<Dictionary<string, List<PlexMetadata>>> BuildMovieIndexAsync(
    IPlexClient plex, int sectionId, CancellationToken cancellationToken)
{
    var index = new Dictionary<string, List<PlexMetadata>>(StringComparer.Ordinal);
    var start = 0;
    while (true)
    {
        var page = await plex.QuerySectionItemsAsync(sectionId, new PlexSectionItemsQuery
        {
            Start = start,
            Size = 200,
            IncludeGuids = true,
            Type = PlexMetadataType.Movie,
        }, cancellationToken);

        foreach (var item in page.Items)
        {
            if (item.ExternalId("tmdb") is not { } id)
            {
                continue; // Keep unmatched items separately if they matter to the application.
            }
            if (!index.TryGetValue(id, out var matches))
            {
                matches = [];
                index.Add(id, matches);
            }
            matches.Add(item);
        }

        if (page.Items.Count == 0)
        {
            break;
        }
        var next = checked(page.Offset + page.Items.Count);
        if (next <= start)
        {
            throw new InvalidOperationException("Plex pagination did not advance.");
        }
        if (next >= page.TotalSize)
        {
            break;
        }
        start = next;
    }
    return index;
}
```

An absent TMDB id does not prove the movie is missing. `ExternalId("imdb")` and `ExternalId("tvdb")`
read other catalog ids when supplied. Changes during paging can affect the result; use an application
refresh strategy when a consistent index matters. The library adds no cache.

## List seasons and episodes

The following assumes an `IPlexClient plex`, a show `ratingKey`, a show `sectionId` and a cancellation token:

```csharp
var query = new PlexItemsQuery { Start = 0, Size = 100, IncludeGuids = true };
var seasons = await plex.GetChildrenAsync(ratingKey, query, cancellationToken);
var episodes = await plex.GetAllLeavesAsync(ratingKey, query, cancellationToken);
var sectionEpisodes = await plex.QuerySectionItemsAsync(sectionId, new PlexSectionItemsQuery
{
    Size = 100,
    IncludeGuids = true,
    Type = PlexMetadataType.Episode,
}, cancellationToken);
```

Call `GetChildrenAsync` with a season key to get that season's episodes. Every result is one page;
advance `Start` using the returned offset and item count as in the movie helper. `ParentIndex` is the
season number, `Index` the episode number (including specials where provided) and `GrandparentTitle`
the display name of the show. The episode's TMDB id is distinct from the show's TMDB id.

Unknown sections/items return an empty page. External ids may be absent; title matching is not a
replacement for a missing identifier. On the checked server the `guid` section filter matches Plex
ids but not an existing external TMDB id, so it is not exposed as an external-id lookup.

Custom `IPlexClient` implementations from 1.2.0 continue to work for their existing operations. They
must implement the new members to support these listings; their defaults throw `NotSupportedException`.

## Resilience

`AddPlex` gives the client's `HttpClient` (named `PlexClient.HttpClientName`) the standard resilience pipeline of
`Microsoft.Extensions.Http.Resilience`, with its defaults: a total timeout of 30 s, up to 3 retries with exponential
backoff and jitter for 408, 429, 5xx and network errors (honoring `Retry-After`), a circuit breaker and a timeout of
10 s per attempt.

These pipeline timeouts cover receiving the response headers. Reading each body has its own
`PlexOptions.ResponseBodyTimeout` (30 s by default). A body deadline or caller cancellation throws
`OperationCanceledException`; partially read responses are not retried. Base addresses must be absolute HTTP(S)
URLs without a query or fragment. Invalid addresses and nonpositive or unsupported body deadlines fail options
validation at startup.

Change it through the named options `<HttpClientName>-standard`:

```csharp
builder.Services.AddPlex(builder.Configuration, "Plex");
builder.Services.Configure<HttpStandardResilienceOptions>(PlexClient.HttpClientName + "-standard", options =>
{
    options.Retry.MaxRetryAttempts = 5;
    options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(1);
});
```

To replace the Pons pipeline, opt out during registration and then configure the named client:

```csharp
builder.Services.AddPlex(builder.Configuration, "Plex", registration =>
{
    registration.UseStandardResilience = false;
});
builder.Services.AddHttpClient(PlexClient.HttpClientName)
    .AddResilienceHandler("custom", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(20)));
```

This supported path does not require the experimental removal API. Application-owned policies remain
responsible for retry and hedging safety. See [resilience registration](../resilience-registration.md).

This package is not affiliated with or endorsed by Plex.


## Architecture

This package depends on the BCL-only Pons.Http foundation. Register it as usual and resolve
IPlexClient for consumer mocks or PlexClient for the concrete implementation. Both expose
the existing provider operations. The interface uses the same lifetime as the concrete client.



## Related documentation

- [API contract and coverage](../plex-api.md)
- [Resilience configuration](../resilience-registration.md)
- [Logging and tracing](../observability.md)
- [Local client metadata](../local-about.md)
