using System.Net;
using System.Text.Json;

namespace Pons.Seerr.Tests;

public sealed class MutationTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("movie", "POST", "request")]
    [InlineData("all-tv", "POST", "request")]
    [InlineData("tv-seasons", "POST", "request")]
    [InlineData("update", "PUT", "request/12")]
    [InlineData("approve", "POST", "request/12/approve")]
    [InlineData("decline", "POST", "request/12/decline")]
    [InlineData("retry", "POST", "request/12/retry")]
    [InlineData("delete", "DELETE", "request/12")]
    public async Task Mutations_UseExplicitMethodsAndWireShapes(string operation, string method, string path)
    {
        using var handler = new SeerrTestHandler(operation == "delete" ? "" : await SeerrTestHandler.Fixture("request"),
            operation == "delete" ? HttpStatusCode.NoContent : operation is "movie" or "all-tv" or "tv-seasons" ? HttpStatusCode.Created : HttpStatusCode.OK);
        using var http = new HttpClient(handler);
        ISeerrClient client = SeerrTestHandler.Client(http);
        SeerrMediaRequest? result = null;

        switch (operation)
        {
            case "movie":
                result = await client.CreateRequestAsync(new SeerrCreateRequest { MediaType = "movie", MediaId = 550, ServerId = 0, Is4k = false, IgnoreQuota = false }, Token);
                break;
            case "all-tv":
                result = await client.CreateRequestAsync(new SeerrCreateRequest { MediaType = "tv", MediaId = 1396, Seasons = SeerrSeasonSelection.All }, Token);
                break;
            case "tv-seasons":
                result = await client.CreateRequestAsync(new SeerrCreateRequest { MediaType = "tv", MediaId = 1396, Seasons = SeerrSeasonSelection.FromSeasons([0, 2]), UserId = 2, TvdbId = 100, ProfileId = 3, RootFolder = "/tv" }, Token);
                break;
            case "update":
                result = await client.UpdateRequestAsync(12, new SeerrUpdateRequest { MediaType = "tv", Seasons = [0, 1], ServerId = 0, Is4k = false }, Token);
                break;
            case "approve":
                result = await client.ApproveRequestAsync(12, Token);
                break;
            case "decline":
                result = await client.DeclineRequestAsync(12, Token);
                break;
            case "retry":
                result = await client.RetryRequestAsync(12, Token);
                break;
            case "delete":
                await client.DeleteRequestAsync(12, Token);
                break;
        }

        handler.Method!.Method.ShouldBe(method);
        handler.Path.ShouldBe("/proxy/api/v1/" + path);
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
        if (result is not null)
        {
            result.Id.ShouldBe(12);
            result.AdditionalData["futureRequest"].GetString().ShouldBe("preserved");
        }
        if (operation is "movie" or "all-tv" or "tv-seasons" or "update")
        {
            using var body = JsonDocument.Parse(handler.Body!);
            var root = body.RootElement;
            root.GetProperty("mediaType").GetString().ShouldBe(operation == "movie" ? "movie" : "tv");
            root.TryGetProperty("languageProfileId", out _).ShouldBeFalse();
            if (operation == "movie")
            {
                root.GetProperty("mediaId").GetInt32().ShouldBe(550);
                root.GetProperty("serverId").GetInt32().ShouldBe(0);
                root.GetProperty("is4k").GetBoolean().ShouldBeFalse();
                root.GetProperty("ignoreQuota").GetBoolean().ShouldBeFalse();
                root.TryGetProperty("seasons", out _).ShouldBeFalse();
            }
            else if (operation == "all-tv")
            {
                root.GetProperty("seasons").GetString().ShouldBe("all");
                root.TryGetProperty("serverId", out _).ShouldBeFalse();
                root.TryGetProperty("is4k", out _).ShouldBeFalse();
            }
            else
            {
                root.GetProperty("seasons").EnumerateArray().Select(n => n.GetInt32()).ShouldBe(operation == "update" ? [0, 1] : [0, 2]);
            }
        }
        else
        {
            handler.Body.ShouldBeNull();
        }
    }

    [Theory]
    [InlineData("create")]
    [InlineData("update")]
    [InlineData("approve")]
    [InlineData("decline")]
    [InlineData("retry")]
    [InlineData("delete")]
    public async Task FailedMutations_PreserveErrorsIncludingNotFound(string operation)
    {
        using var handler = new SeerrTestHandler("private-response", HttpStatusCode.NotFound);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SeerrException>(() => Invoke(SeerrTestHandler.Client(http), operation, Token));

        error.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        error.Message.ShouldNotContain("private-response");
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task ConflictingRequestState_IsNotTreatedAsSuccess()
    {
        using var handler = new SeerrTestHandler("private", HttpStatusCode.Conflict);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SeerrException>(() => SeerrTestHandler.Client(http).ApproveRequestAsync(12, Token));

        error.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public void ExplicitSeasonSelection_CopiesTheInput()
    {
        int[] seasons = [0, 1];
        var selection = SeerrSeasonSelection.FromSeasons(seasons);

        seasons[0] = -1;

        selection.Seasons.ShouldBe([0, 1]);
        selection.IsAll.ShouldBeFalse();
        SeerrSeasonSelection.All.IsAll.ShouldBeTrue();
        Should.Throw<NotSupportedException>(() => ((IList<int>)selection.Seasons)[0] = 5);
    }

    internal static Task Invoke(ISeerrClient client, string operation, CancellationToken token) => operation switch
    {
        "create" => client.CreateRequestAsync(new SeerrCreateRequest { MediaType = "movie", MediaId = 550 }, token),
        "update" => client.UpdateRequestAsync(12, new SeerrUpdateRequest { MediaType = "movie" }, token),
        "approve" => client.ApproveRequestAsync(12, token),
        "decline" => client.DeclineRequestAsync(12, token),
        "retry" => client.RetryRequestAsync(12, token),
        _ => client.DeleteRequestAsync(12, token),
    };
}
