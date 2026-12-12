using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Sonarr.Tests;

public sealed class ModelTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Queue_DeserializesPagingAndForwardCompatibleStatus()
    {
        using var http = Create("Queue");
        var result = await Client(http).GetQueueAsync(cancellationToken: Token);
        result.TotalRecords.ShouldBe(99);
        result.Records.Single().SizeLeft.ShouldBe(12.5);
        result.Records.Single().Status.ShouldBe("futureValue");
        result.Records.Single().Quality!.Quality!.Name.ShouldBe("HDTV");
    }

    [Fact]
    public async Task History_DeserializesDatesAndMetadata()
    {
        using var http = Create("History");
        var result = await Client(http).GetHistoryAsync(cancellationToken: Token);
        result.Records.Single().Date!.Value.Offset.ShouldBe(TimeSpan.Zero);
        result.Records.Single().Data["indexer"].ShouldBe("Example");
    }

    [Fact]
    public async Task Resource_NullCollectionsAreEmptyAnd404IsNull()
    {
        using var http = Create("Resource");
        var item = await Client(http).GetSeriesAsync(7, Token);
        item!.Id.ShouldBe(7);
        item.Genres.ShouldBeEmpty();
        using var missing = new HttpClient(new Handler("", HttpStatusCode.NotFound));
        (await Client(missing).GetSeriesAsync(7, Token)).ShouldBeNull();
    }

    [Fact]
    public async Task History_NullMetadataIsAnEmptyDictionary()
    {
        using var http = new HttpClient(new Handler("""{"records":[{"data":null}]}"""));
        var history = await Client(http).GetHistoryAsync(cancellationToken: Token);
        history.Records.Single().Data.ShouldBeEmpty();
        using var nullableHttp = new HttpClient(new Handler("""{"records":[{"data":{"optional":null}}]}"""));
        var nullableHistory = await Client(nullableHttp).GetHistoryAsync(cancellationToken: Token);
        nullableHistory.Records.Single().Data["optional"].ShouldBeNull();
    }
    private static HttpClient Create(string fixture) => new(new Handler(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Responses", fixture + ".json"))));

    private static SonarrClient Client(HttpClient http) => new(http, Options.Create(new SonarrOptions
    {
        BaseAddress = new Uri("https://example.test/"),
        ApiKey = "key",
    }));

    private sealed class Handler(string json, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json) });
    }
}
