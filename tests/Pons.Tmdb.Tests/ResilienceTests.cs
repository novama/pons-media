using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace Pons.Tmdb.Tests;

/// <summary>The ways the README gives to change or replace the resilience pipeline, checked end to end.</summary>
public sealed class ResilienceTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task StandardPipeline_RetriesNewCatalogOperations()
    {
        var handler = new FailingHandler();
        var services = Services(handler);
        services.Configure<HttpStandardResilienceOptions>(TmdbClient.HttpClientName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.FromMilliseconds(1);
            options.Retry.UseJitter = false;
        });
        using var provider = services.BuildServiceProvider();

        await Should.ThrowAsync<TmdbException>(() => provider.GetRequiredService<ITmdbClient>().DiscoverMoviesAsync(cancellationToken: Token));

        handler.Calls.ShouldBe(4);
    }

    [Fact]
    public async Task StandardPipeline_RetriesServerErrors()
    {
        var handler = new FailingHandler();
        var services = Services(handler);
        services.Configure<HttpStandardResilienceOptions>(TmdbClient.HttpClientName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.FromMilliseconds(1);
            options.Retry.UseJitter = false;
        });
        using var provider = services.BuildServiceProvider();

        await Should.ThrowAsync<TmdbException>(() => provider.GetRequiredService<TmdbClient>().GetMovieAsync(1, Token));

        handler.Calls.ShouldBe(4); // the first attempt and 3 retries, the default
    }

    [Fact]
    public async Task StandardPipeline_CanBeConfiguredByName()
    {
        var handler = new FailingHandler();
        var services = Services(handler);
        services.Configure<HttpStandardResilienceOptions>(TmdbClient.HttpClientName + "-standard", options =>
        {
            options.Retry.MaxRetryAttempts = 1;
            options.Retry.Delay = TimeSpan.FromMilliseconds(1);
        });
        using var provider = services.BuildServiceProvider();

        await Should.ThrowAsync<TmdbException>(() => provider.GetRequiredService<TmdbClient>().GetMovieAsync(1, Token));

        handler.Calls.ShouldBe(2);
    }

    [Fact]
    public async Task StandardPipeline_CanBeReplaced()
    {
        var handler = new FailingHandler();
        var services = Services(handler);
        // RemoveAllResilienceHandlers is still marked experimental by Microsoft.
#pragma warning disable EXTEXP0001
        services.AddHttpClient(TmdbClient.HttpClientName)
            .RemoveAllResilienceHandlers()
            .AddResilienceHandler("custom", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(5)));
#pragma warning restore EXTEXP0001
        using var provider = services.BuildServiceProvider();

        await Should.ThrowAsync<TmdbException>(() => provider.GetRequiredService<TmdbClient>().GetMovieAsync(1, Token));

        handler.Calls.ShouldBe(1);
    }

    private static ServiceCollection Services(FailingHandler handler)
    {
        var services = new ServiceCollection();
        services.AddTmdb(options => options.AccessToken = "test-token");
        services.AddHttpClient(TmdbClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        return services;
    }

    private sealed class FailingHandler : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        }
    }
}
