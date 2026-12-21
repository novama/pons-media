using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace Pons.Omdb.Tests;

public sealed class ClientTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;
    private static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Responses", name + ".json"));

    [Fact]
    public async Task Search_EscapesQueryAndReadsExactlyOnePage()
    {
        using var handler = new RecordedHandler(Fixture("Search"));
        using var http = new HttpClient(handler);

        var page = await Create(http).SearchAsync(new OmdbSearchQuery
        {
            Title = "Title & año? /",
            Type = OmdbMediaType.Series,
            Year = 2001,
            Page = 2,
        }, Token);

        handler.Calls.ShouldBe(1);
        handler.Path.ShouldBe("/proxy/");
        handler.Query["s"].ShouldBe("Title & año? /");
        handler.Query["type"].ShouldBe("series");
        handler.Query["y"].ShouldBe("2001");
        handler.Query["page"].ShouldBe("2");
        handler.Query["apikey"].ShouldBe("synthetic+key&value");
        handler.Query["r"].ShouldBe("json");
        handler.Query.Count.ShouldBe(6);
        page.Page.ShouldBe(2);
        page.TotalResults.ShouldBe(12);
        page.Results.Count.ShouldBe(2);
        page.Results[0].ImdbId.ShouldBe("tt1234567");
        page.Results[0].Poster.ShouldBeNull();
        page.Results[1].Year.ShouldBe("2001–2008");
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Search_OmitsOptionalFiltersAndPreservesUnknownType()
    {
        using var handler = new RecordedHandler(
            """{"Search":[{"Title":"Example","imdbID":"tt123456789","Type":"futureType"}],"totalResults":1,"Response":"True"}""");
        using var http = new HttpClient(handler);

        var page = await Create(http).SearchAsync(new OmdbSearchQuery { Title = "Example", Page = 100 }, Token);

        handler.Query.ContainsKey("type").ShouldBeFalse();
        handler.Query.ContainsKey("y").ShouldBeFalse();
        handler.Query["page"].ShouldBe("100");
        page.Results.Single().Type.ShouldBe("futureType");
    }

    [Theory]
    [InlineData("id")]
    [InlineData("title")]
    public async Task Details_MapUnavailableTextAndKeepProviderFormatting(string operation)
    {
        using var handler = new RecordedHandler(Fixture("Title"));
        using var http = new HttpClient(handler);
        var client = Create(http);

        var title = operation == "id"
            ? await client.GetByImdbIdAsync("tt1234567", new OmdbDetailsQuery { Plot = OmdbPlot.Full }, Token)
            : await client.GetByTitleAsync(new OmdbTitleQuery
            {
                Title = "Example Series",
                Year = 2001,
                Type = OmdbMediaType.Series,
                Plot = OmdbPlot.Full,
            }, Token);

        title.ShouldNotBeNull();
        title.ImdbId.ShouldBe("tt1234567");
        title.Year.ShouldBe("2001–2008");
        title.Released.ShouldBe("12 Jan 2001");
        title.Runtime.ShouldBe("45 min");
        title.Director.ShouldBeNull();
        title.Rated.ShouldBeNull();
        title.Poster.ShouldBeNull();
        title.Metascore.ShouldBeNull();
        title.ImdbRating.ShouldBe("8.2");
        title.ImdbVotes.ShouldBe("12,345");
        title.TotalSeasons.ShouldBe("7");
        title.Ratings.Single().Value.ShouldBe("85%");
        handler.Query["plot"].ShouldBe("full");
        handler.Query.ContainsKey(operation == "id" ? "i" : "t").ShouldBeTrue();
        handler.Query.ContainsKey(operation == "id" ? "t" : "i").ShouldBeFalse();
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("tt12345678")]
    [InlineData("tt123456789")]
    public async Task ImdbId_DoesNotAssumeFixedWidth(string id)
    {
        using var handler = new RecordedHandler(
            "{\"Title\":\"Example\",\"imdbID\":\"" + id + "\",\"Response\":\"True\"}");
        using var http = new HttpClient(handler);

        (await Create(http).GetByImdbIdAsync(id, cancellationToken: Token))!.ImdbId.ShouldBe(id);

        handler.Query["plot"].ShouldBe("short");
    }

    [Fact]
    public async Task TitleLookup_DefaultsToShortAndOmitsFilters()
    {
        using var handler = new RecordedHandler(Fixture("Title"));
        using var http = new HttpClient(handler);

        await Create(http).GetByTitleAsync(new OmdbTitleQuery { Title = "Example" }, Token);

        handler.Query["plot"].ShouldBe("short");
        handler.Query.ContainsKey("y").ShouldBeFalse();
        handler.Query.ContainsKey("type").ShouldBeFalse();
    }

    [Theory]
    [InlineData("search", "Movie not found!")]
    [InlineData("id", "Movie not found!")]
    [InlineData("title", "Series not found!")]
    [InlineData("title", "Episode not found!")]
    public async Task ExplicitNotFound_IsTheOnlyAbsenceResult(string operation, string message)
    {
        using var handler = new RecordedHandler("{\"Response\":\"False\",\"Error\":\"" + message + "\"}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        if (operation == "search")
        {
            var page = await client.SearchAsync(new OmdbSearchQuery { Title = "Missing", Page = 3 }, Token);
            page.Page.ShouldBe(3);
            page.TotalResults.ShouldBe(0);
            page.Results.ShouldBeEmpty();
        }
        else
        {
            var result = operation == "id" ? await client.GetByImdbIdAsync("tt1234567", cancellationToken: Token) :
                await client.GetByTitleAsync(new OmdbTitleQuery { Title = "Missing" }, Token);
            result.ShouldBeNull();
        }
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, "Invalid API key!", "AuthenticationFailed")]
    [InlineData(HttpStatusCode.OK, "No API key provided.", "AuthenticationFailed")]
    [InlineData(HttpStatusCode.OK, "Request limit reached!", "QuotaExceeded")]
    [InlineData(HttpStatusCode.OK, "Too many results.", "SearchTooBroad")]
    [InlineData(HttpStatusCode.OK, "private-search-and-key", "ProviderError")]
    [InlineData(HttpStatusCode.Unauthorized, "Invalid API key!", "AuthenticationFailed")]
    [InlineData(HttpStatusCode.Unauthorized, "Request limit reached!", "QuotaExceeded")]
    [InlineData(HttpStatusCode.Forbidden, "No API key provided.", "AuthenticationFailed")]
    [InlineData(HttpStatusCode.TooManyRequests, "Daily request limit reached!", "QuotaExceeded")]
    public async Task ProviderRejections_PreserveSafeCodeWithoutExposingProviderText(
        HttpStatusCode status, string message, string code)
    {
        foreach (var operation in new[] { "search", "id", "title" })
        {
            using var handler = new RecordedHandler("{\"Response\":\"False\",\"Error\":\"" + message + "\"}", status);
            using var http = new HttpClient(handler);

            var error = await Should.ThrowAsync<OmdbException>(() => Invoke(Create(http), operation, Token));

            error.ErrorCode.ShouldBe(code);
            error.StatusCode.ShouldBe(status);
            error.Message.ShouldNotContain(message);
            error.InnerException.ShouldBeNull();
            handler.Disposed.ShouldBeTrue();
        }
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.TemporaryRedirect)]
    public async Task HttpFailure_IsNotTitleAbsence(HttpStatusCode status)
    {
        using var handler = new RecordedHandler("private-body", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<OmdbException>(() =>
            Create(http).GetByImdbIdAsync("tt1234567", cancellationToken: Token));

        error.StatusCode.ShouldBe(status);
        error.ErrorCode.ShouldBeNull();
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("<html>private-body</html>")]
    [InlineData("""{"Response":"False","Error":"private-body"}""")]
    [InlineData("""{"Response":"True","Error":"Invalid API key!"}""")]
    [InlineData("""{"Response":"False","Error":"Movie not found!"}""")]
    [InlineData("oversized")]
    public async Task UnclassifiedUnauthorized_PreservesStatusWithoutExposingBody(string body)
    {
        if (body == "oversized")
        {
            body = """{"Response":"False","Error":"Invalid API key!"}""" + new string(' ', 4096);
        }
        using var handler = new RecordedHandler(body, HttpStatusCode.Unauthorized);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<OmdbException>(() => Invoke(Create(http), "id", Token));

        error.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        error.ErrorCode.ShouldBeNull();
        error.InnerException.ShouldBeNull();
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("search", "{}")]
    [InlineData("search", "null")]
    [InlineData("search", "")]
    [InlineData("search", "not-json")]
    [InlineData("search", "{\"Response\":\"True\",\"totalResults\":\"1\"}")]
    [InlineData("search", "{\"Response\":\"True\",\"Search\":[],\"totalResults\":\"1\"}")]
    [InlineData("search", "{\"Response\":\"True\",\"Search\":[null],\"totalResults\":\"1\"}")]
    [InlineData("search", "{\"Response\":\"True\",\"Search\":[],\"totalResults\":\"invalid\"}")]
    [InlineData("search", "{\"Response\":\"True\",\"Search\":[],\"totalResults\":\"-1\"}")]
    [InlineData("id", "{\"Response\":\"True\"}")]
    [InlineData("id", "{\"Response\":\"True\",\"Title\":\"Example\",\"imdbID\":\"tt7654321\"}")]
    [InlineData("title", "{\"Response\":\"True\",\"Title\":\"N/A\",\"imdbID\":\"tt1234567\"}")]
    [InlineData("title", "{\"Response\":\"True\",\"Title\":\"Example\",\"imdbID\":\"invalid\"}")]
    [InlineData("title", "{\"Response\":\"Unknown\"}")]
    [InlineData("title", "{\"Response\":\"False\"}")]
    [InlineData("title", "{\"Response\":\"True\",\"Error\":\"private\"}")]
    public async Task InvalidResponses_DoNotBecomeEmptySuccesses(string operation, string json)
    {
        using var handler = new RecordedHandler(json);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<OmdbException>(() => Invoke(Create(http), operation, Token));

        error.ErrorCode.ShouldBeNull();
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task PartialDetails_KeepMissingFieldsAbsent()
    {
        using var handler = new RecordedHandler(
            """{"Response":"True","Title":"Example","imdbID":"tt1234567","Ratings":null,"Year":"N/A"}""");
        using var http = new HttpClient(handler);

        var title = await Create(http).GetByImdbIdAsync("tt1234567", cancellationToken: Token);

        title!.Year.ShouldBeNull();
        title.Runtime.ShouldBeNull();
        title.Ratings.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(true, HttpStatusCode.OK)]
    [InlineData(false, HttpStatusCode.OK)]
    [InlineData(true, HttpStatusCode.Unauthorized)]
    public async Task Resilience_IsOptional_AndQuotaRejectionsOn200Or401AreNotRetried(
        bool enabled, HttpStatusCode quotaStatus)
    {
        using var handler = new RecordedHandler("private", HttpStatusCode.ServiceUnavailable) { SucceedAfterFirst = true };
        using var services = Build(handler, enabled);

        if (enabled)
        {
            (await services.GetRequiredService<IOmdbClient>().SearchAsync(new OmdbSearchQuery { Title = "Example" }, Token))
                .Results.ShouldBeEmpty();
        }
        else
        {
            await Should.ThrowAsync<OmdbException>(() =>
                services.GetRequiredService<IOmdbClient>().SearchAsync(new OmdbSearchQuery { Title = "Example" }, Token));
        }
        handler.Calls.ShouldBe(enabled ? 2 : 1);

        using var quotaHandler = new RecordedHandler(
            """{"Response":"False","Error":"Request limit reached!"}""", quotaStatus);
        using var quotaServices = Build(quotaHandler, enabled);
        var error = await Should.ThrowAsync<OmdbException>(() =>
            quotaServices.GetRequiredService<IOmdbClient>().SearchAsync(new OmdbSearchQuery { Title = "Example" }, Token));
        error.ErrorCode.ShouldBe("QuotaExceeded");
        error.StatusCode.ShouldBe(quotaStatus);
        quotaHandler.Calls.ShouldBe(1);
    }

    [Fact]
    public void InvalidArguments_AreRejectedBeforeHttp()
    {
        using var handler = new RecordedHandler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentNullException>(() => client.SearchAsync(null!, Token));
        Should.Throw<ArgumentNullException>(() => client.GetByTitleAsync(null!, Token));
        foreach (var text in new[] { "", " ", "\r\n" })
        {
            Should.Throw<ArgumentException>(() => client.SearchAsync(new OmdbSearchQuery { Title = text }, Token));
            Should.Throw<ArgumentException>(() => client.GetByTitleAsync(new OmdbTitleQuery { Title = text }, Token));
        }
        foreach (var id in new[] { "", " ", "1234567", "tt123456", "TT1234567", "tt1234567\n", "tt１２３４５６７" })
        {
            Should.Throw<ArgumentException>(() => client.GetByImdbIdAsync(id, cancellationToken: Token));
        }
        foreach (var page in new[] { 0, -1, 101 })
        {
            Should.Throw<ArgumentOutOfRangeException>(() =>
                client.SearchAsync(new OmdbSearchQuery { Title = "Example", Page = page }, Token));
        }
        foreach (var year in new[] { 0, -1, 10000 })
        {
            Should.Throw<ArgumentOutOfRangeException>(() =>
                client.SearchAsync(new OmdbSearchQuery { Title = "Example", Year = year }, Token));
            Should.Throw<ArgumentOutOfRangeException>(() =>
                client.GetByTitleAsync(new OmdbTitleQuery { Title = "Example", Year = year }, Token));
        }
        Should.Throw<ArgumentOutOfRangeException>(() =>
            client.SearchAsync(new OmdbSearchQuery { Title = "Example", Type = (OmdbMediaType)99 }, Token));
        Should.Throw<ArgumentOutOfRangeException>(() =>
            client.GetByTitleAsync(new OmdbTitleQuery { Title = "Example", Plot = (OmdbPlot)99 }, Token));
        Should.Throw<ArgumentOutOfRangeException>(() =>
            client.GetByImdbIdAsync("tt1234567", new OmdbDetailsQuery { Plot = (OmdbPlot)99 }, Token));
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public async Task CallerCancellation_PreventsDispatch()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        await cancellation.CancelAsync();
        using var handler = new RecordedHandler("{}");
        using var http = new HttpClient(handler);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Create(http).SearchAsync(new OmdbSearchQuery { Title = "Example" }, cancellation.Token));

        handler.Calls.ShouldBe(0);
    }

    private static Task Invoke(IOmdbClient client, string operation, CancellationToken token) => operation switch
    {
        "search" => client.SearchAsync(new OmdbSearchQuery { Title = "Example" }, token),
        "id" => client.GetByImdbIdAsync("tt1234567", cancellationToken: token),
        "title" => client.GetByTitleAsync(new OmdbTitleQuery { Title = "Example" }, token),
        _ => throw new ArgumentException("Unknown test operation.", nameof(operation)),
    };

    private static OmdbClient Create(HttpClient http) => new(http, Options.Create(new OmdbOptions
    {
        ApiKey = "synthetic+key&value",
        BaseAddress = new Uri("https://example.test/proxy"),
    }));

    private static ServiceProvider Build(RecordedHandler handler, bool enabled)
    {
        var services = new ServiceCollection();
        services.AddOmdb(o => o.ApiKey = "synthetic+key&value", r => r.UseStandardResilience = enabled);
        services.AddHttpClient(OmdbClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(OmdbClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        return services.BuildServiceProvider();
    }

    private sealed class RecordedHandler(string json, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal string? Path { get; private set; }
        internal Dictionary<string, string> Query { get; private set; } = [];
        internal bool Disposed { get; private set; }
        internal bool SucceedAfterFirst { get; init; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            Calls++;
            request.Method.ShouldBe(HttpMethod.Get);
            request.Content.ShouldBeNull();
            request.Headers.Accept.Single().MediaType.ShouldBe("application/json");
            Path = request.RequestUri!.AbsolutePath;
            Query = request.RequestUri.Query.TrimStart('?').Split('&').Select(part => part.Split('=', 2))
                .ToDictionary(pair => Uri.UnescapeDataString(pair[0]), pair => Uri.UnescapeDataString(pair[1]));
            Query["apikey"].ShouldBe("synthetic+key&value");
            Query["r"].ShouldBe("json");
            return Task.FromResult(new HttpResponseMessage(SucceedAfterFirst && Calls > 1 ? HttpStatusCode.OK : status)
            {
                Content = new TrackedContent(SucceedAfterFirst && Calls > 1
                    ? """{"Response":"True","Search":[],"totalResults":"0"}""" : json, () => Disposed = true),
            });
        }
    }

    private sealed class TrackedContent(string text, Action disposed) : StringContent(text)
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                disposed();
            }
            base.Dispose(disposing);
        }
    }
}
