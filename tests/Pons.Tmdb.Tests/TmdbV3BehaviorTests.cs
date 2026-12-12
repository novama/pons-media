using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb.Tests;

public sealed class TmdbV3BehaviorTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(0)]
    [InlineData(501)]
    public void InvalidPage_IsRejectedBeforeSending(int page)
    {
        using var handler = new ResponseHandler("{}");
        using var http = new HttpClient(handler);
        var client = Client(http);

        Should.Throw<ArgumentOutOfRangeException>(() => client.DiscoverMoviesAsync(new TmdbDiscoverMoviesQuery { Page = page }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void QueryValidation_RejectsUnsafeOrContradictoryValues()
    {
        Should.Throw<ArgumentException>(() => new TmdbDetailsQuery { AppendToResponse = "videos,,images" }.ToParameters(null));
        Should.Throw<ArgumentException>(() => new TmdbDetailsQuery { AppendToResponse = string.Join(',', Enumerable.Repeat("videos", 21)) }.ToParameters(null));
        Should.Throw<ArgumentException>(() => new TmdbChangesQuery { StartDate = new DateOnly(2026, 12, 2), EndDate = new DateOnly(2026, 12, 1) }.ToParameters(null));
        Should.Throw<ArgumentException>(() => new TmdbChangesQuery { StartDate = new DateOnly(2026, 1, 1), EndDate = new DateOnly(2026, 1, 16) }.ToParameters(null));
        Should.Throw<ArgumentException>(() => new TmdbFindQuery { ExternalSource = null! }.ToParameters(null));
        Should.Throw<ArgumentException>(() => new TmdbDiscoverMoviesQuery { SortBy = "unsupported" }.ToParameters(null));
        Should.Throw<ArgumentOutOfRangeException>(() => new TmdbDiscoverMoviesQuery { VoteAverageGte = double.NaN }.ToParameters(null));
        new TmdbChangesQuery { StartDate = new DateOnly(2026, 1, 1), EndDate = new DateOnly(2026, 1, 15) }.ToParameters(null).Count.ShouldBe(2);
    }

    [Theory]
    [InlineData("..")]
    [InlineData("one/two")]
    [InlineData("one\\two")]
    [InlineData("one\ntwo")]
    public void InvalidPathSegment_IsRejected(string value)
    {
        using var handler = new ResponseHandler("{}");
        using var http = new HttpClient(handler);

        Should.Throw<ArgumentException>(() => Client(http).GetCreditAsync(value, cancellationToken: Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task ApiErrors_KeepStatusWithoutExposingQueryOrProviderBody(HttpStatusCode status)
    {
        using var handler = new ResponseHandler("{\"status_code\":34,\"status_message\":\"private-provider-data\"}", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<TmdbException>(() => Client(http).GetMovieWithOptionsAsync(42, new TmdbDetailsQuery { Language = "private-language" }, Token));

        error.StatusCode.ShouldBe(status);
        error.ApiStatusCode.ShouldBe(34);
        error.Message.ShouldNotContain("private");
        error.Message.ShouldNotContain("/movie/42");
        error.Message.ShouldContain("/movie/{movie_id}");
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task RejectionWithHttpSuccess_StillExposesTheApiStatusCode()
    {
        using var handler = new ResponseHandler("{\"success\":false,\"status_code\":17}");
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<TmdbException>(() => Client(http).GetMovieWithOptionsAsync(42, cancellationToken: Token));

        error.StatusCode.ShouldBe(HttpStatusCode.OK);
        error.ApiStatusCode.ShouldBe(17);
    }

    [Fact]
    public async Task NonJsonError_PreservesTheHttpFailure()
    {
        using var handler = new ResponseHandler("<html>upstream proxy failure</html>", HttpStatusCode.BadGateway);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<TmdbException>(() => Client(http).GetMovieWithOptionsAsync(42, cancellationToken: Token));

        error.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        error.ApiStatusCode.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task AppendedResources_UseTypedCatalogModels()
    {
        using var handler = new ResponseHandler("""
            {"id":42,"videos":{"results":[{"id":"video-id","key":"example-key"}]},
             "recommendations":{"page":1,"results":[{"id":43,"vote_average":8.5}]},"future":{"value":7}}
            """);
        using var http = new HttpClient(handler);

        var movie = await Client(http).GetMovieWithOptionsAsync(42, new TmdbDetailsQuery
        {
            AppendToResponse = "videos,recommendations",
        }, Token);

        movie.Videos!.Results.Single().Key.ShouldBe("example-key");
        movie.Recommendations!.Results.Single().VoteAverage.ShouldBe(8.5);
        movie.AdditionalData["future"].GetProperty("value").GetInt32().ShouldBe(7);
        var roundTrip = JsonSerializer.SerializeToElement(movie, TmdbJsonContext.Default.TmdbMovie);
        roundTrip.GetProperty("future").GetProperty("value").GetInt32().ShouldBe(7);
        handler.Uri.ShouldBe("/3/movie/42?append_to_response=videos%2Crecommendations");
    }

    [Theory]
    [InlineData("{\"success\":false,\"status_message\":\"private-data\"}")]
    [InlineData("null")]
    [InlineData("not JSON")]
    [InlineData("")]
    public async Task InvalidOrRejectedResponse_ThrowsAndDisposesContent(string json)
    {
        using var handler = new ResponseHandler(json);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<TmdbException>(() => Client(http).GetMovieWithOptionsAsync(42, cancellationToken: Token));

        error.Message.ShouldNotContain("private-data");
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task WatchProviders_AcceptArbitraryRegionKeysAndUnknownFields()
    {
        using var handler = new ResponseHandler("""
            {"id":42,"results":{"CR":{"link":"https://example.test/watch","flatrate":[{"provider_id":1,"future":"kept"}]}}}
            """);
        using var http = new HttpClient(handler);

        var result = await Client(http).GetMovieWatchProvidersAsync(42, Token);

        result.Results!["CR"].Flatrate.Single().AdditionalData["future"].GetString().ShouldBe("kept");
    }

    [Fact]
    public async Task Changes_PreserveMixedValuesAfterTheResponseIsDisposed()
    {
        using var handler = new ResponseHandler("""
            {"changes":[{"key":"overview","items":[
              {"id":"one","value":"new text","original_value":{"locale":"en","text":"old text"}},
              {"id":"two","value":8.5,"original_value":null}]}]}
            """);
        using var http = new HttpClient(handler);

        var result = await Client(http).GetMovieChangesAsync(42, cancellationToken: Token);

        var items = result.Changes.Single().Items;
        items[0].Value!.Value.GetString().ShouldBe("new text");
        items[0].OriginalValue!.Value.GetProperty("locale").GetString().ShouldBe("en");
        items[1].Value!.Value.GetDouble().ShouldBe(8.5);
        items[1].OriginalValue.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task PublicList_ReadsNumericIdAndMixedMediaItems()
    {
        // Observed live on 2026-12-12: the OpenAPI document describes this id as a string.
        using var handler = new ResponseHandler("""
            {"id":8706099,"items":[{"id":550,"media_type":"movie","title":"Movie"},
              {"id":1396,"media_type":"tv","name":"Series"}]}
            """);
        using var http = new HttpClient(handler);

        var result = await Client(http).GetListAsync(8706099, cancellationToken: Token);

        result.Id.ShouldBe(8706099);
        result.Items[0].MediaType.ShouldBe("movie");
        result.Items[0].Title.ShouldBe("Movie");
        result.Items[1].MediaType.ShouldBe("tv");
        result.Items[1].Name.ShouldBe("Series");
    }

    [Fact]
    public async Task ListItemStatus_ReadsStringId()
    {
        // Observed live on 2026-12-12: the OpenAPI document describes this id as an integer.
        using var handler = new ResponseHandler("""{"id":"8706099","item_present":true}""");
        using var http = new HttpClient(handler);

        var result = await Client(http).GetListItemStatusAsync(8706099, new TmdbListItemStatusQuery { MovieId = 550 }, Token);

        result.Id.ShouldBe("8706099");
        result.ItemPresent.ShouldBe(true);
    }

    [Fact]
    public async Task Language_CanBeOverriddenOrOmittedWithoutMutatingOptions()
    {
        using var handler = new ResponseHandler("{}");
        using var http = new HttpClient(handler);
        var client = Client(http, "es-MX");

        await client.GetMovieWithOptionsAsync(42, new TmdbDetailsQuery { Language = "fr-FR", IncludeImageLanguage = "fr,en,null" }, Token);
        handler.Uri.ShouldBe("/3/movie/42?include_image_language=fr%2Cen%2Cnull&language=fr-FR");
        await client.GetMovieWithOptionsAsync(42, new TmdbDetailsQuery { UseDefaultLanguage = false }, Token);
        handler.Uri.ShouldBe("/3/movie/42");
        await client.GetMovieWithOptionsAsync(42, cancellationToken: Token);
        handler.Uri.ShouldBe("/3/movie/42?language=es-MX");
    }

    private static TmdbClient Client(HttpClient http, string? language = null) =>
        new(http, Options.Create(new TmdbOptions { AccessToken = "app-token", Language = language }));

    private sealed class ResponseHandler(string response, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal string? Uri { get; private set; }
        internal bool Disposed { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            Uri = request.RequestUri!.PathAndQuery;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new TrackedContent(response, () => Disposed = true) });
        }
    }

    private sealed class TrackedContent(string response, Action onDispose) : StringContent(response)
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
