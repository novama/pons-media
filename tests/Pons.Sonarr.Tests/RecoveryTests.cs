using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly.Timeout;

namespace Pons.Sonarr.Tests;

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

        var result = await Create(http).GetSeriesByTvdbIdAsync(123, Token);

        result.Count.ShouldBe(count);
        handler.Path.ShouldBe("/proxy/api/v3/series?tvdbId=123");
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
        using var handler = new Handler("""{"id":12,"name":"episodesearch","status":"futureState"}""")
        {
            AfterDispatch = () => selection[0] = 99,
        };
        using var http = new HttpClient(handler);

        var result = await Create(http).SearchEpisodesAsync(selection, Token);

        result.Id.ShouldBe(12);
        result.Name.ShouldBe("episodesearch");
        result.Status.ShouldBe("futureState");
        handler.Calls.ShouldBe(1);
        handler.Path.ShouldBe("/proxy/api/v3/command");
        handler.Method.ShouldBe(HttpMethod.Post);
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.EnumerateObject().Count().ShouldBe(2);
        payload.RootElement.GetProperty("name").GetString().ShouldBe("EpisodeSearch");
        payload.RootElement.GetProperty("episodeIds").EnumerateArray().Select(x => x.GetInt32()).ShouldBe([7, 8]);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task SeasonSearch_PreservesSeasonIncludingSpecials(int season)
    {
        using var handler = new Handler("""{"id":12,"name":"SeasonSearch","status":"queued"}""");
        using var http = new HttpClient(handler);

        var result = await Create(http).SearchSeasonAsync(7, season, Token);

        result.Id.ShouldBe(12);
        handler.Calls.ShouldBe(1);
        handler.Method.ShouldBe(HttpMethod.Post);
        handler.Path.ShouldBe("/proxy/api/v3/command");
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.EnumerateObject().Count().ShouldBe(3);
        payload.RootElement.GetProperty("name").GetString().ShouldBe("SeasonSearch");
        payload.RootElement.GetProperty("seriesId").GetInt32().ShouldBe(7);
        payload.RootElement.GetProperty("seasonNumber").GetInt32().ShouldBe(season);
    }

    [Theory]
    [InlineData("search", "{}")]
    [InlineData("search", "null")]
    [InlineData("search", "")]
    [InlineData("search", "not-json")]
    [InlineData("search", "{\"id\":0,\"name\":\"EpisodeSearch\"}")]
    [InlineData("search", "{\"id\":12,\"name\":\"WrongCommand\"}")]
    [InlineData("season", "{\"id\":12,\"name\":\"EpisodeSearch\"}")]
    [InlineData("season", "{\"name\":\"SeasonSearch\"}")]
    public async Task InvalidCommandReply_LeavesSubmissionUnconfirmed(string operation, string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Invoke(Create(http), operation, Token));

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
    [InlineData("season", HttpStatusCode.NotFound)]
    [InlineData("season", HttpStatusCode.Conflict)]
    [InlineData("season", HttpStatusCode.InternalServerError)]
    public async Task HttpFailures_PreserveStatusWithoutProviderBody(string operation, HttpStatusCode status)
    {
        using var handler = new Handler("private-provider-body", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Invoke(Create(http), operation, Token));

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
    [InlineData("season", "503")]
    [InlineData("season", "429")]
    [InlineData("season", "network")]
    [InlineData("season", "timeout")]
    public async Task StandardPipeline_NeverReplaysWrites(string operation, string failure)
    {
        var status = failure == "429" ? HttpStatusCode.TooManyRequests : HttpStatusCode.ServiceUnavailable;
        using var handler = new Handler("private-body", status) { Failure = failure };
        using var services = Build(handler);

        Func<Task> action = () => Invoke(services.GetRequiredService<ISonarrClient>(), operation, Token);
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
            await Should.ThrowAsync<SonarrException>(action);
        }
        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task StandardPipeline_RetriesCatalogReads()
    {
        using var handler = new Handler("[]", HttpStatusCode.ServiceUnavailable) { SucceedAfterFirst = true };
        using var services = Build(handler);

        (await services.GetRequiredService<ISonarrClient>().GetSeriesByTvdbIdAsync(123, Token)).ShouldBeEmpty();

        handler.Calls.ShouldBe(2);
    }

    [Theory]
    [InlineData("failed", false)]
    [InlineData("failed", true)]
    [InlineData("search", false)]
    [InlineData("search", true)]
    [InlineData("season", false)]
    [InlineData("season", true)]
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

        Should.Throw<ArgumentOutOfRangeException>(() => client.GetSeriesByTvdbIdAsync(id, Token)).ParamName.ShouldBe("tvdbId");
        Should.Throw<ArgumentOutOfRangeException>(() => client.MarkHistoryItemFailedAsync(id, Token)).ParamName.ShouldBe("historyId");
        Should.Throw<ArgumentOutOfRangeException>(() => client.SearchSeasonAsync(id, 0, Token)).ParamName.ShouldBe("seriesId");
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void InvalidSelections_AreRejectedBeforeHttp()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentNullException>(() => client.SearchEpisodesAsync(null!, Token)).ParamName.ShouldBe("episodeIds");
        foreach (var selection in new int[][] { [], [0], [-1], [7, 7], [7, -1] })
        {
            Should.Throw<ArgumentException>(() => client.SearchEpisodesAsync(selection, Token)).ParamName.ShouldBe("episodeIds");
        }
        Should.Throw<ArgumentOutOfRangeException>(() => client.SearchSeasonAsync(7, -1, Token)).ParamName.ShouldBe("seasonNumber");
        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AddMedia_SendsExplicitOptionsAndSnapshotsTags(bool search)
    {
        var tags = new[] { 4, 5 };
        using var handler = new Handler("""{"id":7,"tvdbId":123,"seasons":[{"seasonNumber":0,"monitored":true}]}""", HttpStatusCode.Created)
        {
            AfterDispatch = () => tags[0] = 99,
        };
        using var http = new HttpClient(handler);
        var request = new SonarrAddSeriesRequest
        {
            TvdbId = 123,
            Title = "Example",
            QualityProfileId = 2,
            RootFolderPath = "/media",
            Tags = tags,
            SearchForMissingEpisodes = search,
        };

        var item = await Create(http).AddSeriesAsync(request, Token);

        handler.Path.ShouldBe("/proxy/api/v3/series");
        handler.Method.ShouldBe(HttpMethod.Post);
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.GetProperty("tvdbId").GetInt32().ShouldBe(123);
        payload.RootElement.GetProperty("title").GetString().ShouldBe("Example");
        payload.RootElement.GetProperty("qualityProfileId").GetInt32().ShouldBe(2);
        payload.RootElement.GetProperty("rootFolderPath").GetString().ShouldBe("/media");
        payload.RootElement.GetProperty("monitored").GetBoolean().ShouldBeTrue();
        payload.RootElement.GetProperty("tags").EnumerateArray().Select(tag => tag.GetInt32()).ShouldBe([4, 5]);
        var addOptions = payload.RootElement.GetProperty("addOptions");
        addOptions.GetProperty("searchForMissingEpisodes").GetBoolean().ShouldBe(search);
        addOptions.GetProperty("monitor").GetString().ShouldBe("none");
        payload.RootElement.GetProperty("monitorNewItems").GetString().ShouldBe("all");
        payload.RootElement.GetProperty("seriesType").GetString().ShouldBe("standard");
        payload.RootElement.GetProperty("seasonFolder").GetBoolean().ShouldBeTrue();
        payload.RootElement.TryGetProperty("languageProfileId", out _).ShouldBeFalse();
        item.Seasons.Single().SeasonNumber.ShouldBe(0);
        item.Seasons.Single().Monitored.ShouldBeTrue();
        item.Id.ShouldBe(7);
        item.TvdbId.ShouldBe(123);
    }

    [Theory]
    [InlineData("""[{"propertyName":"TvdbId","errorCode":"SeriesExistsValidator","attemptedValue":"example-key"}]""", "AlreadyAdded")]
    [InlineData("""[{"propertyName":"RootFolderPath","errorMessage":"private-root"}]""", "InvalidRootFolder")]
    [InlineData("""{"error":"private-root"}""", null)]
    public async Task AddMedia_ReportsOnlyRecognizedValidationCodes(string body, string? code)
    {
        using var handler = new Handler(body, HttpStatusCode.BadRequest);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Create(http).AddSeriesAsync(AddRequest(), Token));

        error.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        error.ErrorCode.ShouldBe(code);
        error.ToString().ShouldNotContain("private-root");
        error.ToString().ShouldNotContain("example-key");
    }

    [Theory]
    [InlineData("""{"tvdbId":123}""")]
    [InlineData("""{"id":7,"tvdbId":124}""")]
    public async Task AddMedia_UnconfirmedWhenIdentityDoesNotMatch(string body)
    {
        using var handler = new Handler(body, HttpStatusCode.Created);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Create(http).AddSeriesAsync(AddRequest(), Token));

        error.Message.ShouldContain("unconfirmed");
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData("episode", "/proxy/api/v3/release?episodeId=7")]
    [InlineData("season", "/proxy/api/v3/release?seriesId=7&seasonNumber=0")]
    public async Task InteractiveSearch_HonorsSelectionAndPreservesMapping(string mode, string path)
    {
        const string replies = """
            [
              {"guid":"magnet:?private-guid","indexerId":2,"title":"Candidate","size":9000000000,"approved":true,
               "downloadAllowed":true,"downloadUrl":"private-url","magnetUrl":"private-magnet",
               "infoHash":null,"seeders":null,"rejections":null,"seasonNumber":1,"mappedSeasonNumber":2,"mappedSeriesId":7,"episodeNumbers":[1],"mappedEpisodeNumbers":[2],"mappedEpisodeInfo":[{"id":8,"seasonNumber":2,"episodeNumber":2}]},
              {"rejected":true,"rejections":["Unknown match"],"mappedEpisodeNumbers":null,"mappedEpisodeInfo":null}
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
        candidates[0].SeasonNumber.ShouldBe(1);
        candidates[0].MappedSeasonNumber.ShouldBe(2);
        candidates[0].MappedEpisodeInfo!.Single().Id.ShouldBe(8);
        candidates[1].MappedSeriesId.ShouldBeNull();
        candidates[1].MappedSeasonNumber.ShouldBeNull();
        candidates[1].MappedEpisodeNumbers.ShouldBeNull();
        candidates[1].MappedEpisodeInfo.ShouldBeNull();
    }

    [Fact]
    public async Task InteractiveSearch_AcceptsEmptyList()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        (await FindReleases(Create(http), "episode", Token)).ShouldBeEmpty();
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
        using var handler = new Handler("""{"page":2,"pageSize":25,"totalRecords":1,"records":[{"id":12,"seriesId":7,"episodeIds":[8,9]}]}""");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var result = await client.GetBlocklistPageAsync(
            new SonarrBlocklistQuery { Page = 2, PageSize = 25, SeriesIds = [7, 9] }, Token);

        result.Page.ShouldBe(2);
        result.Records.Single().EpisodeIds.ShouldBe([8, 9]);
        handler.Path.ShouldBe("/proxy/api/v3/blocklist?page=2&pageSize=25&sortKey=date&sortDirection=descending&seriesIds=7&seriesIds=9");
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

        var error = await Should.ThrowAsync<SonarrException>(() => InvokeReleaseAction(Create(http), operation, Token));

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
            InvokeReleaseAction(services.GetRequiredService<ISonarrClient>(), operation, Token));

        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task InvalidReleaseArguments_SendNothing()
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        await Should.ThrowAsync<ArgumentException>(() => client.AddSeriesAsync(AddRequest() with { Tags = [5, 5] }, Token));
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() =>
            client.AddSeriesAsync(AddRequest() with { TvdbId = 0 }, Token));
        await Should.ThrowAsync<ArgumentException>(() =>
            client.AddSeriesAsync(AddRequest() with { Monitor = "skip" }, Token));
        Should.Throw<ArgumentOutOfRangeException>(() => FindReleases(client, "episode", Token, 0));
        Should.Throw<ArgumentOutOfRangeException>(() => client.SearchSeasonReleasesAsync(7, -1, Token));
        await Should.ThrowAsync<ArgumentException>(() => client.GrabReleaseAsync(" ", 1, Token));
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.GrabReleaseAsync("id", 0, Token));
        Should.Throw<ArgumentOutOfRangeException>(() => client.RemoveBlocklistItemAsync(0, Token));
        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData(SonarrQueueDownloadAction.RemoveWithData, false, false, "true", "false")]
    [InlineData(SonarrQueueDownloadAction.RemoveWithData, true, false, "true", "false")]
    [InlineData(SonarrQueueDownloadAction.RemoveWithData, true, true, "true", "false")]
    [InlineData(SonarrQueueDownloadAction.ChangeCategory, false, false, "false", "true")]
    [InlineData(SonarrQueueDownloadAction.ChangeCategory, true, false, "false", "true")]
    [InlineData(SonarrQueueDownloadAction.ChangeCategory, true, true, "false", "true")]
    [InlineData(SonarrQueueDownloadAction.LeaveInClient, false, false, "false", "false")]
    [InlineData(SonarrQueueDownloadAction.LeaveInClient, true, false, "false", "false")]
    [InlineData(SonarrQueueDownloadAction.LeaveInClient, true, true, "false", "false")]
    public async Task RemoveQueueItem_SendsExplicitActions(SonarrQueueDownloadAction action, bool blocklist,
        bool skipRedownload, string removeFromClient, string changeCategory)
    {
        using var handler = new Handler(skipRedownload ? "{}" : "");
        using var http = new HttpClient(handler);

        await Create(http).RemoveQueueItemAsync(12, new SonarrQueueRemoval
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
        var client = services.GetRequiredService<ISonarrClient>();

        var error = await Should.ThrowAsync<SonarrException>(() => client.RemoveQueueItemAsync(
            12, new SonarrQueueRemoval { Download = SonarrQueueDownloadAction.LeaveInClient }, Token));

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
        var removal = new SonarrQueueRemoval { Download = SonarrQueueDownloadAction.LeaveInClient };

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
                path.Contains("includeUnknownSeriesItems=", StringComparison.Ordinal).ShouldBe(explicitFilter);
                if (includeUnknown.HasValue)
                {
                    path.ShouldContain("includeUnknownSeriesItems=" + (includeUnknown.Value ? "true" : "false"));
                }
                var page = path.Contains("page=1&", StringComparison.Ordinal) ? 1 : 2;
                return $$"""{"page":{{page}},"pageSize":1,"totalRecords":2,"records":[{"id":{{page}},"seriesId":null,"downloadClientHasPostImportCategory":true}]}""";
            },
        };
        using var http = new HttpClient(handler);
        var client = Create(http);
        var ids = new List<int>();
        await foreach (var item in client.EnumerateQueueAsync(
            new SonarrQueueQuery { PageSize = 1, IncludeUnknownSeriesItems = includeUnknown }, cancellationToken: Token))
        {
            item.SeriesId.ShouldBeNull();
            item.EpisodeId.ShouldBeNull();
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
              "customFormats":[{"id":8,"name":"Audio"}],"customFormatScore":-20},
             {"languages":null,"customFormats":null},{}]
            """);
        using var http = new HttpClient(handler);
        var releases = await Create(http).SearchEpisodeReleasesAsync(7, Token);
        releases[0].Languages.Select(language => language.Name).ShouldBe(["English", "French"]);
        releases[0].CustomFormats.Single().Id.ShouldBe(8);
        releases[0].CustomFormatScore.ShouldBe(-20);
        releases[0].ToString().ShouldBe(nameof(SonarrRelease));
        releases[1].Languages.ShouldBeEmpty();
        releases[1].CustomFormats.ShouldBeEmpty();
        releases[2].Languages.ShouldBeEmpty();
        releases[2].CustomFormats.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("""{"id":7,"lastSearchTime":"2026-12-23T00:00:00Z"}""", 23)]
    [InlineData("""{"id":7,"lastSearchTime":null}""", null)]
    [InlineData("""{"id":7}""", null)]
    public async Task EpisodeSnapshot_MapsSearchTime(string body, int? day)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);
        var episode = (await Create(http).GetEpisodeAsync(7, Token))!;
        (episode.LastSearchTime?.Day).ShouldBe(day);
    }

    [Theory]
    [InlineData("""{"id":7,"seasons":[{"seasonNumber":1}]}""")]
    [InlineData("""{"id":7,"statistics":null,"seasons":[{"seasonNumber":1,"statistics":null}]}""")]
    public async Task SeriesStatistics_AllowMissingAndNullStatistics(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);
        var series = (await Create(http).GetSeriesAsync(7, Token))!;
        series.Statistics.ShouldBeNull();
        series.Seasons.Single().Statistics.ShouldBeNull();
    }

    [Fact]
    public async Task SeriesStatistics_MapCountsAndAirTimes()
    {
        using var handler = new Handler("""
            {"id":7,"statistics":{"seasonCount":1,"episodeFileCount":3,"episodeCount":6,
            "totalEpisodeCount":8,"sizeOnDisk":6000000000,"percentOfEpisodes":50},
            "seasons":[{"seasonNumber":1,"statistics":{"episodeFileCount":3,"episodeCount":6,
            "totalEpisodeCount":8,"sizeOnDisk":6000000000,"percentOfEpisodes":50,
            "nextAiring":"2026-12-25T00:00:00Z","previousAiring":"2026-12-23T00:00:00Z"}}]}
            """);
        using var http = new HttpClient(handler);
        var series = (await Create(http).GetSeriesAsync(7, Token))!;
        var aggregate = series.Statistics!;
        aggregate.SeasonCount.ShouldBe(1);
        aggregate.EpisodeFileCount.ShouldBe(3);
        aggregate.EpisodeCount.ShouldBe(6);
        aggregate.TotalEpisodeCount.ShouldBe(8);
        aggregate.SizeOnDisk.ShouldBe(6_000_000_000L);
        aggregate.PercentOfEpisodes.ShouldBe(50m);
        var season = series.Seasons.Single().Statistics!;
        (season.NextAiring?.Day).ShouldBe(25);
        (season.PreviousAiring?.Day).ShouldBe(23);
        season.PercentOfEpisodes.ShouldBe(50m);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task WantedEnumeration_PreservesEmbeddedSeriesOnEveryPage(bool cutoff)
    {
        using var handler = new Handler("")
        {
            Reply = request =>
            {
                request.RequestUri!.AbsolutePath.ShouldBe(cutoff ? "/proxy/api/v3/wanted/cutoff" : "/proxy/api/v3/wanted/missing");
                request.RequestUri.Query.ShouldContain("includeSeries=true");
                var page = request.RequestUri.Query.Contains("page=1&", StringComparison.Ordinal) ? 1 : 2;
                return $$"""{"page":{{page}},"pageSize":1,"totalRecords":2,"records":[{"id":{{page}},"series":{"id":7,"title":"Example"} }]}""";
            },
        };
        using var http = new HttpClient(handler);
        var query = new SonarrWantedQuery { IncludeSeries = true, PageSize = 1 };
        var client = Create(http);
        var episodes = cutoff
            ? client.EnumerateUpgradeNeededEpisodesAsync(query, cancellationToken: Token)
            : client.EnumerateMissingEpisodesAsync(query, cancellationToken: Token);
        await foreach (var episode in episodes)
        {
            episode.Series!.Title.ShouldBe("Example");
        }
        handler.Calls.ShouldBe(2);
    }

    [Theory]
    [InlineData("[{\"id\":7,\"monitored\":true}]", true)]
    [InlineData("[]", false)]
    [InlineData("[{\"id\":7,\"monitored\":true},{\"id\":8,\"monitored\":true}]", false)]
    [InlineData("[{\"id\":8,\"monitored\":true}]", false)]
    [InlineData("[{\"id\":7,\"monitored\":false}]", false)]
    [InlineData("[{\"id\":7}]", false)]
    [InlineData("[null]", false)]
    public async Task SetSeriesMonitored_UsesExactSelectionAndRequiresConfirmation(string after, bool confirmed)
    {
        using var handler = new Handler(after, HttpStatusCode.Accepted)
        {
            Reply = request =>
            {
                if (request.Method == HttpMethod.Get)
                {
                    request.RequestUri!.PathAndQuery.ShouldBe("/proxy/api/v3/series/7");
                    return """{"id":7,"monitored":false}""";
                }
                return after;
            },
        };
        using var http = new HttpClient(handler);
        var client = Create(http);
        if (confirmed)
        {
            (await client.SetSeriesMonitoredAsync(7, true, Token)).Monitored.ShouldBeTrue();
        }
        else
        {
            var error = await Should.ThrowAsync<SonarrException>(() => client.SetSeriesMonitoredAsync(7, true, Token));
            error.Message.ShouldContain("unconfirmed");
        }
        handler.Calls.ShouldBe(2);
        handler.Path.ShouldBe("/proxy/api/v3/series/editor");
        handler.Method.ShouldBe(HttpMethod.Put);
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.EnumerateObject().Count().ShouldBe(2);
        payload.RootElement.GetProperty("seriesIds").EnumerateArray().Single().GetInt32().ShouldBe(7);
        payload.RootElement.GetProperty("monitored").GetBoolean().ShouldBeTrue();
    }

    [Fact]
    public async Task SetSeriesMonitored_PreflightMustIdentifySeries()
    {
        using var handler = new Handler("""{"id":8,"monitored":false}""");
        using var http = new HttpClient(handler);
        await Should.ThrowAsync<SonarrException>(() => Create(http).SetSeriesMonitoredAsync(7, true, Token));
        handler.Calls.ShouldBe(1);
        handler.Method.ShouldBe(HttpMethod.Get);
    }

    private static SonarrAddSeriesRequest AddRequest() => new()
    {
        TvdbId = 123,
        Title = "Example",
        RootFolderPath = "/media",
        QualityProfileId = 2,
    };

    private static Task<IReadOnlyList<SonarrRelease>> FindReleases(
        ISonarrClient client, string mode, CancellationToken token, int id = 7) => mode == "episode"
            ? client.SearchEpisodeReleasesAsync(id, token)
            : client.SearchSeasonReleasesAsync(id, 0, token);

    private static Task InvokeReleaseAction(ISonarrClient client, string operation, CancellationToken token) => operation switch
    {
        "grab" => client.GrabReleaseAsync("private-guid", 2, token),
        "delete" => client.RemoveBlocklistItemAsync(12, token),
        "find" => FindReleases(client, "episode", token),
        "add" => client.AddSeriesAsync(AddRequest(), token),
        _ => throw new ArgumentException("Unexpected release operation.", nameof(operation)),
    };

    private static Task Invoke(ISonarrClient client, string operation, CancellationToken token) => operation switch
    {
        "read" => client.GetSeriesByTvdbIdAsync(123, token),
        "failed" => client.MarkHistoryItemFailedAsync(12, token),
        "search" => client.SearchEpisodesAsync([7, 8], token),
        "season" => client.SearchSeasonAsync(7, 0, token),
        _ => throw new ArgumentException("Unknown test operation.", nameof(operation)),
    };

    private static SonarrClient Create(HttpClient http) => new(http, Options.Create(new SonarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private static ServiceProvider Build(Handler handler)
    {
        var services = new ServiceCollection();
        services.AddSonarr(o => { o.BaseAddress = new Uri("https://example.test/proxy"); o.ApiKey = "example-key"; });
        services.AddHttpClient(SonarrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(SonarrClient.HttpClientName + "-standard", o =>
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
