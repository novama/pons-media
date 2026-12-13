using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly.Timeout;

namespace Pons.Plex.Tests;

public sealed class FallbackRetryTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("success", true)]
    [InlineData("server", true)]
    [InlineData("rate-limit", true)]
    [InlineData("network", true)]
    [InlineData("timeout", true)]
    [InlineData("success", false)]
    public async Task LegacyScanFallback_IsSentOnce_AndNeverRetried(string outcome, bool useStandardResilience)
    {
        using var handler = new Handler(attempt => attempt == 1
            ? Reply(HttpStatusCode.MethodNotAllowed) : Answer(outcome));
        using var provider = Provider(handler, useStandardResilience);
        var client = provider.GetRequiredService<IPlexClient>();

        var error = await Record.ExceptionAsync(() => client.RefreshSectionAsync(7, "/private/folder", true, Token));

        handler.Methods.ShouldBe([HttpMethod.Post, HttpMethod.Get]);
        handler.Paths.Distinct(StringComparer.Ordinal).Count().ShouldBe(1);
        handler.Paths[0].ShouldContain("force=1");
        handler.Paths[0].ShouldContain("path=%2Fprivate%2Ffolder");
        handler.Contents.All(content => content.Disposed).ShouldBeTrue();
        AssertOutcome(error, outcome);
    }

    [Theory]
    [InlineData("server")]
    [InlineData("rate-limit")]
    [InlineData("network")]
    [InlineData("timeout")]
    public async Task InitialMutationFailure_DoesNotRetryOrTriggerLegacyFallback(string outcome)
    {
        using var handler = new Handler(_ => Answer(outcome));
        using var provider = Provider(handler);

        var error = await Record.ExceptionAsync(() =>
            provider.GetRequiredService<IPlexClient>().RefreshSectionAsync(7, cancellationToken: Token));

        handler.Methods.ShouldBe([HttpMethod.Post]);
        AssertOutcome(error, outcome);
    }

    [Theory]
    [InlineData("server")]
    [InlineData("rate-limit")]
    [InlineData("network")]
    [InlineData("timeout")]
    public async Task OrdinaryRead_RetainsDefaultTransientRetries(string failure)
    {
        using var handler = new Handler(attempt => attempt == 1 ? Answer(failure) :
            Reply(HttpStatusCode.OK, """{"MediaContainer":{"machineIdentifier":"example"}}"""));
        using var provider = Provider(handler);

        var identity = await provider.GetRequiredService<IPlexClient>().GetIdentityAsync(Token);

        identity.ShouldNotBeNull();
        handler.Methods.ShouldBe([HttpMethod.Get, HttpMethod.Get]);
    }

    private static ServiceProvider Provider(Handler handler, bool useStandardResilience = true)
    {
        var services = new ServiceCollection();
        services.AddPlex(options =>
        {
            options.BaseAddress = new Uri("https://example.test/proxy/");
            options.Token = "test-token";
            options.ClientIdentifier = "tests";
            options.Product = "Tests";
        }, registration => registration.UseStandardResilience = useStandardResilience);
        services.AddHttpClient(PlexClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(PlexClient.HttpClientName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.UseJitter = false;
            options.Retry.MaxRetryAttempts = 1;
        });
        return services.BuildServiceProvider();
    }

    private static HttpResponseMessage Answer(string outcome) => outcome switch
    {
        "server" => Reply(HttpStatusCode.ServiceUnavailable),
        "rate-limit" => Reply(HttpStatusCode.TooManyRequests),
        "network" => throw new HttpRequestException("Synthetic uncertain scan outcome."),
        "timeout" => throw new TimeoutRejectedException("Synthetic uncertain scan outcome."),
        _ => Reply(HttpStatusCode.OK),
    };

    private static void AssertOutcome(Exception? error, string outcome)
    {
        switch (outcome)
        {
            case "success":
                error.ShouldBeNull();
                break;
            case "network":
                error.ShouldBeOfType<HttpRequestException>();
                break;
            case "timeout":
                error.ShouldBeOfType<TimeoutRejectedException>();
                break;
            default:
                error.ShouldBeOfType<PlexException>().StatusCode.ShouldBe(outcome == "rate-limit"
                    ? HttpStatusCode.TooManyRequests : HttpStatusCode.ServiceUnavailable);
                break;
        }
    }

    private static HttpResponseMessage Reply(HttpStatusCode status, string body = "") =>
        new(status) { Content = new TrackedContent(body) };

    private sealed class Handler(Func<int, HttpResponseMessage> reply) : HttpMessageHandler
    {
        internal List<HttpMethod> Methods { get; } = [];
        internal List<string> Paths { get; } = [];
        internal List<TrackedContent> Contents { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Methods.Add(request.Method);
            Paths.Add(request.RequestUri!.PathAndQuery);
            var response = reply(Methods.Count);
            Contents.Add((TrackedContent)response.Content);
            return Task.FromResult(response);
        }
    }

    private sealed class TrackedContent(string body) : StringContent(body)
    {
        internal bool Disposed { get; private set; }
        protected override void Dispose(bool disposing)
        {
            Disposed = true;
            base.Dispose(disposing);
        }
    }
}
