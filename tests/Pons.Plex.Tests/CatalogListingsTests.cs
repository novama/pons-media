using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace Pons.Plex.Tests;

public sealed class CatalogListingsTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("live-catalog-movies.json", "movie")]
    [InlineData("live-catalog-seasons.json", "season")]
    [InlineData("live-catalog-episodes.json", "episode")]
    public async Task SanitizedServerResponses_MapExistingMetadataModels(string fixture, string type)
    {
        var route = type switch
        {
            "movie" => "sections/7/all",
            "season" => "metadata/10/children",
            _ => "metadata/10/allLeaves",
        };
        using var handler = new RecordedPlexHandler().Route(HttpMethod.Get,
            $"/proxy/library/{route}?X-Plex-Container-Start=0&X-Plex-Container-Size=50&includeGuids=1", fixture);
        using var http = new HttpClient(handler);
        var client = Client(http);
        var page = type switch
        {
            "movie" => await client.QuerySectionItemsAsync(7, new() { IncludeGuids = true }, Token),
            "season" => await client.GetChildrenAsync("10", new() { IncludeGuids = true }, Token),
            _ => await client.GetAllLeavesAsync("10", new() { IncludeGuids = true }, Token),
        };

        page.TotalSize.ShouldBeGreaterThanOrEqualTo(page.Items.Count);
        page.Items.ShouldNotBeEmpty();
        page.Items.ShouldAllBe(item => item.Type == type);
        if (type != "season")
        {
            page.Items.ShouldAllBe(item => item.ExternalId("tmdb") != null);
        }
        if (type == "episode")
        {
            page.Items.ShouldAllBe(item => item.ParentIndex != null && item.Index != null && item.GrandparentTitle != null);
            page.Items.ShouldAllBe(item => item.ExternalId("tvdb") != null);
        }
    }

    [Fact]
    public async Task Leaves_DefaultQuery_OmitsCatalogIdsAndType()
    {
        using var handler = new RecordedPlexHandler();
        using var http = new HttpClient(handler);

        await Client(http).GetAllLeavesAsync("10", cancellationToken: Token);

        handler.Requests.ShouldHaveSingleItem().RequestUri!.PathAndQuery.ShouldBe(
            "/proxy/library/metadata/10/allLeaves?X-Plex-Container-Start=0&X-Plex-Container-Size=50");
    }

    [Theory]
    [InlineData(PlexMetadataType.Movie, 1)]
    [InlineData(PlexMetadataType.Show, 2)]
    [InlineData(PlexMetadataType.Season, 3)]
    [InlineData(PlexMetadataType.Episode, 4)]
    public async Task SectionQuery_SendsNumericTypeAndPaging_WithExternalIds(PlexMetadataType type, int number)
    {
        using var handler = new RecordedPlexHandler().Route(HttpMethod.Get,
            $"/proxy/library/sections/7/all?X-Plex-Container-Start=10&X-Plex-Container-Size=2&includeGuids=1&type={number}",
            "catalog-movies.json");
        using var http = new HttpClient(handler);
        IPlexClient client = Client(http);

        var page = await client.QuerySectionItemsAsync(7,
            new PlexSectionItemsQuery { Start = 10, Size = 2, IncludeGuids = true, Type = type }, Token);

        (page.Offset, page.TotalSize).ShouldBe((10, 12));
        page.Items.Count.ShouldBe(2);
        page.Items[0].ExternalId("tmdb").ShouldBe("100");
        page.Items[0].ExternalId("imdb").ShouldBe("tt0000100");
        page.Items[1].Guids.ShouldBeEmpty(); // Unmatched items remain useful without catalog ids.
        handler.Requests.ShouldHaveSingleItem().Options.TryGetValue(PlexRequestOptions.MutatesState, out _).ShouldBeFalse();
    }

    [Fact]
    public async Task LegacyAndDefaultSectionQuery_SendIdenticalRequests()
    {
        using var handler = new RecordedPlexHandler();
        using var http = new HttpClient(handler);
        var client = Client(http);

        await client.GetSectionItemsAsync(7, cancellationToken: Token);
        await client.QuerySectionItemsAsync(7, new PlexSectionItemsQuery(), Token);

        handler.Requests.Select(request => request.RequestUri!.PathAndQuery).ShouldBe([
            "/proxy/library/sections/7/all?X-Plex-Container-Start=0&X-Plex-Container-Size=50",
            "/proxy/library/sections/7/all?X-Plex-Container-Start=0&X-Plex-Container-Size=50"]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChildrenAndLeaves_ReadEpisodeIdentityAndHierarchy(bool leaves)
    {
        var suffix = leaves ? "allLeaves" : "children";
        using var handler = new RecordedPlexHandler().Route(HttpMethod.Get,
            $"/proxy/library/metadata/show%2Fkey%20%3F/{suffix}?X-Plex-Container-Start=10&X-Plex-Container-Size=2&includeGuids=1",
            "catalog-episodes.json");
        using var http = new HttpClient(handler);
        IPlexClient client = Client(http);
        var query = new PlexItemsQuery { Start = 10, Size = 2, IncludeGuids = true };

        var page = leaves
            ? await client.GetAllLeavesAsync("show/key ?", query, Token)
            : await client.GetChildrenAsync("show/key ?", query, Token);

        (page.Offset, page.TotalSize).ShouldBe((10, 11));
        var episode = page.Items.ShouldHaveSingleItem();
        (episode.Type, episode.ParentIndex, episode.Index, episode.GrandparentTitle)
            .ShouldBe(("episode", (int?)2, (int?)3, "Example Show"));
        (episode.ParentRatingKey, episode.GrandparentRatingKey).ShouldBe(("20", "10"));
        (episode.ExternalId("tvdb"), episode.ExternalId("tmdb")).ShouldBe(("300", "200"));
        handler.Requests.ShouldHaveSingleItem().Options.TryGetValue(PlexRequestOptions.MutatesState, out _).ShouldBeFalse();
    }

    [Fact]
    public async Task ShowChildren_ReturnSeasons()
    {
        using var handler = new RecordedPlexHandler().Route(HttpMethod.Get,
            "/proxy/library/metadata/10/children?X-Plex-Container-Start=0&X-Plex-Container-Size=50", "catalog-seasons.json");
        using var http = new HttpClient(handler);

        var page = await Client(http).GetChildrenAsync("10", cancellationToken: Token);

        var season = page.Items.ShouldHaveSingleItem();
        (season.Type, season.Index, season.ParentRatingKey).ShouldBe(("season", (int?)2, "10"));
    }

    [Theory]
    [InlineData("section")]
    [InlineData("children")]
    [InlineData("allLeaves")]
    public async Task EmptyAndUnknownListings_ReturnEmptyPages(string operation)
    {
        using var handler = new RecordedPlexHandler();
        using var http = new HttpClient(handler);
        var client = Client(http);
        var missing = await Invoke(client, operation, 9, 3);
        missing.Items.ShouldBeEmpty();
        (missing.Offset, missing.TotalSize).ShouldBe((9, 0));

        handler.Answer(HttpMethod.Get, handler.Requests[0].RequestUri!.PathAndQuery, HttpStatusCode.OK,
            """{"MediaContainer":{"offset":9,"totalSize":0,"size":0,"Metadata":[]}}""");
        var empty = await Invoke(client, operation, 9, 3);
        empty.Items.ShouldBeEmpty();
        (empty.Offset, empty.TotalSize).ShouldBe((9, 0));
    }

    [Theory]
    [InlineData("section")]
    [InlineData("children")]
    [InlineData("allLeaves")]
    public async Task MissingPagination_FollowsExistingCountFallback(string operation)
    {
        using var handler = new RecordedPlexHandler();
        using var http = new HttpClient(handler);
        var client = Client(http);
        await Invoke(client, operation, 9, 3);
        handler.Answer(HttpMethod.Get, handler.Requests[0].RequestUri!.PathAndQuery, HttpStatusCode.OK,
            """{"MediaContainer":{"Metadata":[{"ratingKey":"1"}]}}""");

        var page = await Invoke(client, operation, 9, 3);

        (page.Offset, page.TotalSize).ShouldBe((9, 1));
    }

    [Theory]
    [InlineData("section", -1, 50)]
    [InlineData("section", 0, 0)]
    [InlineData("section", 0, -1)]
    [InlineData("children", -1, 50)]
    [InlineData("children", 0, 0)]
    [InlineData("children", 0, -1)]
    [InlineData("allLeaves", -1, 50)]
    [InlineData("allLeaves", 0, 0)]
    [InlineData("allLeaves", 0, -1)]
    public async Task InvalidPage_ThrowsBeforeSending(string operation, int start, int size)
    {
        using var handler = new RecordedPlexHandler();
        using var http = new HttpClient(handler);
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => Invoke(Client(http), operation, start, size));
        handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task InvalidItemKey_ThrowsBeforeSending(string? key)
    {
        using var handler = new RecordedPlexHandler();
        using var http = new HttpClient(handler);
        var client = Client(http);
        await Should.ThrowAsync<ArgumentException>(() => client.GetChildrenAsync(key!, cancellationToken: Token));
        await Should.ThrowAsync<ArgumentException>(() => client.GetAllLeavesAsync(key!, cancellationToken: Token));
        handler.Requests.ShouldBeEmpty();
    }

    [Fact]
    public async Task InvalidSectionQuery_ThrowsBeforeSending()
    {
        using var handler = new RecordedPlexHandler();
        using var http = new HttpClient(handler);
        var client = Client(http);
        await Should.ThrowAsync<ArgumentNullException>(() => client.QuerySectionItemsAsync(1, null!, Token));
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.QuerySectionItemsAsync(-1, new(), Token));
        foreach (var type in new[] { -1, 0, 5 })
        {
            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.QuerySectionItemsAsync(1,
                new PlexSectionItemsQuery { Type = (PlexMetadataType)type }, Token));
        }
        handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("section", HttpStatusCode.ServiceUnavailable)]
    [InlineData("children", HttpStatusCode.ServiceUnavailable)]
    [InlineData("allLeaves", HttpStatusCode.ServiceUnavailable)]
    [InlineData("section", HttpStatusCode.TooManyRequests)]
    [InlineData("children", HttpStatusCode.TooManyRequests)]
    [InlineData("allLeaves", HttpStatusCode.TooManyRequests)]
    public async Task Listings_RetainTransientReadRetries(string operation, HttpStatusCode failure)
    {
        var path = operation == "section" ? "sections/7/all" : $"metadata/10/{operation}";
        using var handler = new RecordedPlexHandler().Answer(HttpMethod.Get,
            $"/proxy/library/{path}?X-Plex-Container-Start=0&X-Plex-Container-Size=50&includeGuids=1", failure);
        var services = new ServiceCollection();
        services.AddPlex(Configure);
        services.AddHttpClient(PlexClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(PlexClient.HttpClientName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.UseJitter = false;
            options.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();

        var error = await Should.ThrowAsync<PlexException>(() => Invoke(provider.GetRequiredService<IPlexClient>(), operation));

        error.StatusCode.ShouldBe(failure);
        handler.Requests.Count.ShouldBe(2);
        handler.Requests.ShouldAllBe(request => request.Method == HttpMethod.Get);
        foreach (var request in handler.Requests)
        {
            request.Options.TryGetValue(PlexRequestOptions.MutatesState, out _).ShouldBeFalse();
        }
    }

    internal static Task<PlexPage<PlexMetadata>> Invoke(IPlexClient client, string operation, int start = 0, int size = 50) =>
        operation switch
        {
            "section" => client.QuerySectionItemsAsync(7, new() { Start = start, Size = size, IncludeGuids = true }, Token),
            "children" => client.GetChildrenAsync("10", new() { Start = start, Size = size, IncludeGuids = true }, Token),
            _ => client.GetAllLeavesAsync("10", new() { Start = start, Size = size, IncludeGuids = true }, Token),
        };

    private static PlexClient Client(HttpClient http)
    {
        var options = new PlexOptions();
        Configure(options);
        return new PlexClient(http, Options.Create(options));
    }

    private static void Configure(PlexOptions options)
    {
        options.BaseAddress = new Uri("https://plex.test/proxy/");
        options.Token = "test-token";
        options.ClientIdentifier = "tests";
        options.Product = "Tests";
    }
}
