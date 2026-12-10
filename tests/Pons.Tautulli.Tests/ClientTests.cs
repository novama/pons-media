using System.Globalization;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.Tautulli.Tests;

public sealed class ClientTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("ServerInfo", "get_tautulli_info", "")]
    [InlineData("Activity", "get_activity", "")]
    [InlineData("History", "get_history", "&start=5&length=12&include_activity=0&order_column=date&order_dir=desc")]
    [InlineData("Libraries", "get_libraries", "")]
    [InlineData("Users", "get_users", "")]
    [InlineData("Recent", "get_recently_added", "&start=5&count=12")]
    [InlineData("Metadata", "get_metadata", "&rating_key=123")]
    [InlineData("LibraryStats", "get_library_watch_time_stats", "&section_id=2&query_days=30")]
    [InlineData("UserStats", "get_user_watch_time_stats", "&user_id=42&query_days=0")]
    public async Task ReadOperations_UseSafeCommandsHeaderAuthenticationAndTypedContracts(
        string fixture, string command, string parameters)
    {
        using var handler = new Handler(await FixtureAsync(fixture));
        using var http = new HttpClient(handler);
        ITautulliClient client = Create(http);

        switch (fixture)
        {
            case "ServerInfo":
                (await client.GetServerInfoAsync(Token)).Version.ShouldBe("v2.19.2");
                break;
            case "Activity":
                var activity = await client.GetActivityAsync(Token);
                activity.StreamCount.ShouldBe(1);
                activity.TotalBandwidth.ShouldBe(5000);
                activity.Sessions.Single().UserId.ShouldBe("42");
                activity.Sessions.Single().DurationMilliseconds.ShouldBe(120000);
                break;
            case "History":
                var history = await client.GetHistoryAsync(new TautulliHistoryQuery { Start = 5, Length = 12 }, Token);
                history.RecordsTotal.ShouldBe(200);
                history.RecordsFiltered.ShouldBe(10);
                history.Data.Single().RatingKey.ShouldBe("123");
                history.Data.Single().PlayDurationSeconds.ShouldBe(120);
                history.Data.Single().DateUnixSeconds.ShouldBe(1796774400);
                history.Data.Single().UserIsArchived.ShouldBe(false);
                history.Data.Single().LibraryIsArchived.ShouldBe(true);
                break;
            case "Libraries":
                var library = (await client.GetLibrariesAsync(Token)).Single();
                library.SectionId.ShouldBe("2");
                library.Count.ShouldBe(30);
                library.IsActive.ShouldBe(true);
                break;
            case "Users":
                var user = (await client.GetUsersAsync(Token)).Single();
                user.IsAdmin.ShouldBe(false);
                user.IsHomeUser.ShouldBe(true);
                user.SharedLibraries.ShouldBe(["2", "3"]);
                break;
            case "Recent":
                var recent = (await client.GetRecentlyAddedAsync(5, 12, Token)).Items.Single();
                recent.RatingKey.ShouldBe("123");
                recent.Year.ShouldBe("");
                recent.Genres.ShouldBeEmpty();
                break;
            case "Metadata":
                var item = await client.GetMetadataAsync("123", Token);
                item.Genres.ShouldBe(["Drama"]);
                item.Guids.ShouldBe(["tmdb://123"]);
                break;
            case "LibraryStats":
                (await client.GetLibraryWatchTimeStatsAsync("2", 30, Token)).Single()
                    .TotalTimeSeconds.ShouldBe(9000000000);
                break;
            case "UserStats":
                (await client.GetUserWatchTimeStatsAsync("42", 0, Token)).Single().TotalPlays.ShouldBe(12);
                break;
        }

        handler.Uri!.PathAndQuery.ShouldBe("/proxy/api/v2?cmd=" + command + "&out_type=json" + parameters);
        handler.Uri.Query.ShouldNotContain("test-key");
        handler.Uri.Query.ShouldNotContain("apikey");
        handler.Key.ShouldBe("test-key");
        handler.Method.ShouldBe(HttpMethod.Get);
        handler.Accept.ShouldBe("application/json");
        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task History_FiltersAreEscapedAndCannotInjectCommands()
    {
        using var handler = new Handler(await FixtureAsync("History"));
        using var http = new HttpClient(handler);
        var query = new TautulliHistoryQuery
        {
            UserId = "42&cmd=delete_history",
            SectionId = "2",
            RatingKey = "123",
            MediaType = "episode",
            Search = "A & B+/雪",
            IncludeActivity = true,
            Grouping = false,
        };

        await Create(http).GetHistoryAsync(query, Token);

        handler.Uri!.Query.ShouldBe("?cmd=get_history&out_type=json&start=0&length=50" +
            "&user_id=42%26cmd%3Ddelete_history&section_id=2&rating_key=123&search=A%20%26%20B%2B%2F%E9%9B%AA" +
            "&media_type=episode&include_activity=1&grouping=0&order_column=date&order_dir=desc");
    }

    [Fact]
    public async Task DefaultHistoryAndStatistics_OmitOptionalFiltersAndUseBoundedPaging()
    {
        using var handler = new Handler(await FixtureAsync("History"));
        using var http = new HttpClient(handler);
        await Create(http).GetHistoryAsync(cancellationToken: Token);
        handler.Uri!.Query.ShouldBe("?cmd=get_history&out_type=json&start=0&length=50" +
            "&include_activity=0&order_column=date&order_dir=desc");

        using var statsHandler = new Handler(await FixtureAsync("UserStats"));
        using var statsHttp = new HttpClient(statsHandler);
        await Create(statsHttp).GetUserWatchTimeStatsAsync("42", cancellationToken: Token);
        statsHandler.Uri!.Query.ShouldBe("?cmd=get_user_watch_time_stats&out_type=json&user_id=42");
    }

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(404)]
    [InlineData(429)]
    [InlineData(500)]
    public async Task HttpFailure_PreservesStatusWithoutParsingOrLeakingProviderBody(int status)
    {
        using var handler = new Handler("test-key private server message", (HttpStatusCode)status);
        using var http = new HttpClient(handler);

        var error = await Assert.ThrowsAsync<TautulliException>(() => Create(http).GetServerInfoAsync(Token));

        error.StatusCode.ShouldBe((HttpStatusCode)status);
        error.Message.ShouldNotContain("test-key");
        error.Message.ShouldNotContain("private");
        error.InnerException.ShouldBeNull();
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"response\":null}")]
    [InlineData("{\"response\":{\"data\":{}}}")]
    [InlineData("{\"response\":{\"result\":\"error\",\"message\":\"test-key\",\"data\":[]}}")]
    [InlineData("{\"response\":{\"result\":\"future-result\",\"data\":{}}}")]
    [InlineData("{\"response\":{\"result\":\"success\",\"data\":null}}")]
    [InlineData("{\"response\":{\"result\":\"success\"}}")]
    public async Task NonSuccessOrMissingEnvelopeData_ThrowsApiException(string json)
    {
        using var handler = new Handler(json);
        using var http = new HttpClient(handler);

        var error = await Assert.ThrowsAsync<TautulliException>(() => Create(http).GetServerInfoAsync(Token));

        error.StatusCode.ShouldBe(HttpStatusCode.OK);
        error.InnerException.ShouldBeNull();
        error.Message.ShouldNotContain("test-key");
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{\"response\":{\"result\":\"success\",\"data\":[]}}")]
    public async Task InvalidJsonOrPayload_ThrowsProviderException(string json)
    {
        using var handler = new Handler(json);
        using var http = new HttpClient(handler);

        var error = await Assert.ThrowsAsync<TautulliException>(() => Create(http).GetServerInfoAsync(Token));

        error.InnerException.ShouldBeOfType<JsonException>();
    }

    [Fact]
    public async Task Scalars_AcceptFractionalWatchedStatusAndUnavailableDurations()
    {
        using var historyHandler = new Handler(Success("""{"data":[{"watched_status":0.75}]}"""));
        using var historyHttp = new HttpClient(historyHandler);
        (await Create(historyHttp).GetHistoryAsync(cancellationToken: Token)).Data.Single().WatchedStatus.ShouldBe(0.75);

        using var mediaHandler = new Handler(Success("""{"duration":"","rating_key":123,"genres":null}"""));
        using var mediaHttp = new HttpClient(mediaHandler);
        var item = await Create(mediaHttp).GetMetadataAsync("123", Token);
        item.DurationMilliseconds.ShouldBeNull();
        item.RatingKey.ShouldBe("123");
        item.Genres.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("2")]
    [InlineData("\"unexpected\"")]
    public async Task UnknownFlags_AreRejected(string flag)
    {
        using var handler = new Handler(Success("[{\"is_active\":" + flag + "}]"));
        using var http = new HttpClient(handler);
        await Assert.ThrowsAsync<TautulliException>(() => Create(http).GetLibrariesAsync(Token));
    }

    [Fact]
    public async Task EmptyCollectionsAndUnknownProperties_AreSupported()
    {
        using var handler = new Handler(Success("""{"sessions":null,"future":{"value":1}}"""));
        using var http = new HttpClient(handler);
        (await Create(http).GetActivityAsync(Token)).Sessions.ShouldBeEmpty();

        using var usersHandler = new Handler(Success("[]"));
        using var usersHttp = new HttpClient(usersHandler);
        (await Create(usersHttp).GetUsersAsync(Token)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData(-1, 50)]
    [InlineData(0, 0)]
    [InlineData(0, -1)]
    public void InvalidPaging_IsRejectedSynchronouslyBeforeSending(int start, int count)
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = client.GetRecentlyAddedAsync(start, count, Token);
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = client.GetHistoryAsync(new TautulliHistoryQuery { Start = start, Length = count }, Token);
        });
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void InvalidIdentifiersAndDays_AreRejectedBeforeSending()
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);
        Assert.Throws<ArgumentException>(() => { _ = client.GetMetadataAsync(" ", Token); });
        Assert.Throws<ArgumentException>(() => { _ = client.GetLibraryWatchTimeStatsAsync("", cancellationToken: Token); });
        Assert.Throws<ArgumentException>(() => { _ = client.GetUserWatchTimeStatsAsync("", cancellationToken: Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetLibraryWatchTimeStatsAsync("2", -1, Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetUserWatchTimeStatsAsync("42", -1, Token); });
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public async Task Paging_UsesInvariantFormattingWithoutIntegerOverflow()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");
            using var handler = new Handler(Success("{}"));
            using var http = new HttpClient(handler);
            await Create(http).GetRecentlyAddedAsync(int.MaxValue, int.MaxValue, Token);
            handler.Uri!.Query.ShouldContain("&start=2147483647&count=2147483647");
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public async Task TransportFailure_IsNotWrapped()
    {
        var failure = new HttpRequestException("network unavailable");
        using var http = new HttpClient(new ThrowingHandler(failure));

        var actual = await Assert.ThrowsAsync<HttpRequestException>(() => Create(http).GetActivityAsync(Token));

        actual.ShouldBeSameAs(failure);
    }

    [Fact]
    public void Registration_BindsConfigurationAndResolvesInterface()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Custom:BaseAddress"] = "http://localhost/proxy",
            ["Custom:ApiKey"] = "test-key",
        }).Build();
        var services = new ServiceCollection();
        services.AddTautulli(configuration, "Custom");
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IStartupValidator>().Validate();
        provider.GetRequiredService<ITautulliClient>().ShouldBeOfType<TautulliClient>();
        provider.GetRequiredService<TautulliClient>().ShouldNotBeNull();
    }

    [Theory]
    [InlineData(null, "key")]
    [InlineData("file:///media", "key")]
    [InlineData("https://example.test/?key=x", "key")]
    [InlineData("https://example.test/#fragment", "key")]
    [InlineData("https://example.test", " ")]
    [InlineData("https://example.test", "key\r\nvalue")]
    public void InvalidSettings_FailAtStartup(string? address, string key)
    {
        var services = new ServiceCollection();
        services.AddTautulli(o => { o.BaseAddress = address is null ? null : new Uri(address); o.ApiKey = key; });
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4294967295)]
    public void InvalidBodyTimeout_FailsForDirectConstruction(long milliseconds)
    {
        using var http = new HttpClient();
        Assert.Throws<OptionsValidationException>(() => new TautulliClient(http, Options.Create(new TautulliOptions
        {
            BaseAddress = new Uri("https://example.test/"),
            ApiKey = "key",
            ResponseBodyTimeout = TimeSpan.FromMilliseconds(milliseconds),
        })));
    }

    private static Task<string> FixtureAsync(string name) =>
        File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Responses", name + ".json"), Token);

    private static string Success(string data) => "{\"response\":{\"result\":\"success\",\"data\":" + data + "}}";

    private static TautulliClient Create(HttpClient http) => new(http, Options.Create(new TautulliOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "test-key",
    }));

    private sealed class ThrowingHandler(Exception error) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken) => Task.FromException<HttpResponseMessage>(error);
    }

    private sealed class Handler(string json, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        public Uri? Uri { get; private set; }
        public string? Key { get; private set; }
        public HttpMethod? Method { get; private set; }
        public string? Accept { get; private set; }
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Uri = request.RequestUri;
            Key = request.Headers.GetValues("X-Api-Key").Single();
            Method = request.Method;
            Accept = request.Headers.Accept.Single().MediaType;
            Calls++;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json) });
        }
    }
}
