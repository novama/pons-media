using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.Sonarr.Tests;

public sealed class ClientTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("Status", "system/status")]
    [InlineData("Health", "health")]
    [InlineData("Profiles", "qualityprofile")]
    [InlineData("Folders", "rootfolder")]
    [InlineData("Tags", "tag")]
    [InlineData("Library", "series")]
    [InlineData("Resource", "series/7")]
    [InlineData("Lookup", "series/lookup?term=A%20%26%20B%2B%2F%E9%9B%AA")]
    [InlineData("Queue", "queue?page=2&pageSize=12")]
    [InlineData("History", "history?page=2&pageSize=12")]
    [InlineData("Episodes", "episode?seriesId=7")]
    [InlineData("Episode", "episode/8")]
    public async Task ContractRoutes_UseGetAuthenticationAndProxyPrefix(string fixture, string route)
    {
        var json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Responses", fixture + ".json"), Token);
        using var handler = new RecordingHandler(json);
        using var http = new HttpClient(handler);
        ISonarrClient client = Create(http);
        switch (fixture)
        {
            case "Status":
                (await client.GetSystemStatusAsync(Token)).ShouldNotBeNull();
                break;
            case "Health":
                (await client.GetHealthAsync(Token)).ShouldNotBeNull();
                break;
            case "Profiles":
                (await client.GetQualityProfilesAsync(Token)).ShouldNotBeNull();
                break;
            case "Folders":
                (await client.GetRootFoldersAsync(Token)).ShouldNotBeNull();
                break;
            case "Tags":
                (await client.GetTagsAsync(Token)).ShouldNotBeNull();
                break;
            case "Library":
                (await client.GetAllSeriesAsync(Token)).ShouldNotBeNull();
                break;
            case "Resource":
                (await client.GetSeriesAsync(7, Token)).ShouldNotBeNull();
                break;
            case "Lookup":
                (await client.LookupSeriesAsync("A & B+/雪", Token)).ShouldNotBeNull();
                break;
            case "Queue":
                (await client.GetQueueAsync(2, 12, Token)).ShouldNotBeNull();
                break;
            case "History":
                (await client.GetHistoryAsync(2, 12, Token)).ShouldNotBeNull();
                break;
            case "Episodes":
                (await client.GetEpisodesAsync(7, Token)).ShouldNotBeNull();
                break;
            case "Episode":
                (await client.GetEpisodeAsync(8, Token)).ShouldNotBeNull();
                break;
        }
        handler.Uri!.PathAndQuery.ShouldBe("/proxy/api/v3/" + route);
        handler.Method.ShouldBe(HttpMethod.Get);
        handler.Key.ShouldBe("test-key");
        handler.Accept.ShouldBe("application/json");
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(404)]
    [InlineData(429)]
    [InlineData(500)]
    public async Task ApiFailure_PreservesStatusAndDoesNotExposeBody(int status)
    {
        using var handler = new RecordingHandler("test-key secret response", (HttpStatusCode)status);
        using var http = new HttpClient(handler);
        var error = await Assert.ThrowsAsync<SonarrException>(() => Create(http).GetSystemStatusAsync(Token));
        error.StatusCode.ShouldBe((HttpStatusCode)status);
        error.Message.ShouldNotContain("test-key");
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("[]")]
    public async Task InvalidResponse_ThrowsProviderException(string json)
    {
        using var handler = new RecordingHandler(json);
        using var http = new HttpClient(handler);
        await Assert.ThrowsAsync<SonarrException>(() => Create(http).GetSystemStatusAsync(Token));
    }

    [Fact]
    public void Registration_BindsConfigurationAndResolvesInterface()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Custom:BaseAddress"] = "http://localhost/proxy",
            ["Custom:ApiKey"] = "test-key",
        }).Build();
        var services = new ServiceCollection();
        services.AddSonarr(configuration, "Custom");
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IStartupValidator>().Validate();
        provider.GetRequiredService<ISonarrClient>().ShouldBeOfType<SonarrClient>();
        provider.GetRequiredService<SonarrClient>().ShouldNotBeNull();
    }

    [Theory]
    [InlineData(null, "key")]
    [InlineData("file:///media", "key")]
    [InlineData("https://example.test/?key=x", "key")]
    [InlineData("https://example.test/#fragment", "key")]
    [InlineData("https://example.test", " ")]
    [InlineData("https://example.test", "key\r\nvalue")]
    public void InvalidSettings_FailAtStartup(string? address, string key)
    {
        var services = new ServiceCollection();
        services.AddSonarr(o => { o.BaseAddress = address is null ? null : new Uri(address); o.ApiKey = key; });
        using var provider = services.BuildServiceProvider();
        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    [Fact]
    public void InvalidBodyTimeout_FailsForDirectConstruction()
    {
        using var http = new HttpClient();
        Assert.Throws<OptionsValidationException>(() => new SonarrClient(http, Options.Create(new SonarrOptions
        {
            BaseAddress = new Uri("https://example.test/"),
            ApiKey = "key",
            ResponseBodyTimeout = TimeSpan.Zero,
        })));
    }

    [Fact]
    public void InvalidPaging_FailsBeforeSending()
    {
        using var handler = new RecordingHandler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetQueueAsync(0, 50, Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetHistoryAsync(1, 0, Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetSeriesAsync(0, Token); });
        Assert.Throws<ArgumentException>(() => { _ = client.LookupSeriesAsync(" ", Token); });
        handler.Calls.ShouldBe(0);
    }

    private static SonarrClient Create(HttpClient http) => new(http, Options.Create(new SonarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "test-key",
    }));

    private sealed class RecordingHandler(string json, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        public Uri? Uri { get; private set; }
        public HttpMethod? Method { get; private set; }
        public string? Key { get; private set; }
        public string? Accept { get; private set; }
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Calls++;
            Uri = request.RequestUri;
            Method = request.Method;
            Key = request.Headers.GetValues("X-Api-Key").Single();
            Accept = request.Headers.Accept.Single().MediaType;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json) });
        }
    }
}
