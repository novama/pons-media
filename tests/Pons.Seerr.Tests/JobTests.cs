using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace Pons.Seerr.Tests;

public sealed class JobTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;
    private const string Job = """{"id":"plex-full-scan","name":"Full scan","type":"process","interval":"hours","cronSchedule":"0 0 * * *","nextExecutionTime":null,"running":true}""";

    [Fact]
    public async Task JobList_PreservesProviderTypesSchedulesAndUnknownRunningValues()
    {
        using var handler = new SeerrTestHandler("""
            [{"id":"sync","name":"Sync","type":"futureType","interval":"minutes","cronSchedule":"*/5 * * * *",
              "nextExecutionTime":"2026-12-12T12:00:00Z","running":false,"future":7},
             {"id":"unknown"},{"id":"nullable","running":null}]
            """);
        using var http = new HttpClient(handler);

        var jobs = await SeerrTestHandler.Client(http).GetJobsAsync(Token);

        jobs[0].Id.ShouldBe("sync");
        jobs[0].Type.ShouldBe("futureType");
        jobs[0].Interval.ShouldBe("minutes");
        jobs[0].CronSchedule.ShouldBe("*/5 * * * *");
        jobs[0].NextExecutionTime.ShouldBe(new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero));
        jobs[0].Running.ShouldBe(false);
        jobs[1].Running.ShouldBeNull();
        jobs[2].Running.ShouldBeNull();
        jobs[0].AdditionalData["future"].GetInt32().ShouldBe(7);
        handler.Path.ShouldBe("/proxy/api/v1/settings/jobs");
        handler.Method.ShouldBe(HttpMethod.Get);
        handler.Body.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("run")]
    [InlineData("cancel")]
    public async Task JobActions_ReturnImmediateSnapshotsWithoutPollingOrAssumingIdle(string action)
    {
        using var handler = new SeerrTestHandler(Job);
        using var http = new HttpClient(handler);
        ISeerrClient client = SeerrTestHandler.Client(http);

        var job = action == "run" ? await client.RunJobAsync("plex-full-scan", Token) : await client.CancelJobAsync("plex-full-scan", Token);

        job.Id.ShouldBe("plex-full-scan");
        job.Running.ShouldBe(true);
        job.NextExecutionTime.ShouldBeNull();
        handler.Path.ShouldBe("/proxy/api/v1/settings/jobs/plex-full-scan/" + action);
        handler.Method.ShouldBe(HttpMethod.Post);
        handler.Body.ShouldBeNull();
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task OpaqueJobId_IsEscapedAsOnePathSegment()
    {
        using var handler = new SeerrTestHandler("""{"id":"example ?#雪","running":false}""");
        using var http = new HttpClient(handler);

        await SeerrTestHandler.Client(http).RunJobAsync("example ?#雪", Token);

        handler.Path.ShouldBe("/proxy/api/v1/settings/jobs/example%20%3F%23%E9%9B%AA/run");
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"id\":\"other-job\"}")]
    [InlineData("null")]
    [InlineData("[]")]
    public async Task InvalidJobAcknowledgment_IsNotSuccess(string body)
    {
        using var handler = new SeerrTestHandler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<SeerrException>(() => SeerrTestHandler.Client(http).RunJobAsync("plex-full-scan", Token));

        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData("run", HttpStatusCode.NotFound)]
    [InlineData("cancel", HttpStatusCode.NotFound)]
    [InlineData("run", HttpStatusCode.Forbidden)]
    [InlineData("cancel", HttpStatusCode.Conflict)]
    public async Task JobActionErrors_PreserveStatusAndExcludePrivateValues(string action, HttpStatusCode status)
    {
        using var handler = new SeerrTestHandler("private-body", status);
        using var http = new HttpClient(handler);
        var client = SeerrTestHandler.Client(http);

        var error = await Should.ThrowAsync<SeerrException>(() => action == "run" ? client.RunJobAsync("private-job", Token) : client.CancelJobAsync("private-job", Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private-job");
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("[null]")]
    [InlineData("invalid")]
    public async Task InvalidJobList_IsNotAnIdleSnapshot(string body)
    {
        using var handler = new SeerrTestHandler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<SeerrException>(() => SeerrTestHandler.Client(http).GetJobsAsync(Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("a/b")]
    [InlineData("a\\b")]
    [InlineData("job\r\n")]
    public void InvalidJobIds_AreRejectedBeforeHttp(string? id)
    {
        using var handler = new SeerrTestHandler(Job);
        using var http = new HttpClient(handler);
        var client = SeerrTestHandler.Client(http);

        Should.Throw<ArgumentException>(() => client.RunJobAsync(id!, Token));
        Should.Throw<ArgumentException>(() => client.CancelJobAsync(id!, Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("get", false)]
    [InlineData("run", false)]
    [InlineData("cancel", false)]
    [InlineData("run", true)]
    [InlineData("cancel", true)]
    public async Task DefaultPipeline_RetriesJobReadsButDoesNotReplayJobActions(string operation, bool networkFailure)
    {
        using var handler = new AttemptsHandler { NetworkFailure = networkFailure };
        var services = new ServiceCollection();
        services.AddSeerr(o => { o.BaseAddress = new Uri("https://example.test/"); o.ApiKey = "test-key"; });
        services.AddHttpClient(SeerrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(SeerrClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<ISeerrClient>();

        if (operation == "get")
        {
            (await client.GetJobsAsync(Token)).ShouldBeEmpty();
            handler.Calls.ShouldBe(2);
        }
        else
        {
            Func<Task> action = operation == "run" ? () => client.RunJobAsync("plex-full-scan", Token) : () => client.CancelJobAsync("plex-full-scan", Token);
            if (networkFailure)
            {
                await Should.ThrowAsync<HttpRequestException>(action);
            }
            else
            {
                await Should.ThrowAsync<SeerrException>(action);
            }
            handler.Calls.ShouldBe(1);
        }
    }

    private sealed class AttemptsHandler : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal bool NetworkFailure { get; init; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            if (NetworkFailure)
            {
                throw new HttpRequestException("Synthetic uncertain job-action result.");
            }
            return Task.FromResult(new HttpResponseMessage(Calls == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK)
            {
                Content = new StringContent("[]"),
            });
        }
    }
}
