using System.Net;
using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Time.Testing;
using Polly;

namespace Pons.OpenSubtitles.Tests;

public sealed class ResilienceTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ConcurrentRequests_ObserveOneSharedInterval(bool useStandardResilience)
    {
        var time = new FakeTimeProvider();
        using var handler = new AttemptHandler(time, retryFirst: false);
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(time);
        services.AddOpenSubtitles(o =>
        {
            o.ApiKey = "key";
            o.UserAgent = "Tests v1";
            o.MinRequestInterval = TimeSpan.FromSeconds(1);
        }, registration => registration.UseStandardResilience = useStandardResilience);
        services.AddHttpClient(OpenSubtitlesClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<OpenSubtitlesClient>();
        await client.GetLanguagesAsync(Token).WaitAsync(TimeSpan.FromSeconds(5), Token);
        var first = await handler.Attempts.Reader.ReadAsync(Token).AsTask().WaitAsync(TimeSpan.FromSeconds(5), Token);
        var next = client.GetLanguagesAsync(Token);
        next.IsCompleted.ShouldBeFalse();

        time.Advance(TimeSpan.FromSeconds(1));
        await next.WaitAsync(TimeSpan.FromSeconds(5), Token);

        var second = await handler.Attempts.Reader.ReadAsync(Token).AsTask().WaitAsync(TimeSpan.FromSeconds(5), Token);
        time.GetElapsedTime(first, second).ShouldBe(TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RetryAttempts_ObserveTheSharedRequestInterval(bool replacePipeline)
    {
        var time = new FakeTimeProvider();
        using var handler = new AttemptHandler(time);
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(time);
        services.AddOpenSubtitles(o =>
        {
            o.ApiKey = "key";
            o.UserAgent = "Tests v1";
            o.MinRequestInterval = TimeSpan.FromSeconds(1);
        }, registration => registration.UseStandardResilience = !replacePipeline);
        services.AddHttpClient(OpenSubtitlesClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(OpenSubtitlesClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        if (replacePipeline)
        {
            services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
                .AddResilienceHandler("custom", pipeline => pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    Delay = TimeSpan.Zero,
                    UseJitter = false,
                    MaxRetryAttempts = 1,
                }));
        }

        using var provider = services.BuildServiceProvider();
        var operation = provider.GetRequiredService<OpenSubtitlesClient>().GetLanguagesAsync(Token);
        var first = await handler.Attempts.Reader.ReadAsync(Token).AsTask().WaitAsync(TimeSpan.FromSeconds(5), Token);
        handler.Attempts.Reader.TryRead(out _).ShouldBeFalse();

        time.Advance(TimeSpan.FromSeconds(1));
        await operation.WaitAsync(TimeSpan.FromSeconds(5), Token);
        var second = await handler.Attempts.Reader.ReadAsync(Token).AsTask().WaitAsync(TimeSpan.FromSeconds(5), Token);

        time.GetElapsedTime(first, second).ShouldBeGreaterThanOrEqualTo(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task DownloadPost_TransientFailure_IsNotRetried()
    {
        using var handler = new AttemptHandler(TimeProvider.System);
        var services = new ServiceCollection();
        services.AddOpenSubtitles(o => { o.ApiKey = "key"; o.UserAgent = "Tests v1"; o.MinRequestInterval = TimeSpan.Zero; });
        services.AddHttpClient(OpenSubtitlesClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        using var provider = services.BuildServiceProvider();

        await Should.ThrowAsync<OpenSubtitlesException>(() =>
            provider.GetRequiredService<OpenSubtitlesClient>().GetDownloadAsync(1, Token));

        handler.Calls.ShouldBe(1);
    }

    private sealed class AttemptHandler(TimeProvider time, bool retryFirst = true) : HttpMessageHandler
    {
        public Channel<long> Attempts { get; } = Channel.CreateUnbounded<long>();
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Calls++;
            Attempts.Writer.TryWrite(time.GetTimestamp());
            return Task.FromResult(new HttpResponseMessage(retryFirst && Calls == 1
                ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK)
            {
                Content = new StringContent("""{"data":[]}""", System.Text.Encoding.UTF8, "application/json"),
            });
        }
    }
}
