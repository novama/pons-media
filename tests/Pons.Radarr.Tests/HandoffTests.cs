using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace Pons.Radarr.Tests;

public sealed class HandoffTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;
    private const string Before = "{\"id\":7,\"monitored\":true,\"futureSetting\":{\"preserve\":true}}";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Monitoring_UsesOnlySelectedIdsAndConfirmsExplicitState(bool monitored)
    {
        var after = "[{\"id\":7,\"monitored\":" + (monitored ? "true" : "false") + "}]";
        using var handler = new Handler(new Reply(Before), new Reply(after, HttpStatusCode.Accepted));
        using var http = new HttpClient(handler);
        IRadarrClient client = Create(http);

        var result = await client.SetMovieMonitoredAsync(7, monitored, Token);

        result.Id.ShouldBe(7);
        result.Monitored.ShouldBe(monitored);
        result.HasMonitoredValue.ShouldBeTrue();
        handler.Requests.Count.ShouldBe(2);
        handler.Requests[0].Method.ShouldBe(HttpMethod.Get);
        handler.Requests[0].Path.ShouldBe("/proxy/api/v3/movie/7");
        var write = handler.Requests[1];
        write.Method.ShouldBe(HttpMethod.Put);
        write.Path.ShouldBe("/proxy/api/v3/movie/editor");
        using var document = JsonDocument.Parse(write.Body!);
        document.RootElement.EnumerateObject().Count().ShouldBe(2);
        document.RootElement.GetProperty("movieIds").EnumerateArray().Select(i => i.GetInt32()).ShouldBe([7]);
        document.RootElement.GetProperty("monitored").GetBoolean().ShouldBe(monitored);
        handler.DisposedResponses.ShouldBe(2);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"id\":9}")]
    [InlineData("null")]
    [InlineData("[]")]
    public async Task IncompletePreflight_DoesNotSendMutation(string before)
    {
        using var handler = new Handler(new Reply(before));
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<RadarrException>(() => Create(http).SetMovieMonitoredAsync(7, false, Token));

        handler.Requests.Count.ShouldBe(1);
        handler.Requests[0].Method.ShouldBe(HttpMethod.Get);
    }

    [Theory]
    [InlineData("[{\"id\":7}]")]
    [InlineData("[{\"id\":9,\"monitored\":false}]")]
    [InlineData("[null]")]
    [InlineData("[{\"id\":7,\"monitored\":true}]")]
    [InlineData("null")]
    public async Task IncompleteMutationReply_IsNotAnAcknowledgment(string after)
    {
        using var handler = new Handler(new Reply(Before), new Reply(after));
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).SetMovieMonitoredAsync(7, false, Token));

        error.Message.ShouldContain("unconfirmed");
        handler.Requests.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData("{}", false, false)]
    [InlineData("{\"monitored\":null}", false, false)]
    [InlineData("{\"monitored\":false}", true, false)]
    [InlineData("{\"monitored\":true}", true, true)]
    [InlineData("{\"hasMonitoredValue\":true}", false, false)]
    public async Task MonitoringPresence_DistinguishesMissingAndExplicitFalse(string body, bool present, bool monitored)
    {
        using var handler = new Handler(new Reply(body));
        using var http = new HttpClient(handler);

        var snapshot = (await Create(http).GetMovieAsync(7, Token))!;

        snapshot.HasMonitoredValue.ShouldBe(present);
        snapshot.Monitored.ShouldBe(monitored);
    }

    [Theory]
    [InlineData("list")]
    [InlineData("single")]
    [InlineData("rescan")]
    public async Task Commands_PreserveIdentitiesAndUnknownStatesWithoutPolling(string operation)
    {
        var body = """{"id":12,"name":"RescanMovie","status":"futureState","result":"unknown","body":{"movieId":7},"future":true}""";
        using var handler = new Handler(new Reply(operation == "list" ? "[" + body + "]" : body));
        using var http = new HttpClient(handler);
        var client = Create(http);

        var result = operation == "list" ? (await client.GetCommandsAsync(Token)).Single() :
            operation == "single" ? (await client.GetCommandAsync(12, Token))! : await client.RescanMovieAsync(7, Token);

        result.Id.ShouldBe(12);
        result.Status.ShouldBe("futureState");
        result.Body!.Value.GetProperty("movieId").GetInt32().ShouldBe(7);
        result.AdditionalData["future"].GetBoolean().ShouldBeTrue();
        handler.Requests.Count.ShouldBe(1);
        handler.Requests[0].Path.ShouldBe(operation == "single" ? "/proxy/api/v3/command/12" : "/proxy/api/v3/command");
        if (operation == "rescan")
        {
            handler.Requests[0].Method.ShouldBe(HttpMethod.Post);
            using var payload = JsonDocument.Parse(handler.Requests[0].Body!);
            payload.RootElement.EnumerateObject().Count().ShouldBe(2);
            payload.RootElement.GetProperty("name").GetString().ShouldBe("RescanMovie");
            payload.RootElement.GetProperty("movieId").GetInt32().ShouldBe(7);
        }
        else
        {
            handler.Requests[0].Method.ShouldBe(HttpMethod.Get);
            handler.Requests[0].Body.ShouldBeNull();
        }
        handler.DisposedResponses.ShouldBe(1);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"id\":0,\"name\":\"RescanMovie\"}")]
    [InlineData("{\"id\":12,\"name\":\"Search\"}")]
    public async Task UnidentifiedRescan_IsUnconfirmed(string body)
    {
        using var handler = new Handler(new Reply(body));
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).RescanMovieAsync(7, Token));

        error.Message.ShouldContain("unconfirmed");
        handler.Requests.Count.ShouldBe(1);
    }

    [Fact]
    public async Task MissingCommand_IsNotEvidenceOfCompletion()
    {
        using var handler = new Handler(new Reply("private", HttpStatusCode.NotFound));
        using var http = new HttpClient(handler);

        (await Create(http).GetCommandAsync(12, Token)).ShouldBeNull();
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task FailedSubmission_PreservesStatusWithoutProviderBody(HttpStatusCode status)
    {
        using var handler = new Handler(new Reply("private-body", status));
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).RescanMovieAsync(7, Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private-body");
        handler.Requests.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("read")]
    [InlineData("rescan")]
    [InlineData("monitor")]
    [InlineData("rescan-network")]
    [InlineData("monitor-network")]
    public async Task DefaultPipeline_RetriesReadsButNeverReplaysMutations(string operation)
    {
        using var handler = new Handler(operation == "read" ? [new Reply("private", HttpStatusCode.ServiceUnavailable), new Reply("[]")] :
            operation.StartsWith("monitor", StringComparison.Ordinal) ? [new Reply(Before), new Reply("private", HttpStatusCode.ServiceUnavailable)] : [new Reply("private", HttpStatusCode.ServiceUnavailable)]);
        handler.ThrowOnMutation = operation.EndsWith("-network", StringComparison.Ordinal);
        var services = new ServiceCollection();
        services.AddRadarr(o => { o.BaseAddress = new Uri("https://example.test/proxy"); o.ApiKey = "example-key"; });
        services.AddHttpClient(RadarrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(RadarrClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IRadarrClient>();

        if (operation == "read")
        {
            (await client.GetCommandsAsync(Token)).ShouldBeEmpty();
            handler.Requests.Count.ShouldBe(2);
        }
        else
        {
            Func<Task> action = operation.StartsWith("monitor", StringComparison.Ordinal)
                ? () => client.SetMovieMonitoredAsync(7, false, Token)
                : () => client.RescanMovieAsync(7, Token);
            if (handler.ThrowOnMutation)
            {
                await Should.ThrowAsync<HttpRequestException>(action);
            }
            else
            {
                var error = await Should.ThrowAsync<RadarrException>(action);
                error.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
            }
            handler.Requests.Count(r => r.Method != HttpMethod.Get).ShouldBe(1);
        }
    }

    [Fact]
    public void InvalidSelections_AreRejectedBeforeHttp()
    {
        using var handler = new Handler();
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentException>(() => client.GetCommandAsync(0, Token));
        Should.Throw<ArgumentException>(() => client.RescanMovieAsync(0, Token));
        Should.Throw<ArgumentException>(() => client.SetMovieMonitoredAsync(0, false, Token));

        handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("[null]")]
    [InlineData("null")]
    [InlineData("{}")]
    public async Task InvalidCommandArray_IsNotAnIdleSnapshot(string body)
    {
        using var handler = new Handler(new Reply(body));
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<RadarrException>(() => Create(http).GetCommandsAsync(Token));

        handler.DisposedResponses.ShouldBe(1);
    }

    [Fact]
    public async Task MonitoringCancellation_AfterDispatchDoesNotReplayOrInferSuccess()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        using var handler = new Handler(new Reply(Before));
        handler.OnMutation = cancellation.Cancel;
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<OperationCanceledException>(() => Create(http).SetMovieMonitoredAsync(7, false, cancellation.Token));

        handler.Requests.Count(r => r.Method == HttpMethod.Put).ShouldBe(1);
        handler.Requests.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task FailedIdentityPreflight_ReportsStatusWithoutSendingAWrite(HttpStatusCode status)
    {
        using var handler = new Handler(new Reply("private", status));
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).SetMovieMonitoredAsync(7, false, Token));

        error.StatusCode.ShouldBe(status);
        handler.Requests.Single().Method.ShouldBe(HttpMethod.Get);
    }

    private static RadarrClient Create(HttpClient http) => new(http, Options.Create(new RadarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private sealed record Reply(string Body, HttpStatusCode Status = HttpStatusCode.OK);
    private sealed record Sent(HttpMethod Method, string Path, string? Body);

    private sealed class Handler(params Reply[] replies) : HttpMessageHandler
    {
        private readonly Queue<Reply> _replies = new(replies);
        internal List<Sent> Requests { get; } = [];
        internal int DisposedResponses { get; private set; }
        internal bool ThrowOnMutation { get; set; }
        internal Action? OnMutation { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add(new Sent(request.Method, request.RequestUri!.PathAndQuery, body));
            if (request.Method != HttpMethod.Get)
            {
                OnMutation?.Invoke();
                cancellationToken.ThrowIfCancellationRequested();
            }
            if (ThrowOnMutation && request.Method != HttpMethod.Get)
            {
                throw new HttpRequestException("Synthetic connection interruption after dispatch.");
            }
            var reply = _replies.Dequeue();
            return new HttpResponseMessage(reply.Status) { Content = new TrackedContent(reply.Body, () => DisposedResponses++) };
        }
    }

    private sealed class TrackedContent(string body, Action dispose) : StringContent(body)
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            { dispose(); }
            base.Dispose(disposing);
        }
    }
}
