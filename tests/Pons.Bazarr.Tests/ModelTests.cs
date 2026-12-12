using Microsoft.Extensions.Options;

namespace Pons.Bazarr.Tests;

public sealed class ModelTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Episodes_ExposeAvailableAndMissingSubtitleLanguages()
    {
        using var http = Create("Episodes");
        var episodes = await Client(http).GetEpisodesAsync(7, Token);
        var episode = episodes.Single();
        episode.SonarrEpisodeId.ShouldBe(8);
        episode.Subtitles.Single().Code2.ShouldBe("en");
        episode.Subtitles.Single().FileSize.ShouldBe(42);
        episode.MissingSubtitles.Single().Code2.ShouldBe("es");
        episode.MissingSubtitles.Single().Hi.ShouldBeTrue();
    }

    [Fact]
    public async Task StatusAndProfiles_UseDifferentEnvelopeContracts()
    {
        using var statusHttp = Create("Status");
        (await Client(statusHttp).GetSystemStatusAsync(Token)).BazarrVersion.ShouldBe("1.6.2");
        using var profilesHttp = Create("Profiles");
        var profile = (await Client(profilesHttp).GetLanguageProfilesAsync(Token)).Single();
        profile.ProfileId.ShouldBe(2);
        profile.Items.Single().Language.ShouldBe("en");
        profile.Items.Single().Hi.ShouldBe("False");
        profile.OriginalFormat.ShouldBe(0);
    }

    [Fact]
    public async Task PagingAndHealth_DeserializeProviderSpecificFields()
    {
        using var http = Create("MovieHistory");
        var history = await Client(http).GetMovieHistoryAsync(cancellationToken: Token);
        history.Total.ShouldBe(99);
        history.Data.Single().Action.ShouldBe(1);
        history.Data.Single().Language!.Code2.ShouldBe("en");
        using var healthHttp = Create("Health");
        (await Client(healthHttp).GetHealthAsync(Token)).Single().Subject.ShouldBe("/media");
    }

    private static HttpClient Create(string fixture) => new(new Handler(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Responses", fixture + ".json"))));

    private static BazarrClient Client(HttpClient http) => new(http, Options.Create(new BazarrOptions
    {
        BaseAddress = new Uri("https://example.test/"),
        ApiKey = "key",
    }));

    private sealed class Handler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage { Content = new StringContent(json) });
    }
}
