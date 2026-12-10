using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pons.OpenSubtitles;
using Pons.Plex;
using Pons.Tmdb;
using Pons.Radarr;
using Pons.Sonarr;
using Pons.Bazarr;
using Pons.Tautulli;

var services = new ServiceCollection();
services.AddTmdb(o =>
{
    o.AccessToken = "test";
    o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
});
services.AddPlex(o =>
{
    o.BaseAddress = new Uri("https://plex.test/");
    o.Token = "test";
    o.ClientIdentifier = "test";
    o.Product = "PackageSmoke";
    o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
});
services.AddOpenSubtitles(o =>
{
    o.ApiKey = "test";
    o.UserAgent = "PackageSmoke v1";
    o.MinRequestInterval = TimeSpan.Zero;
    o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
});
services.AddHttpClient(TmdbClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("{}"));
services.AddHttpClient(PlexClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"MediaContainer":{}}"""));
services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"data":[]}"""));
services.AddRadarr(o => { o.BaseAddress = new Uri("https://radarr.test/proxy"); o.ApiKey = "test"; });
services.AddSonarr(o => { o.BaseAddress = new Uri("https://sonarr.test/proxy"); o.ApiKey = "test"; });
services.AddBazarr(o => { o.BaseAddress = new Uri("https://bazarr.test/proxy"); o.ApiKey = "test"; });
services.AddHttpClient(RadarrClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("{}"));
services.AddHttpClient(SonarrClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("{}"));
services.AddHttpClient(BazarrClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"data":{}}"""));
services.AddTautulli(o => { o.BaseAddress = new Uri("https://tautulli.test/proxy"); o.ApiKey = "test"; });
services.AddHttpClient(TautulliClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"response":{"result":"success","data":{}}}"""));
using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateOnBuild = true,
    ValidateScopes = true,
});
provider.GetRequiredService<IStartupValidator>().Validate();
using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
if (await provider.GetRequiredService<ITmdbClient>().GetMovieAsync(1, deadline.Token) is null)
{
    throw new InvalidOperationException("The packed TMDB client returned no movie.");
}

await provider.GetRequiredService<IPlexClient>().GetIdentityAsync(deadline.Token);
if ((await provider.GetRequiredService<IOpenSubtitlesClient>().GetLanguagesAsync(deadline.Token)).Count != 0)
{
    throw new InvalidOperationException("The packed OpenSubtitles client returned unexpected languages.");
}

await provider.GetRequiredService<IRadarrClient>().GetSystemStatusAsync(deadline.Token);
await provider.GetRequiredService<ISonarrClient>().GetSystemStatusAsync(deadline.Token);
await provider.GetRequiredService<IBazarrClient>().GetSystemStatusAsync(deadline.Token);
if (!ReferenceEquals(provider.GetRequiredService<IOpenSubtitlesClient>(), provider.GetRequiredService<OpenSubtitlesClient>()))
{
    throw new InvalidOperationException("The OpenSubtitles interface must share the concrete singleton.");
}
if (!Pons.Http.HttpApiValidation.IsValidBaseAddress(new Uri("https://example.test/")))
{
    throw new InvalidOperationException("The packed foundation rejected a valid base address.");
}
await provider.GetRequiredService<ITautulliClient>().GetActivityAsync(deadline.Token);
await provider.GetRequiredService<IRadarrClient>().GetMovieFilesAsync(7, deadline.Token);
await provider.GetRequiredService<ISonarrClient>().GetEpisodeFilesAsync(7, deadline.Token);
await provider.GetRequiredService<IBazarrClient>().GetProviderStatusAsync(deadline.Token);
await foreach (var item in provider.GetRequiredService<IRadarrClient>().EnumerateMissingMoviesAsync(
    new RadarrWantedQuery { Monitored = true }, maxPages: 1, cancellationToken: deadline.Token))
{
    throw new InvalidOperationException("The smoke fixture should contain no missing movies.");
}
await foreach (var item in provider.GetRequiredService<ISonarrClient>().EnumerateUpgradeNeededEpisodesAsync(
    new SonarrWantedQuery { Monitored = true }, maxPages: 1, cancellationToken: deadline.Token))
{
    throw new InvalidOperationException("The smoke fixture should contain no cutoff-unmet episodes.");
}
var section = new PlexLibrarySection { Locations = [new PlexLocation { Path = "/Movies" }] };
if (section.Contains("/movies/a.mkv", caseSensitive: true) || !section.Contains("/movies/a.mkv"))
{
    throw new InvalidOperationException("The packed path-matching API returned an unexpected result.");
}

var invalid = new ServiceCollection();
invalid.AddOpenSubtitles(o => { o.ApiKey = "test"; o.UserAgent = "PackageSmoke v1"; o.Username = "someone"; });
using var invalidProvider = invalid.BuildServiceProvider();
try
{
    invalidProvider.GetRequiredService<IStartupValidator>().Validate();
    throw new InvalidOperationException("Incomplete credentials passed startup validation.");
}
catch (OptionsValidationException)
{
    Console.WriteLine("Startup rejected incomplete credentials as expected.");
}

Console.WriteLine("Package smoke test passed: all seven clients and foundation, public APIs and startup validation.");

sealed class JsonHandler(string json) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get)
        {
            throw new InvalidOperationException("Package smoke reads must not send a write request.");
        }
        var path = request.RequestUri!.AbsolutePath;
        var body = path.EndsWith("/moviefile", StringComparison.Ordinal) ||
                   path.EndsWith("/episodefile", StringComparison.Ordinal)
            ? "[]"
            : path.EndsWith("/providers", StringComparison.Ordinal) ? """{"data":[]}""" : json;
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        });
    }
}
