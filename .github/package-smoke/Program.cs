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
    o.Username = "example-user";
    o.Password = "example-password";
});
services.AddHttpClient(TmdbClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new TmdbHandler());
services.AddHttpClient(PlexClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"MediaContainer":{}}"""));
services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new OpenSubtitlesHandler());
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

var tmdb = provider.GetRequiredService<ITmdbClient>();
var discovered = await tmdb.DiscoverMoviesAsync(new TmdbDiscoverMoviesQuery { WithGenres = "18|35" }, deadline.Token);
if (discovered.Results.Single().Id != 42 || discovered.AdditionalData["future"].GetString() != "preserved")
{
    throw new InvalidOperationException("The packed TMDB discovery response lost data.");
}
var changed = await tmdb.GetMovieChangeListAsync(new TmdbChangesQuery
{
    StartDate = new DateOnly(2026, 12, 1), EndDate = new DateOnly(2026, 12, 2),
}, deadline.Token);
if (changed.Results.Single().Id != 42)
{
    throw new InvalidOperationException("The packed TMDB change feed lost its item id.");
}
var changes = await tmdb.GetMovieChangesAsync(42, cancellationToken: deadline.Token);
if (changes.Changes.Single().Items.Single().Value?.GetProperty("text").GetString() != "updated")
{
    throw new InvalidOperationException("The packed TMDB change response lost its polymorphic value.");
}

await provider.GetRequiredService<IPlexClient>().GetIdentityAsync(deadline.Token);
if ((await provider.GetRequiredService<IOpenSubtitlesClient>().GetLanguagesAsync(deadline.Token)).Count != 0)
{
    throw new InvalidOperationException("The packed OpenSubtitles client returned unexpected languages.");
}

var subtitles = provider.GetRequiredService<IOpenSubtitlesClient>();
if (!(await subtitles.GetFormatsAsync(deadline.Token)).Contains("webvtt"))
{
    throw new InvalidOperationException("The packed OpenSubtitles client returned no output formats.");
}
await subtitles.GetPopularFeaturesAsync(cancellationToken: deadline.Token);
await subtitles.GetLatestSubtitlesAsync(cancellationToken: deadline.Token);
await subtitles.GetMostDownloadedSubtitlesAsync(cancellationToken: deadline.Token);
await subtitles.GetTranslationServicesAsync(deadline.Token);
await subtitles.GetTranscriptionServicesAsync(deadline.Token);
await subtitles.GetDownloadWithOptionsAsync(42, new SubtitleDownloadOptions { SubFormat = "webvtt" }, deadline.Token);
await foreach (var subtitle in subtitles.EnumerateSubtitlesAsync(new SubtitleSearch
{
    Languages = [], FeatureId = 42,
}, maxPages: 1, cancellationToken: deadline.Token))
{
    throw new InvalidOperationException("The smoke fixture should contain no subtitles.");
}
var translation = await subtitles.TranslateAsync(new AiTranslationRequest
{
    Api = "example-provider", TranslateTo = "de",
    File = new AiFile { FileName = "example.srt", Content = Encoding.UTF8.GetBytes("example subtitle") },
}, deadline.Token);
var translated = await subtitles.GetTranslationStatusAsync(translation.CorrelationId!, usePost: true,
    cancellationToken: deadline.Token);
if (translated.Data?.AdditionalData["future_field"].GetBoolean() != true ||
    translated.Data.Quality?.GetProperty("valid").GetBoolean() != true)
{
    throw new InvalidOperationException("The packed AI models lost result or extension data.");
}
await subtitles.DownloadAiFileAsync(42, "example.srt", deadline.Token);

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

sealed class TmdbHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get || request.Content is not null)
        {
            throw new InvalidOperationException("The packed TMDB client must only send catalog GET requests.");
        }

        var json = request.RequestUri!.AbsolutePath switch
        {
            "/3/discover/movie" => """{"page":1,"total_pages":1,"total_results":1,"results":[{"id":42}],"future":"preserved"}""",
            "/3/movie/changes" => """{"page":1,"total_pages":1,"total_results":1,"results":[{"id":42,"adult":false}]}""",
            "/3/movie/42/changes" => """{"changes":[{"key":"overview","items":[{"id":"change-id","value":{"text":"updated"}}]}]}""",
            "/3/movie/1" => "{}",
            _ => throw new InvalidOperationException("Unexpected packed TMDB catalog request."),
        };
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        });
    }
}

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

sealed class OpenSubtitlesHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var post = path is "/api/v1/login" or "/api/v1/download" or "/api/v1/ai/translate" or
            "/api/v1/ai/translation/example-job";
        if (request.Method != (post ? HttpMethod.Post : HttpMethod.Get))
        {
            throw new InvalidOperationException("Unexpected OpenSubtitles smoke-test HTTP method.");
        }
        if (path.StartsWith("/api/v1/ai/", StringComparison.Ordinal) && request.Headers.Authorization?.Parameter != "example-token")
        {
            throw new InvalidOperationException("The packed AI client sent no session token.");
        }

        var json = path switch
        {
            "/api/v1/login" => """{"token":"example-token"}""",
            "/api/v1/infos/formats" => """{"data":{"output_formats":["webvtt"]}}""",
            "/api/v1/download" => """{"link":"https://example.test/subtitle.vtt"}""",
            "/api/v1/subtitles" => """{"page":1,"total_pages":1,"data":[]}""",
            "/api/v1/ai/translate" => """{"status":"CREATED","correlation_id":"example-job"}""",
            "/api/v1/ai/translation/example-job" => """{"status":"COMPLETED","data":{"quality":{"valid":true},"future_field":true}}""",
            "/api/v1/ai/files/42/example.srt" => "example subtitle",
            _ => """{"data":[]}""",
        };
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        });
    }
}
