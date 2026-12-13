using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace Pons.Sonarr.Tests;

public sealed class QueuedCancellationTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.NoContent)]
    public async Task CancelQueuedCommand_UsesBodyFreeDeleteWithoutReadingJson(HttpStatusCode status)
    {
        using var handler = new Handler(status);
        using var http = new HttpClient(handler);

        await Create(http).CancelQueuedCommandAsync(12, Token);

        handler.Calls.ShouldBe(1);
        handler.Path.ShouldBe("/proxy/api/v3/command/12");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task RefusedCancellation_PreservesStatusWithoutPrivateBody(HttpStatusCode status)
    {
        using var handler = new Handler(status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Create(http).CancelQueuedCommandAsync(12, Token));

        error.StatusCode.ShouldBe(status);
        error.ToString().ShouldNotContain("private-body");
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DefaultPipeline_NeverReplaysCancellation(bool networkFailure)
    {
        using var handler = new Handler(HttpStatusCode.ServiceUnavailable) { NetworkFailure = networkFailure };
        var services = new ServiceCollection();
        services.AddSonarr(o => { o.BaseAddress = new Uri("https://example.test/proxy"); o.ApiKey = "example-key"; });
        services.AddHttpClient(SonarrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(SonarrClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<ISonarrClient>();

        if (networkFailure)
        {
            await Should.ThrowAsync<HttpRequestException>(() => client.CancelQueuedCommandAsync(12, Token));
        }
        else
        {
            await Should.ThrowAsync<SonarrException>(() => client.CancelQueuedCommandAsync(12, Token));
        }

        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task CancellationAfterDispatch_IsNotAConfirmedServerOutcome()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        using var handler = new Handler(HttpStatusCode.OK) { AfterDispatch = cancellation.Cancel };
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<OperationCanceledException>(() => Create(http).CancelQueuedCommandAsync(12, cancellation.Token));

        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidCommandId_IsRejectedBeforeHttp(int id)
    {
        using var handler = new Handler(HttpStatusCode.OK);
        using var http = new HttpClient(handler);

        Should.Throw<ArgumentOutOfRangeException>(() => Create(http).CancelQueuedCommandAsync(id, Token));

        handler.Calls.ShouldBe(0);
    }

    private static SonarrClient Create(HttpClient http) => new(http, Options.Create(new SonarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private sealed class Handler(HttpStatusCode status) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal string? Path { get; private set; }
        internal bool Disposed { get; private set; }
        internal bool NetworkFailure { get; init; }
        internal Action? AfterDispatch { get; init; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            request.Method.ShouldBe(HttpMethod.Delete);
            request.Content.ShouldBeNull();
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            Calls++;
            Path = request.RequestUri!.PathAndQuery;
            AfterDispatch?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            if (NetworkFailure)
            {
                throw new HttpRequestException("Synthetic uncertain cancellation outcome.");
            }
            return Task.FromResult(new HttpResponseMessage(status) { Content = new TrackedContent(() => Disposed = true) });
        }
    }

    private sealed class TrackedContent(Action dispose) : StringContent("private-body-not-json")
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            { dispose(); }
            base.Dispose(disposing);
        }
    }
}
