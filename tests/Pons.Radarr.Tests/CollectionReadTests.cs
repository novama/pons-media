using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Radarr.Tests;

public sealed class CollectionReadTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("all", "/proxy/api/v3/collection")]
    [InlineData("tmdb", "/proxy/api/v3/collection?tmdbId=900")]
    [InlineData("single", "/proxy/api/v3/collection/4")]
    public async Task Collections_ReadMembershipAndPreserveProviderFields(string operation, string route)
    {
        var fixture = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Responses", "Collection.json"), Token);
        using var handler = new Handler(operation == "single" ? fixture : "[" + fixture + "]");
        using var http = new HttpClient(handler);
        IRadarrClient client = Create(http);

        var collection = operation == "single"
            ? (await client.GetCollectionAsync(4, Token))!
            : (await client.GetCollectionsAsync(operation == "tmdb" ? 900 : null, Token)).Single();

        collection.Id.ShouldBe(4);
        collection.TmdbId.ShouldBe(900);
        collection.MissingMovies.ShouldBe(1);
        collection.MinimumAvailability.ShouldBe("futureAvailability");
        collection.Tags.ShouldBe([3]);
        collection.SearchOnAdd.ShouldBeTrue();
        collection.Images.Single().AdditionalData["futureImage"].GetBoolean().ShouldBeTrue();
        collection.AdditionalData["futureCollection"].GetString().ShouldBe("preserved");
        collection.Movies.Count.ShouldBe(3);
        collection.Movies[0].TmdbId.ShouldBe(901);
        collection.Movies[0].IsExisting.ShouldBeTrue();
        collection.Movies[0].Ratings!.Value.GetProperty("tmdb").GetProperty("value").GetDouble().ShouldBe(7.5);
        collection.Movies[0].AdditionalData["futureMember"].GetInt32().ShouldBe(7);
        collection.Movies[1].Images.ShouldBeEmpty();
        collection.Movies[1].Genres.ShouldBeEmpty();
        collection.Movies[1].IsExisting.ShouldBeFalse();
        collection.Movies[2].IsExcluded.ShouldBeTrue();
        handler.Path.ShouldBe(route);
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"images\":null,\"movies\":null,\"tags\":null}")]
    public async Task Collection_AbsentAndNullListsAreEmpty(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var collection = (await Create(http).GetCollectionAsync(4, Token))!;

        collection.Images.ShouldBeEmpty();
        collection.Movies.ShouldBeEmpty();
        collection.Tags.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidCollectionIdentifiers_AreRejectedBeforeHttp(int id)
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentOutOfRangeException>(() => client.GetCollectionAsync(id, Token));
        Should.Throw<ArgumentOutOfRangeException>(() => client.GetCollectionsAsync(id, Token));

        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public async Task CollectionNotFound_IsNullOnlyForSingleRead()
    {
        using var handler = new Handler("private-body", HttpStatusCode.NotFound);
        using var http = new HttpClient(handler);
        var client = Create(http);

        (await client.GetCollectionAsync(4, Token)).ShouldBeNull();
        var error = await Should.ThrowAsync<RadarrException>(() => client.GetCollectionsAsync(900, Token));

        error.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("not JSON")]
    public async Task InvalidCollectionList_ThrowsAndDisposes(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<RadarrException>(() => Create(http).GetCollectionsAsync(cancellationToken: Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task UnmatchedTmdbCollection_ReturnsEmptyArray()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        (await Create(http).GetCollectionsAsync(900, Token)).ShouldBeEmpty();
    }

    [Fact]
    public async Task CollectionRead_PropagatesCancellation()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();

        await Should.ThrowAsync<OperationCanceledException>(() => Create(http).GetCollectionsAsync(cancellationToken: cancelled.Token));

        handler.Calls.ShouldBe(0);
    }

    private static RadarrClient Create(HttpClient http) => new(http, Options.Create(new RadarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private sealed class Handler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal string? Path { get; private set; }
        internal int Calls { get; private set; }
        internal bool Disposed { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            request.Method.ShouldBe(HttpMethod.Get);
            request.Content.ShouldBeNull();
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            request.Headers.Accept.Single().MediaType.ShouldBe("application/json");
            Calls++;
            Path = request.RequestUri!.PathAndQuery;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new TrackedContent(body, () => Disposed = true) });
        }
    }

    private sealed class TrackedContent(string body, Action onDispose) : StringContent(body)
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                onDispose();
            }
            base.Dispose(disposing);
        }
    }
}
