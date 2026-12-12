using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.Bazarr.Tests;

public sealed class ClientTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("Status", "system/status")]
    [InlineData("Health", "system/health")]
    [InlineData("Profiles", "system/languages/profiles")]
    [InlineData("Jobs", "system/jobs")]
    [InlineData("Episodes", "episodes?seriesid%5B%5D=7")]
    [InlineData("Movies", "movies?start=4&length=12")]
    [InlineData("Series", "series?start=4&length=12")]
    [InlineData("WantedMovies", "movies/wanted?start=4&length=12")]
    [InlineData("WantedEpisodes", "episodes/wanted?start=4&length=12")]
    [InlineData("MovieHistory", "movies/history?start=4&length=12")]
    [InlineData("EpisodeHistory", "episodes/history?start=4&length=12")]
    public async Task ContractRoutes_UseGetAuthenticationAndProxyPrefix(string fixture, string route)
    {
        var json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Responses", fixture + ".json"), Token);
        using var handler = new RecordingHandler(json);
        using var http = new HttpClient(handler);
        IBazarrClient client = Create(http);
        switch (fixture)
        {
            case "Status":
                (await client.GetSystemStatusAsync(Token)).ShouldNotBeNull();
                break;
            case "Health":
                (await client.GetHealthAsync(Token)).ShouldNotBeNull();
                break;
            case "Profiles":
                (await client.GetLanguageProfilesAsync(Token)).ShouldNotBeNull();
                break;
            case "Jobs":
                (await client.GetJobsAsync(Token)).ShouldNotBeNull();
                break;
            case "Episodes":
                (await client.GetEpisodesAsync(7, Token)).ShouldNotBeNull();
                break;
            case "Movies":
                (await client.GetMoviesAsync(4, 12, Token)).ShouldNotBeNull();
                break;
            case "Series":
                (await client.GetSeriesAsync(4, 12, Token)).ShouldNotBeNull();
                break;
            case "WantedMovies":
                (await client.GetWantedMoviesAsync(4, 12, Token)).ShouldNotBeNull();
                break;
            case "WantedEpisodes":
                (await client.GetWantedEpisodesAsync(4, 12, Token)).ShouldNotBeNull();
                break;
            case "MovieHistory":
                (await client.GetMovieHistoryAsync(4, 12, Token)).ShouldNotBeNull();
                break;
            case "EpisodeHistory":
                (await client.GetEpisodeHistoryAsync(4, 12, Token)).ShouldNotBeNull();
                break;
        }
        handler.Uri!.PathAndQuery.ShouldBe("/proxy/api/" + route);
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
        var error = await Assert.ThrowsAsync<BazarrException>(() => Create(http).GetSystemStatusAsync(Token));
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
        await Assert.ThrowsAsync<BazarrException>(() => Create(http).GetSystemStatusAsync(Token));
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
        services.AddBazarr(configuration, "Custom");
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IStartupValidator>().Validate();
        provider.GetRequiredService<IBazarrClient>().ShouldBeOfType<BazarrClient>();
        provider.GetRequiredService<BazarrClient>().ShouldNotBeNull();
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
        services.AddBazarr(o => { o.BaseAddress = address is null ? null : new Uri(address); o.ApiKey = key; });
        using var provider = services.BuildServiceProvider();
        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    [Fact]
    public void InvalidBodyTimeout_FailsForDirectConstruction()
    {
        using var http = new HttpClient();
        Assert.Throws<OptionsValidationException>(() => new BazarrClient(http, Options.Create(new BazarrOptions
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
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetMoviesAsync(-1, 50, Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetSeriesAsync(0, 0, Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetEpisodesAsync(0, Token); });
        handler.Calls.ShouldBe(0);
    }

    private static BazarrClient Create(HttpClient http) => new(http, Options.Create(new BazarrOptions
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
