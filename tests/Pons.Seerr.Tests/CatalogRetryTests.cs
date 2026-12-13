using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace Pons.Seerr.Tests;

public sealed class CatalogRetryTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("movie")]
    [InlineData("tv")]
    [InlineData("season")]
    public async Task GenericCatalog500_RetriesThenRemainsHttpFailure(string resource)
    {
        using var handler = new Handler(resource, _ => HttpStatusCode.InternalServerError);
        using var provider = Provider(handler);

        var error = await Should.ThrowAsync<SeerrException>(() => Read(provider, resource));

        error.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        handler.Calls.ShouldBe(2);
        handler.BodyReads.ShouldBe(0);
        error.Message.ShouldNotContain("Unable to retrieve");
    }

    [Theory]
    [InlineData("movie")]
    [InlineData("tv")]
    [InlineData("season")]
    public async Task TransientCatalog500_CanRecoverInsteadOfBeingMappedToNotFound(string resource)
    {
        using var handler = new Handler(resource, attempt => attempt == 1
            ? HttpStatusCode.InternalServerError : HttpStatusCode.OK);
        using var provider = Provider(handler);

        (await Read(provider, resource)).ShouldNotBeNull();

        handler.Calls.ShouldBe(2);
    }

    [Theory]
    [InlineData("movie")]
    [InlineData("tv")]
    [InlineData("season")]
    public async Task Actual404_ReturnsNullWithoutRetries(string resource)
    {
        using var handler = new Handler(resource, _ => HttpStatusCode.NotFound);
        using var provider = Provider(handler);

        (await Read(provider, resource)).ShouldBeNull();

        handler.Calls.ShouldBe(1);
    }

    private static async Task<object?> Read(IServiceProvider provider, string resource)
    {
        var client = provider.GetRequiredService<ISeerrClient>();
        return resource switch
        {
            "movie" => await client.GetMovieAsync(7, cancellationToken: Token),
            "tv" => await client.GetTvAsync(7, cancellationToken: Token),
            _ => await client.GetSeasonAsync(7, 1, cancellationToken: Token),
        };
    }

    private static ServiceProvider Provider(Handler handler)
    {
        var services = new ServiceCollection();
        services.AddSeerr(options =>
        {
            options.BaseAddress = new Uri("https://example.test/");
            options.ApiKey = "test-key";
        });
        services.AddHttpClient(SeerrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(SeerrClient.HttpClientName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.UseJitter = false;
            options.Retry.MaxRetryAttempts = 1;
        });
        return services.BuildServiceProvider();
    }

    private sealed class Handler(string resource, Func<int, HttpStatusCode> status) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal int BodyReads { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Method.ShouldBe(HttpMethod.Get);
            Calls++;
            var code = status(Calls);
            var label = resource == "movie" ? "movie" : resource == "tv" ? "series" : "season";
            HttpContent content = code == HttpStatusCode.OK
                ? new StringContent("""{"id":7,"seasonNumber":1}""")
                : new UnreadErrorContent("{\"message\":\"Unable to retrieve " + label + ".\"}", () => BodyReads++);
            return Task.FromResult(new HttpResponseMessage(code) { Content = content });
        }
    }

    private sealed class UnreadErrorContent(string body, Action read) : HttpContent
    {
        protected override bool TryComputeLength(out long length)
        {
            length = Encoding.UTF8.GetByteCount(body);
            return true;
        }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            read();
            return stream.WriteAsync(Encoding.UTF8.GetBytes(body)).AsTask();
        }

        protected override Task<Stream> CreateContentReadStreamAsync(CancellationToken cancellationToken)
        {
            read();
            return Task.FromResult<Stream>(new MemoryStream(Encoding.UTF8.GetBytes(body)));
        }
    }
}
