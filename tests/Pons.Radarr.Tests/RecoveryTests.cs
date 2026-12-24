using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly.Timeout;

namespace Pons.Radarr.Tests;

/// <summary>Offline contracts derived from the pinned provider controllers and command types.</summary>
public sealed class RecoveryTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("[]", 0)]
    [InlineData("[{\"id\":7}]", 1)]
    public async Task CatalogIdRead_UsesInstalledLibraryFilter(string body, int count)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var result = await Create(http).GetMoviesByTmdbIdAsync(123, Token);

        result.Count.ShouldBe(count);
        handler.Path.ShouldBe("/proxy/api/v3/movie?tmdbId=123");
        handler.Method.ShouldBe(HttpMethod.Get);
        handler.Body.ShouldBeNull();
        if (count > 0)
        {
            result[0].Id.ShouldBe(7);
        }
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("{}", HttpStatusCode.OK)]
    [InlineData("", HttpStatusCode.OK)]
    [InlineData("", HttpStatusCode.NoContent)]
    public async Task FailureMarker_AcknowledgesStatusWithoutRequiringJson(string body, HttpStatusCode status)
    {
        using var handler = new Handler(body, status);
        using var http = new HttpClient(handler);

        await Create(http).MarkHistoryItemFailedAsync(12, Token);

        handler.Calls.ShouldBe(1);
        handler.Path.ShouldBe("/proxy/api/v3/history/failed/12");
        handler.Method.ShouldBe(HttpMethod.Post);
        handler.Body.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Search_CopiesSelectionAndReturnsAcceptanceWithoutPolling()
    {
        var selection = new[] { 7, 8 };
        using var handler = new Handler("""{"id":12,"name":"moviessearch","status":"futureState"}""")
        {
            AfterDispatch = () => selection[0] = 99,
        };
        using var http = new HttpClient(handler);

        var result = await Create(http).SearchMoviesAsync(selection, Token);

        result.Id.ShouldBe(12);
        result.Name.ShouldBe("moviessearch");
        result.Status.ShouldBe("futureState");
        handler.Calls.ShouldBe(1);
        handler.Path.ShouldBe("/proxy/api/v3/command");
        handler.Method.ShouldBe(HttpMethod.Post);
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.EnumerateObject().Count().ShouldBe(2);
        payload.RootElement.GetProperty("name").GetString().ShouldBe("MoviesSearch");
        payload.RootElement.GetProperty("movieIds").EnumerateArray().Select(x => x.GetInt32()).ShouldBe([7, 8]);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("search", "{}")]
    [InlineData("search", "null")]
    [InlineData("search", "")]
    [InlineData("search", "not-json")]
    [InlineData("search", "{\"id\":0,\"name\":\"MoviesSearch\"}")]
    [InlineData("search", "{\"id\":12,\"name\":\"WrongCommand\"}")]
    public async Task InvalidCommandReply_LeavesSubmissionUnconfirmed(string operation, string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Invoke(Create(http), operation, Token));

        error.Message.ShouldContain("unconfirmed");
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("read", HttpStatusCode.NotFound)]
    [InlineData("failed", HttpStatusCode.NotFound)]
    [InlineData("failed", HttpStatusCode.Conflict)]
    [InlineData("failed", HttpStatusCode.InternalServerError)]
    [InlineData("search", HttpStatusCode.NotFound)]
    [InlineData("search", HttpStatusCode.Conflict)]
    [InlineData("search", HttpStatusCode.InternalServerError)]
    public async Task HttpFailures_PreserveStatusWithoutProviderBody(string operation, HttpStatusCode status)
    {
        using var handler = new Handler("private-provider-body", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Invoke(Create(http), operation, Token));

        error.StatusCode.ShouldBe(status);
        error.ToString().ShouldNotContain("private-provider-body");
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("failed", "503")]
    [InlineData("failed", "429")]
    [InlineData("failed", "network")]
    [InlineData("failed", "timeout")]
    [InlineData("search", "503")]
    [InlineData("search", "429")]
    [InlineData("search", "network")]
    [InlineData("search", "timeout")]
    public async Task StandardPipeline_NeverReplaysWrites(string operation, string failure)
    {
        var status = failure == "429" ? HttpStatusCode.TooManyRequests : HttpStatusCode.ServiceUnavailable;
        using var handler = new Handler("private-body", status) { Failure = failure };
        using var services = Build(handler);

        Func<Task> action = () => Invoke(services.GetRequiredService<IRadarrClient>(), operation, Token);
        if (failure == "network")
        {
            await Should.ThrowAsync<HttpRequestException>(action);
        }
        else if (failure == "timeout")
        {
            await Should.ThrowAsync<TimeoutRejectedException>(action);
        }
        else
        {
            await Should.ThrowAsync<RadarrException>(action);
        }
        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task StandardPipeline_RetriesCatalogReads()
    {
        using var handler = new Handler("[]", HttpStatusCode.ServiceUnavailable) { SucceedAfterFirst = true };
        using var services = Build(handler);

        (await services.GetRequiredService<IRadarrClient>().GetMoviesByTmdbIdAsync(123, Token)).ShouldBeEmpty();

        handler.Calls.ShouldBe(2);
    }

    [Theory]
    [InlineData("failed", false)]
    [InlineData("failed", true)]
    [InlineData("search", false)]
    [InlineData("search", true)]
    public async Task CallerCancellation_PreservesCancellationWithoutReplay(string operation, bool afterDispatch)
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        using var handler = new Handler("{}") { AfterDispatch = afterDispatch ? cancellation.Cancel : null };
        using var http = new HttpClient(handler);
        if (!afterDispatch)
        {
            await cancellation.CancelAsync();
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Invoke(Create(http), operation, cancellation.Token));

        handler.Calls.ShouldBe(afterDispatch ? 1 : 0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidIdentifiers_AreRejectedBeforeHttp(int id)
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentOutOfRangeException>(() => client.GetMoviesByTmdbIdAsync(id, Token)).ParamName.ShouldBe("tmdbId");
        Should.Throw<ArgumentOutOfRangeException>(() => client.MarkHistoryItemFailedAsync(id, Token)).ParamName.ShouldBe("historyId");
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void InvalidSelections_AreRejectedBeforeHttp()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentNullException>(() => client.SearchMoviesAsync(null!, Token)).ParamName.ShouldBe("movieIds");
        foreach (var selection in new int[][] { [], [0], [-1], [7, 7], [7, -1] })
        {
            Should.Throw<ArgumentException>(() => client.SearchMoviesAsync(selection, Token)).ParamName.ShouldBe("movieIds");
        }
        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AddMedia_SendsExplicitOptionsAndSnapshotsTags(bool search)
    {
        var tags = new[] { 4, 5 };
        using var handler = new Handler("""{"id":7,"tmdbId":123}""", HttpStatusCode.Created)
        {
            AfterDispatch = () => tags[0] = 99,
        };
        using var http = new HttpClient(handler);
        var request = new RadarrAddMovieRequest
        {
            TmdbId = 123,
            Title = "Example",
            QualityProfileId = 2,
            RootFolderPath = "/media",
            Tags = tags,
            SearchForMovie = search,
        };

        var item = await Create(http).AddMovieAsync(request, Token);

        handler.Path.ShouldBe("/proxy/api/v3/movie");
        handler.Method.ShouldBe(HttpMethod.Post);
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.GetProperty("tmdbId").GetInt32().ShouldBe(123);
        payload.RootElement.GetProperty("title").GetString().ShouldBe("Example");
        payload.RootElement.GetProperty("qualityProfileId").GetInt32().ShouldBe(2);
        payload.RootElement.GetProperty("rootFolderPath").GetString().ShouldBe("/media");
        payload.RootElement.GetProperty("monitored").GetBoolean().ShouldBeTrue();
        payload.RootElement.GetProperty("tags").EnumerateArray().Select(tag => tag.GetInt32()).ShouldBe([4, 5]);
        var addOptions = payload.RootElement.GetProperty("addOptions");
        addOptions.GetProperty("searchForMovie").GetBoolean().ShouldBe(search);
        payload.RootElement.GetProperty("minimumAvailability").GetString().ShouldBe("released");
        item.Id.ShouldBe(7);
        item.TmdbId.ShouldBe(123);
    }

    [Theory]
    [InlineData("""[{"propertyName":"TmdbId","errorCode":"MovieExistsValidator","attemptedValue":"example-key"}]""", "AlreadyAdded")]
    [InlineData("""[{"propertyName":"RootFolderPath","errorMessage":"private-root"}]""", "InvalidRootFolder")]
    [InlineData("""{"error":"private-root"}""", null)]
    public async Task AddMedia_ReportsOnlyRecognizedValidationCodes(string body, string? code)
    {
        using var handler = new Handler(body, HttpStatusCode.BadRequest);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).AddMovieAsync(AddRequest(), Token));

        error.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        error.ErrorCode.ShouldBe(code);
        error.ToString().ShouldNotContain("private-root");
        error.ToString().ShouldNotContain("example-key");
    }

    [Theory]
    [InlineData("""{"tmdbId":123}""")]
    [InlineData("""{"id":7,"tmdbId":124}""")]
    public async Task AddMedia_UnconfirmedWhenIdentityDoesNotMatch(string body)
    {
        using var handler = new Handler(body, HttpStatusCode.Created);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).AddMovieAsync(AddRequest(), Token));

        error.Message.ShouldContain("unconfirmed");
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData("movie", "/proxy/api/v3/release?movieId=7")]
    public async Task InteractiveSearch_HonorsSelectionAndPreservesMapping(string mode, string path)
    {
        const string replies = """
            [
              {"guid":"magnet:?private-guid","indexerId":2,"title":"Candidate","size":9000000000,"approved":true,
               "downloadAllowed":true,"downloadUrl":"private-url","magnetUrl":"private-magnet",
               "infoHash":null,"seeders":null,"rejections":null,"mappedMovieId":7},
              {"rejected":true,"rejections":["Unknown match"]}
            ]
            """;
        using var handler = new Handler(replies);
        using var http = new HttpClient(handler);

        var candidates = await FindReleases(Create(http), mode, Token);

        handler.Path.ShouldBe(path);
        handler.Method.ShouldBe(HttpMethod.Get);
        handler.Body.ShouldBeNull();
        candidates.Count.ShouldBe(2);
        candidates[0].Guid.ShouldBe("magnet:?private-guid");
        candidates[0].ToString().ShouldNotContain("private");
        candidates[0].Size.ShouldBe(9000000000);
        candidates[0].Approved.ShouldBeTrue();
        candidates[0].InfoHash.ShouldBeNull();
        candidates[0].Seeders.ShouldBeNull();
        candidates[0].Rejections.ShouldBeEmpty();
        candidates[1].Rejected.ShouldBeTrue();
        candidates[1].Rejections.ShouldBe(["Unknown match"]);
        candidates[0].MappedMovieId.ShouldBe(7);
        candidates[1].MappedMovieId.ShouldBeNull();
    }

    [Fact]
    public async Task InteractiveSearch_AcceptsEmptyList()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        (await FindReleases(Create(http), "movie", Token)).ShouldBeEmpty();
    }

    [Fact]
    public async Task Grab_SendsOnlyOpaqueGuidAndIndexerId()
    {
        var guid = "magnet:?xt=private-guid&tr=" + new string('x', 4096);
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);

        await Create(http).GrabReleaseAsync(guid, 2, Token);

        handler.Path.ShouldBe("/proxy/api/v3/release");
        handler.Method.ShouldBe(HttpMethod.Post);
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.EnumerateObject().Count().ShouldBe(2);
        payload.RootElement.GetProperty("guid").GetString().ShouldBe(guid);
        payload.RootElement.GetProperty("indexerId").GetInt32().ShouldBe(2);
    }

    [Fact]
    public async Task BlocklistRead_UsesProviderSpecificFilters()
    {
        using var handler = new Handler("""[{"id":12,"movieId":7}]""");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var entries = await client.GetMovieBlocklistAsync(7, Token);

        entries.Single().MovieId.ShouldBe(7);
        handler.Path.ShouldBe("/proxy/api/v3/blocklist/movie?movieId=7");
        handler.Method.ShouldBe(HttpMethod.Get);
    }

    [Theory]
    [InlineData("", HttpStatusCode.NoContent)]
    [InlineData("{}", HttpStatusCode.OK)]
    public async Task BlocklistDelete_AcknowledgesSuccessByStatus(string body, HttpStatusCode status)
    {
        using var handler = new Handler(body, status);
        using var http = new HttpClient(handler);

        await Create(http).RemoveBlocklistItemAsync(12, Token);

        handler.Path.ShouldBe("/proxy/api/v3/blocklist/12");
        handler.Method.ShouldBe(HttpMethod.Delete);
        handler.Body.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("grab", HttpStatusCode.NotFound)]
    [InlineData("grab", HttpStatusCode.Conflict)]
    [InlineData("delete", HttpStatusCode.NotFound)]
    public async Task RejectedReleaseOrBlocklistAction_PreservesStatusOnly(string operation, HttpStatusCode status)
    {
        using var handler = new Handler("""{"guid":"private-guid","downloadUrl":"private-url","apiKey":"example-key"}""", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => InvokeReleaseAction(Create(http), operation, Token));

        error.StatusCode.ShouldBe(status);
        error.ToString().ShouldNotContain("private-");
        error.ToString().ShouldNotContain("example-key");
    }

    [Theory]
    [InlineData("grab")]
    [InlineData("delete")]
    [InlineData("find")]
    [InlineData("add")]
    public async Task StandardPipeline_DoesNotRepeatExplicitActionsOrIndexerSearch(string operation)
    {
        using var handler = new Handler("{}") { Failure = "network" };
        using var services = Build(handler);

        await Should.ThrowAsync<HttpRequestException>(() =>
            InvokeReleaseAction(services.GetRequiredService<IRadarrClient>(), operation, Token));

        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task InvalidReleaseArguments_SendNothing()
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        await Should.ThrowAsync<ArgumentException>(() => client.AddMovieAsync(AddRequest() with { Tags = [5, 5] }, Token));
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() =>
            client.AddMovieAsync(AddRequest() with { TmdbId = 0 }, Token));
        await Should.ThrowAsync<ArgumentException>(() =>
            client.AddMovieAsync(AddRequest() with { MinimumAvailability = "unknown" }, Token));
        Should.Throw<ArgumentOutOfRangeException>(() => FindReleases(client, "movie", Token, 0));
        await Should.ThrowAsync<ArgumentException>(() => client.GrabReleaseAsync(" ", 1, Token));
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.GrabReleaseAsync("id", 0, Token));
        Should.Throw<ArgumentOutOfRangeException>(() => client.RemoveBlocklistItemAsync(0, Token));
        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData(RadarrQueueDownloadAction.RemoveWithData, false, false, "true", "false")]
    [InlineData(RadarrQueueDownloadAction.RemoveWithData, true, false, "true", "false")]
    [InlineData(RadarrQueueDownloadAction.RemoveWithData, true, true, "true", "false")]
    [InlineData(RadarrQueueDownloadAction.ChangeCategory, false, false, "false", "true")]
    [InlineData(RadarrQueueDownloadAction.ChangeCategory, true, false, "false", "true")]
    [InlineData(RadarrQueueDownloadAction.ChangeCategory, true, true, "false", "true")]
    [InlineData(RadarrQueueDownloadAction.LeaveInClient, false, false, "false", "false")]
    [InlineData(RadarrQueueDownloadAction.LeaveInClient, true, false, "false", "false")]
    [InlineData(RadarrQueueDownloadAction.LeaveInClient, true, true, "false", "false")]
    public async Task RemoveQueueItem_SendsExplicitActions(RadarrQueueDownloadAction action, bool blocklist,
        bool skipRedownload, string removeFromClient, string changeCategory)
    {
        using var handler = new Handler(skipRedownload ? "{}" : "");
        using var http = new HttpClient(handler);

        await Create(http).RemoveQueueItemAsync(12, new RadarrQueueRemoval
        {
            Download = action,
            Blocklist = blocklist,
            SkipRedownload = skipRedownload,
        }, Token);

        handler.Method.ShouldBe(HttpMethod.Delete);
        handler.Path.ShouldBe($"/proxy/api/v3/queue/12?removeFromClient={removeFromClient}" +
            $"&blocklist={(blocklist ? "true" : "false")}&skipRedownload={(skipRedownload ? "true" : "false")}" +
            $"&changeCategory={changeCategory}");
        handler.Body.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task RemoveQueueItem_ReturnsStatusWithoutReplayingOrExposingBody(HttpStatusCode status)
    {
        using var handler = new Handler("private queue response", status);
        using var services = Build(handler);
        var client = services.GetRequiredService<IRadarrClient>();

        var error = await Should.ThrowAsync<RadarrException>(() => client.RemoveQueueItemAsync(
            12, new RadarrQueueRemoval { Download = RadarrQueueDownloadAction.LeaveInClient }, Token));

        error.StatusCode.ShouldBe(status);
        error.ToString().ShouldNotContain("private queue response");
        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task RemoveQueueItem_InvalidInputDoesNotSendAnything()
    {
        using var handler = new Handler("");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var removal = new RadarrQueueRemoval { Download = RadarrQueueDownloadAction.LeaveInClient };

        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.RemoveQueueItemAsync(0, removal, Token));
        await Should.ThrowAsync<ArgumentNullException>(() => client.RemoveQueueItemAsync(1, null!, Token));
        await Should.ThrowAsync<ArgumentException>(() => client.RemoveQueueItemAsync(1, removal with { Download = default }, Token));
        await Should.ThrowAsync<ArgumentException>(() => client.RemoveQueueItemAsync(1, removal with { SkipRedownload = true }, Token));
        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task QueueEnumeration_PreservesUnknownItemFilter(bool? includeUnknown, bool explicitFilter)
    {
        using var handler = new Handler("")
        {
            Reply = request =>
            {
                var path = request.RequestUri!.PathAndQuery;
                path.Contains("includeUnknownMovieItems=", StringComparison.Ordinal).ShouldBe(explicitFilter);
                if (includeUnknown.HasValue)
                {
                    path.ShouldContain("includeUnknownMovieItems=" + (includeUnknown.Value ? "true" : "false"));
                }
                var page = path.Contains("page=1&", StringComparison.Ordinal) ? 1 : 2;
                return $$"""{"page":{{page}},"pageSize":1,"totalRecords":2,"records":[{"id":{{page}},"movieId":null,"downloadClientHasPostImportCategory":true}]}""";
            },
        };
        using var http = new HttpClient(handler);
        var client = Create(http);
        var ids = new List<int>();
        await foreach (var item in client.EnumerateQueueAsync(
            new RadarrQueueQuery { PageSize = 1, IncludeUnknownMovieItems = includeUnknown }, cancellationToken: Token))
        {
            item.MovieId.ShouldBeNull();
            item.DownloadClientHasPostImportCategory.ShouldBe(true);
            ids.Add(item.Id);
        }
        ids.ShouldBe([1, 2]);
        handler.Calls.ShouldBe(2);
    }

    [Fact]
    public async Task Releases_MapSelectionMetadataWithoutExposingItViaToString()
    {
        using var handler = new Handler("""
            [{"guid":"private-guid","languages":[{"id":1,"name":"English"},{"id":2,"name":"French"}],
              "customFormats":[{"id":8,"name":"Audio"}],"customFormatScore":-20,"history":{"grabbed":"2026-12-23T13:00:00Z"}},
             {"languages":null,"customFormats":null,"history":null},{}]
            """);
        using var http = new HttpClient(handler);
        var releases = await Create(http).SearchReleasesAsync(7, Token);
        releases[0].Languages.Select(language => language.Name).ShouldBe(["English", "French"]);
        releases[0].CustomFormats.Single().Id.ShouldBe(8);
        releases[0].CustomFormatScore.ShouldBe(-20);
        releases[0].ToString().ShouldBe(nameof(RadarrRelease));
        releases[0].History!.Grabbed.ShouldBe(DateTimeOffset.Parse("2026-12-23T13:00:00Z", System.Globalization.CultureInfo.InvariantCulture));
        releases[0].History!.Failed.ShouldBeNull();
        releases[1].History.ShouldBeNull();
        releases[2].History.ShouldBeNull();
        releases[1].Languages.ShouldBeEmpty();
        releases[1].CustomFormats.ShouldBeEmpty();
        releases[2].Languages.ShouldBeEmpty();
        releases[2].CustomFormats.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("""{"id":7,"lastSearchTime":"2026-12-23T00:00:00Z","releaseDate":"2026-12-24T00:00:00Z","isAvailable":false}""", true)]
    [InlineData("""{"id":7,"lastSearchTime":null,"releaseDate":null,"isAvailable":null}""", false)]
    [InlineData("""{"id":7}""", false)]
    public async Task MovieSnapshot_DistinguishesRecordedValues(string body, bool supplied)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);
        var movie = (await Create(http).GetMovieAsync(7, Token))!;
        (movie.LastSearchTime?.Day).ShouldBe(supplied ? 23 : null);
        (movie.ReleaseDate?.Day).ShouldBe(supplied ? 24 : null);
        movie.IsAvailable.ShouldBe(supplied ? false : null);
    }

    private static RadarrAddMovieRequest AddRequest() => new()
    {
        TmdbId = 123,
        Title = "Example",
        RootFolderPath = "/media",
        QualityProfileId = 2,
    };

    private static Task<IReadOnlyList<RadarrRelease>> FindReleases(
        IRadarrClient client, string mode, CancellationToken token, int id = 7) => mode == "movie"
            ? client.SearchReleasesAsync(id, token)
            : throw new ArgumentException("Unexpected release mode.", nameof(mode));

    private static Task InvokeReleaseAction(IRadarrClient client, string operation, CancellationToken token) => operation switch
    {
        "grab" => client.GrabReleaseAsync("private-guid", 2, token),
        "delete" => client.RemoveBlocklistItemAsync(12, token),
        "find" => FindReleases(client, "movie", token),
        "add" => client.AddMovieAsync(AddRequest(), token),
        _ => throw new ArgumentException("Unexpected release operation.", nameof(operation)),
    };

    private static Task Invoke(IRadarrClient client, string operation, CancellationToken token) => operation switch
    {
        "read" => client.GetMoviesByTmdbIdAsync(123, token),
        "failed" => client.MarkHistoryItemFailedAsync(12, token),
        "search" => client.SearchMoviesAsync([7, 8], token),
        _ => throw new ArgumentException("Unknown test operation.", nameof(operation)),
    };

    private static RadarrClient Create(HttpClient http) => new(http, Options.Create(new RadarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private static ServiceProvider Build(Handler handler)
    {
        var services = new ServiceCollection();
        services.AddRadarr(o => { o.BaseAddress = new Uri("https://example.test/proxy"); o.ApiKey = "example-key"; });
        services.AddHttpClient(RadarrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(RadarrClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        return services.BuildServiceProvider();
    }

    private sealed class Handler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal string? Path { get; private set; }
        internal HttpMethod? Method { get; private set; }
        internal string? Body { get; private set; }
        internal bool Disposed { get; private set; }
        internal bool SucceedAfterFirst { get; init; }
        internal string? Failure { get; init; }
        internal Action? AfterDispatch { get; init; }
        internal Func<HttpRequestMessage, string>? Reply { get; init; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Calls++;
            Path = request.RequestUri!.PathAndQuery;
            Method = request.Method;
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            request.Headers.Accept.Single().MediaType.ShouldBe("application/json");
            AfterDispatch?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            if (Failure == "network")
            {
                throw new HttpRequestException("Synthetic uncertain outcome.");
            }
            if (Failure == "timeout")
            {
                throw new TimeoutRejectedException("Synthetic attempt timeout.");
            }
            return new HttpResponseMessage(SucceedAfterFirst && Calls > 1 ? HttpStatusCode.OK : status)
            {
                Content = new TrackedContent(Reply?.Invoke(request) ?? body, () => Disposed = true),
            };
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
