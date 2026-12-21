using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pons.Bazarr;
using Pons.OpenSubtitles;
using Pons.Omdb;
using Pons.Plex;
using Pons.Radarr;
using Pons.Seerr;
using Pons.Sonarr;
using Pons.Tautulli;
using Pons.Tmdb;

Pons.Http.ApiClientAbout[] clientMetadata =
[
    TmdbClientInfo.About, PlexClientInfo.About, OpenSubtitlesClientInfo.About, RadarrClientInfo.About,
    SonarrClientInfo.About, BazarrClientInfo.About, TautulliClientInfo.About, SeerrClientInfo.About,
    OmdbClientInfo.About,
];
if (clientMetadata.Select(about => about.PackageId).Distinct(StringComparer.Ordinal).Count() != clientMetadata.Length ||
    clientMetadata.Any(about => string.IsNullOrWhiteSpace(about.PackageVersion) ||
        about.Capabilities.Count == 0 || about.OfficialReferences.Count == 0))
{
    throw new InvalidOperationException("Installed client About metadata is incomplete.");
}

foreach (var useStandardResilience in new[] { true, false })
{
    var services = new ServiceCollection();
    using var operationLogs = new OperationLogCapture();
    var tracedProviders = new ConcurrentDictionary<string, byte>(StringComparer.Ordinal);
    using var operationListener = new ActivityListener
    {
        ShouldListenTo = source => clientMetadata.Any(about => about.PackageId == source.Name),
        Sample = (ref ActivityCreationOptions<ActivityContext> options) => ActivitySamplingResult.AllDataAndRecorded,
        ActivityStopped = activity => tracedProviders.TryAdd(activity.Source.Name, 0),
    };
    ActivitySource.AddActivityListener(operationListener);
    services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Debug).AddProvider(operationLogs));
    services.AddOmdb(o => o.ApiKey = "test", registration => registration.UseStandardResilience = useStandardResilience);
    services.AddHttpClient(OmdbClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new OmdbHandler());
    services.AddOmdb(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddTmdb(o =>
    {
        o.AccessToken = "test";
        o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
    }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddPlex(o =>
    {
        o.BaseAddress = new Uri("https://plex.test/");
        o.Token = "test";
        o.ClientIdentifier = "test";
        o.Product = "PackageSmoke";
        o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
    }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddOpenSubtitles(o =>
    {
        o.ApiKey = "test";
        o.UserAgent = "PackageSmoke v1";
        o.MinRequestInterval = TimeSpan.Zero;
        o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
        o.Username = "example-user";
        o.Password = "example-password";
    }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddHttpClient(TmdbClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new TmdbHandler());
    services.AddHttpClient(PlexClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new PlexCatalogHandler());
    services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new OpenSubtitlesHandler());
    services.AddRadarr(o => { o.BaseAddress = new Uri("https://radarr.test/proxy"); o.ApiKey = "test"; }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddSonarr(o => { o.BaseAddress = new Uri("https://sonarr.test/proxy"); o.ApiKey = "test"; }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddBazarr(o => { o.BaseAddress = new Uri("https://bazarr.test/proxy"); o.ApiKey = "test"; }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddHttpClient(RadarrClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new ArrCatalogHandler(sonarr: false));
    services.AddHttpClient(SonarrClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new ArrCatalogHandler(sonarr: true));
    services.AddHttpClient(BazarrClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new BazarrCatalogHandler());
    services.AddTautulli(o => { o.BaseAddress = new Uri("https://tautulli.test/proxy"); o.ApiKey = "test"; }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddHttpClient(TautulliClient.HttpClientName)
        .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"response":{"result":"success","data":{}}}"""));
    services.AddSeerr(o => { o.BaseAddress = new Uri("https://seerr.test/proxy"); o.ApiKey = "test"; }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddHttpClient(SeerrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => new SeerrHandler());
    // Composed modules may repeat matching registrations; pipelines must remain singular.
    services.AddTmdb(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddPlex(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddOpenSubtitles(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddRadarr(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddSonarr(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddBazarr(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddTautulli(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);
    services.AddSeerr(static _ => { }, registration => registration.UseStandardResilience = useStandardResilience);

    using var provider = services.BuildServiceProvider(new ServiceProviderOptions
    {
        ValidateOnBuild = true,
        ValidateScopes = true,
    });
    provider.GetRequiredService<IStartupValidator>().Validate();
    foreach (var name in clientMetadata.Select(about => about.PackageId))
    {
        var handler = provider.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(name);
        var pipelineCount = 0;
        while (handler is DelegatingHandler delegating)
        {
            if (handler is Microsoft.Extensions.Http.Resilience.ResilienceHandler) pipelineCount++;
            handler = delegating.InnerHandler!;
        }
        if (pipelineCount != (useStandardResilience ? 1 : 0))
            throw new InvalidOperationException("Installed client resilience registration did not match the selected mode.");
    }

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

    var plex = provider.GetRequiredService<IPlexClient>();
    await plex.GetIdentityAsync(deadline.Token);
    var plexPages = new[]
    {
        await plex.QuerySectionItemsAsync(1, new() { IncludeGuids = true, Type = PlexMetadataType.Episode }, deadline.Token),
        await plex.GetChildrenAsync("10", new() { IncludeGuids = true }, deadline.Token),
        await plex.GetAllLeavesAsync("10", new() { IncludeGuids = true }, deadline.Token),
    };
    if (plexPages.Any(page => page.TotalSize != 1 || page.Items.Single().ExternalId("tmdb") != "42" ||
        page.Items[0].ParentIndex != 2 || page.Items[0].Index != 3))
    {
        throw new InvalidOperationException("Packed Plex listings lost external ids or episode numbering.");
    }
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
    var radarr = provider.GetRequiredService<IRadarrClient>();
    var sonarr = provider.GetRequiredService<ISonarrClient>();
    var bazarr = provider.GetRequiredService<IBazarrClient>();
    var omdb = provider.GetRequiredService<IOmdbClient>();
    var candidates = await omdb.SearchAsync(new OmdbSearchQuery
        { Title = "Example", Type = OmdbMediaType.Movie, Year = 2001 }, deadline.Token);
    var omdbById = await omdb.GetByImdbIdAsync("tt1234567",
        new OmdbDetailsQuery { Plot = OmdbPlot.Full }, deadline.Token);
    var omdbByTitle = await omdb.GetByTitleAsync(new OmdbTitleQuery
        { Title = "Example", Year = 2001, Type = OmdbMediaType.Movie, Plot = OmdbPlot.Brief }, deadline.Token);
    if (candidates.Results.Single().ImdbId != "tt1234567" ||
        omdbById?.ImdbId != "tt1234567" || omdbByTitle?.Poster is not null)
    {
        throw new InvalidOperationException("Packed OMDb search, lookup or unavailable-value handling failed.");
    }
    // Compile and exercise the query-object examples from both client guides.
    await radarr.GetHistoryPageAsync(new RadarrHistoryQuery
    {
        MovieIds = [7], EventTypes = [1, 3], PageSize = 100,
    }, deadline.Token);
    await sonarr.GetHistoryPageAsync(new SonarrHistoryQuery
    {
        SeriesIds = [7], EpisodeId = 8, EventTypes = [1, 3], PageSize = 100,
    }, deadline.Token);
    if ((await radarr.GetCalendarAsync(cancellationToken: deadline.Token)).Single().DigitalRelease is null ||
        (await sonarr.GetCalendarAsync(new SonarrCalendarQuery { IncludeSeries = true, IncludeEpisodeImages = true }, deadline.Token)).Single().Series?.Id != 3)
    {
        throw new InvalidOperationException("Packed calendar models lost release dates or embedded series.");
    }
    if ((await radarr.GetDiskSpaceAsync(deadline.Token)).Single().FreeSpace != 9000000000 ||
        (await sonarr.GetDiskSpaceAsync(deadline.Token)).Single().FreeSpace != 9000000000)
    {
        throw new InvalidOperationException("Packed disk-space models lost 64-bit byte counts.");
    }
    if ((await radarr.GetCustomFormatsAsync(deadline.Token)).Single().Specifications.Single().Fields.Single().Value?.GetProperty("pattern").GetString() != "HDR" ||
        (await sonarr.GetCustomFormatsAsync(deadline.Token)).Single().Specifications.Single().Fields.Single().Value?.GetProperty("pattern").GetString() != "HDR")
    {
        throw new InvalidOperationException("Packed custom-format models lost dynamic matching values.");
    }
    if ((await radarr.GetQualityDefinitionsAsync(deadline.Token)).Single().MinSize != 1.5 ||
        (await sonarr.GetQualityDefinitionsAsync(deadline.Token)).Single().MinSize != 1.5 ||
        (await radarr.GetQualityProfilesAsync(deadline.Token)).Single().FormatItems.Single().Score != -100 ||
        (await sonarr.GetQualityProfilesAsync(deadline.Token)).Single().MinUpgradeFormatScore != 20)
    {
        throw new InvalidOperationException("Packed quality models lost size limits or profile score mappings.");
    }
    if ((await bazarr.GetHistoryStatisticsAsync(new BazarrHistoryStatisticsQuery { TimeFrame = "week" }, deadline.Token)).Movies.Single().Date != new DateOnly(2026, 12, 1) ||
        (await bazarr.GetLanguagesAsync(cancellationToken: deadline.Token)).Single().Enabled != true ||
        (await bazarr.GetMovieTagsAsync(deadline.Token)).Single().Tag != "Example" ||
        (await bazarr.GetSeriesTagsAsync(deadline.Token)).Single().Tag != "Example")
    {
        throw new InvalidOperationException("Packed Bazarr catalog models lost statistics, languages or tags.");
    }
    if ((await radarr.GetCollectionsAsync(cancellationToken: deadline.Token)).Single().Movies.Single().TmdbId != 901 ||
        (await radarr.GetCollectionsAsync(900, deadline.Token)).Single().TmdbId != 900 ||
        (await radarr.GetCollectionAsync(4, deadline.Token))?.Id != 4 ||
        (await sonarr.QueryEpisodesAsync(new SonarrEpisodeQuery { SeriesId = 7, SeasonNumber = 0, IncludeImages = true }, deadline.Token)).Single().Images.Single().CoverType != "screenshot")
    {
        throw new InvalidOperationException("Packed collection or filtered-episode responses lost membership or artwork.");
    }
    if ((await radarr.GetQueueStatusAsync(deadline.Token)).TotalCount != 2 ||
        (await sonarr.GetQueueStatusAsync(deadline.Token)).TotalCount != 2 ||
        (await radarr.GetQueueDetailsAsync(cancellationToken: deadline.Token)).Single().CustomFormatScore != -10 ||
        (await sonarr.GetQueueDetailsAsync(cancellationToken: deadline.Token)).Single().CustomFormatScore != -10 ||
        (await radarr.GetHistorySinceAsync(new RadarrHistorySinceQuery { Date = DateTimeOffset.UnixEpoch }, deadline.Token)).Count != 2 ||
        (await sonarr.GetHistorySinceAsync(new SonarrHistorySinceQuery { Date = DateTimeOffset.UnixEpoch }, deadline.Token)).Count != 2 ||
        (await bazarr.GetMovieBlacklistAsync(cancellationToken: deadline.Token)).Single().SubtitleId != "example" ||
        (await bazarr.GetEpisodeBlacklistAsync(cancellationToken: deadline.Token)).Single().EpisodeNumber != "1x2")
    {
        throw new InvalidOperationException("Packed diagnostic reads lost counts, scores, events or blacklist aliases.");
    }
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
    var seerr = provider.GetRequiredService<ISeerrClient>();
    if ((await seerr.SearchAsync("Example", cancellationToken: deadline.Token)).Results.Single().MediaType != "tv" ||
        (await seerr.GetSonarrServerAsync(0, deadline.Token))?.Profiles.Single().Id != 3)
    {
        throw new InvalidOperationException("Packed Seerr reads lost media types or service profiles.");
    }
    var seerrRequest = await seerr.CreateRequestAsync(new SeerrCreateRequest
    {
        MediaType = "tv", MediaId = 1396, Seasons = SeerrSeasonSelection.All,
    }, deadline.Token);
    if (seerrRequest.Id != 12)
    {
        throw new InvalidOperationException("Packed Seerr request creation returned an unexpected identifier.");
    }
    await seerr.UpdateRequestAsync(12, new SeerrUpdateRequest { MediaType = "tv", Seasons = [0, 1] }, deadline.Token);
    await seerr.ApproveRequestAsync(12, deadline.Token);
    await seerr.DeclineRequestAsync(12, deadline.Token);
    await seerr.RetryRequestAsync(12, deadline.Token);
    await seerr.DeleteRequestAsync(12, deadline.Token);
    var radarrMonitoring = await radarr.SetMovieMonitoredAsync(7, false, deadline.Token);
    var radarrBatch = await radarr.SetMoviesMonitoredAsync([7, 8], false, deadline.Token);
    if (radarrBatch.Count != 2 || radarrBatch.Any(movie => movie.MonitoredState != false))
    {
        throw new InvalidOperationException("Packed batch monitoring lost selection or state.");
    }
    await radarr.CancelQueuedCommandAsync(13, deadline.Token);
    await sonarr.CancelQueuedCommandAsync(13, deadline.Token);
    var sonarrMonitoring = await sonarr.SetEpisodesMonitoredAsync([7, 8], false, deadline.Token);
    var radarrScan = await radarr.RescanMovieAsync(7, deadline.Token);
    var sonarrScan = await sonarr.RescanSeriesAsync(7, deadline.Token);
    if ((await radarr.GetMoviesByTmdbIdAsync(42, deadline.Token)).Single().Id != 7 ||
        (await sonarr.GetSeriesByTvdbIdAsync(42, deadline.Token)).Single().Id != 7 ||
        (await radarr.SearchMoviesAsync([7, 8], deadline.Token)).Name != "MoviesSearch" ||
        (await sonarr.SearchEpisodesAsync([7, 8], deadline.Token)).Name != "EpisodeSearch" ||
        (await sonarr.SearchSeasonAsync(7, 0, deadline.Token)).Name != "SeasonSearch")
    {
        throw new InvalidOperationException("Packed recovery operations lost filters or command identities.");
    }
    await radarr.MarkHistoryItemFailedAsync(12, deadline.Token);
    await sonarr.MarkHistoryItemFailedAsync(12, deadline.Token);
    if (radarrMonitoring.MonitoredState != false || !radarrMonitoring.HasMonitoredValue ||
        sonarrMonitoring.Any(e => e.MonitoredState != false) ||
        (await radarr.GetCommandsAsync(deadline.Token)).Single().Status != "started" ||
        (await sonarr.GetCommandsAsync(deadline.Token)).Single().Status != "started" ||
        (await radarr.GetCommandAsync(radarrScan.Id!.Value, deadline.Token))?.Result != "successful" ||
        (await sonarr.GetCommandAsync(sonarrScan.Id!.Value, deadline.Token))?.Result != "successful")
    {
        throw new InvalidOperationException("Packed monitoring/command operations lost confirmation or state.");
    }
    var coordination = await bazarr.GetCoordinationSettingsAsync(deadline.Token);
    var tasks = await bazarr.GetScheduledTasksAsync(deadline.Token);
    var subtitleSnapshot = (await bazarr.GetMoviesByIdsAsync([7], deadline.Token)).Single();
    if (coordination.DownloadOnlyMonitoredMovies != true || coordination.DownloadOnlyMonitoredEpisodes != false ||
        tasks[0].IsRunning != false || tasks[1].IsRunning is not null ||
        !subtitleSnapshot.HasMissingSubtitlesValue || subtitleSnapshot.MonitoredState != false)
    {
        throw new InvalidOperationException("Packed Bazarr snapshots lost false/unknown/empty distinctions.");
    }
    var seerrJobs = await seerr.GetJobsAsync(deadline.Token);
    if (seerrJobs.Single().Interval != "minutes" || seerrJobs.Single().Running != false ||
        (await seerr.RunJobAsync("example-job", deadline.Token)).Id != "example-job" ||
        (await seerr.CancelJobAsync("example-job", deadline.Token)).Running != true)
    {
        throw new InvalidOperationException("Packed job operations lost provider values or immediate cancellation state.");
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

    foreach (var about in clientMetadata)
    {
        if (!operationLogs.Providers.ContainsKey(about.PackageId) || !tracedProviders.ContainsKey(about.PackageId))
        {
            throw new InvalidOperationException("Installed client operation logging or tracing is missing.");
        }
    }
    Console.WriteLine($"Package smoke test passed: all {clientMetadata.Length} clients, standard resilience = {useStandardResilience}, public APIs, diagnostics and startup validation.");
}

sealed class OmdbHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        var query = request.RequestUri!.Query.TrimStart('?').Split('&').Select(part => part.Split('=', 2))
            .ToDictionary(pair => Uri.UnescapeDataString(pair[0]), pair => Uri.UnescapeDataString(pair[1]));
        if (request.Method != HttpMethod.Get || request.Content is not null ||
            query["apikey"] != "test" || query["r"] != "json")
        {
            throw new InvalidOperationException("Unexpected OMDb package request.");
        }
        var body = query.ContainsKey("s")
            ? """{"Response":"True","Search":[{"Title":"Example","imdbID":"tt1234567","Poster":"N/A"}],"totalResults":"1"}"""
            : """{"Response":"True","Title":"Example","imdbID":"tt1234567","Poster":"N/A"}""";
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
    }
}

sealed class OperationLogCapture : ILoggerProvider
{
    internal ConcurrentDictionary<string, byte> Providers { get; } = new(StringComparer.Ordinal);
    public ILogger CreateLogger(string categoryName) => new OperationLogger(this, categoryName);
    public void Dispose() { }

    private sealed class OperationLogger(OperationLogCapture capture, string category) : ILogger
    {
        public bool IsEnabled(LogLevel logLevel) => category.StartsWith("Pons.", StringComparison.Ordinal);
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }
            if (logLevel != LogLevel.Debug || eventId.Name != "OperationCompleted" || exception is not null)
            {
                throw new InvalidOperationException("Installed client emitted unexpected diagnostic fields or levels.");
            }
            var fields = ((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary(pair => pair.Key, pair => pair.Value);
            if (fields.Count != 5 || !fields.ContainsKey("Operation") || !fields.ContainsKey("Outcome") ||
                !fields.ContainsKey("DurationMs") || !fields.ContainsKey("{OriginalFormat}"))
            {
                throw new InvalidOperationException("Installed client diagnostic fields are not allowlisted.");
            }
            capture.Providers.TryAdd("Pons." + fields["Provider"], 0);
        }
    }
}

sealed class PlexCatalogHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get)
        {
            throw new InvalidOperationException("Packed Plex catalog reads must use GET.");
        }
        var target = request.RequestUri!.PathAndQuery;
        var json = target switch
        {
            "/identity" => """{"MediaContainer":{}}""",
            "/library/sections/1/all?X-Plex-Container-Start=0&X-Plex-Container-Size=50&includeGuids=1&type=4" or
            "/library/metadata/10/children?X-Plex-Container-Start=0&X-Plex-Container-Size=50&includeGuids=1" or
            "/library/metadata/10/allLeaves?X-Plex-Container-Start=0&X-Plex-Container-Size=50&includeGuids=1" =>
                """{"MediaContainer":{"offset":0,"totalSize":1,"Metadata":[{"ratingKey":"20","type":"episode","parentIndex":2,"index":3,"Guid":[{"id":"tmdb://42"}]}]}}""",
            _ => throw new InvalidOperationException("Unexpected packed Plex catalog request."),
        };
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        });
    }
}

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

sealed class ArrCatalogHandler(bool sonarr) : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var batchMovieSelection = false;
        string? submittedCommand = null;
        if (request.Method == HttpMethod.Post && path == "/proxy/api/v3/history/failed/12")
        {
            if (request.Content is not null)
            {
                throw new InvalidOperationException("Failure marking must be body-free.");
            }
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
        if (request.Method == HttpMethod.Delete)
        {
            if (path != "/proxy/api/v3/command/13" || request.Content is not null)
            {
                throw new InvalidOperationException("Unexpected queued-cancellation request.");
            }
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
        if (request.Method != HttpMethod.Get)
        {
            using var payload = System.Text.Json.JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            var root = payload.RootElement;
            var isSeasonSearch = path == "/proxy/api/v3/command" &&
                root.TryGetProperty("name", out var name) && name.GetString() == "SeasonSearch";
            if (root.EnumerateObject().Count() != (isSeasonSearch ? 3 : 2))
            {
                throw new InvalidOperationException("Packed handoff writes must use narrow payloads.");
            }
            if (request.Method == HttpMethod.Post && path == "/proxy/api/v3/command")
            {
                submittedCommand = root.GetProperty("name").GetString();
                var valid = submittedCommand switch
                {
                    "MoviesSearch" when !sonarr => root.GetProperty("movieIds").EnumerateArray()
                        .Select(id => id.GetInt32()).SequenceEqual([7, 8]),
                    "EpisodeSearch" when sonarr => root.GetProperty("episodeIds").EnumerateArray()
                        .Select(id => id.GetInt32()).SequenceEqual([7, 8]),
                    "SeasonSearch" when sonarr => root.GetProperty("seriesId").GetInt32() == 7 &&
                        root.GetProperty("seasonNumber").GetInt32() == 0,
                    "RescanMovie" when !sonarr => root.GetProperty("movieId").GetInt32() == 7,
                    "RescanSeries" when sonarr => root.GetProperty("seriesId").GetInt32() == 7,
                    _ => false,
                };
                if (!valid)
                {
                    throw new InvalidOperationException("Unexpected command payload.");
                }
            }
            else if (request.Method == HttpMethod.Put && path == (sonarr ? "/proxy/api/v3/episode/monitor" : "/proxy/api/v3/movie/editor"))
            {
                if (!sonarr)
                {
                    batchMovieSelection = root.GetProperty("movieIds").GetArrayLength() == 2;
                }
                if (root.GetProperty("monitored").GetBoolean())
                {
                    throw new InvalidOperationException("Unexpected monitoring target.");
                }
            }
            else
            {
                throw new InvalidOperationException("Unexpected packed handoff mutation.");
            }
        }
        else if (request.Content is not null)
        {
            throw new InvalidOperationException("Packed reads must be body-free.");
        }
        var body = path switch
        {
            "/proxy/api/v3/collection" => """[{"id":4,"tmdbId":900,"movies":[{"tmdbId":901,"isExisting":false}]}]""",
            "/proxy/api/v3/collection/4" => """{"id":4,"tmdbId":900,"movies":[]}""",
            "/proxy/api/v3/episode" when request.RequestUri.Query.Contains("episodeIds=", StringComparison.Ordinal) => """[{"id":7,"monitored":true},{"id":8,"monitored":true}]""",
            "/proxy/api/v3/episode" => """[{"id":11,"seriesId":7,"seasonNumber":0,"images":[{"coverType":"screenshot"}]}]""",
            "/proxy/api/v3/movie/8" => """{"id":8,"monitored":true}""",
            "/proxy/api/v3/movie/7" => """{"id":7,"monitored":true}""",
            "/proxy/api/v3/movie/editor" => batchMovieSelection ? """[{"id":7,"monitored":false},{"id":8,"monitored":false}]""" : """[{"id":7,"monitored":false}]""",
            "/proxy/api/v3/episode/monitor" => """[{"id":7,"monitored":false},{"id":8,"monitored":false}]""",
            "/proxy/api/v3/movie" when !sonarr && request.RequestUri.Query == "?tmdbId=42" => """[{"id":7}]""",
            "/proxy/api/v3/series" when sonarr && request.RequestUri.Query == "?tvdbId=42" => """[{"id":7}]""",
            "/proxy/api/v3/command" when request.Method == HttpMethod.Post =>
                "{\"id\":12,\"name\":\"" + submittedCommand + "\",\"status\":\"queued\"}",
            "/proxy/api/v3/command" => """[{"id":12,"status":"started"}]""",
            "/proxy/api/v3/command/12" => """{"id":12,"status":"completed","result":"successful"}""",
            "/proxy/api/v3/queue/status" => """{"totalCount":2}""",
            "/proxy/api/v3/queue/details" => """[{"id":1,"customFormatScore":-10}]""",
            "/proxy/api/v3/history/since" => """[{"id":1,"date":"2026-12-01T00:00:00Z"},{"id":2,"date":"2026-12-01T00:00:00Z"}]""",
            "/proxy/api/v3/history" => """{"page":1,"pageSize":100,"totalRecords":0,"records":[]}""",
            "/proxy/api/v3/calendar" => sonarr
                ? """[{"id":7,"series":{"id":3},"images":[{"coverType":"screenshot"}]}]"""
                : """[{"id":7,"digitalRelease":"2026-12-01T00:00:00Z"}]""",
            "/proxy/api/v3/diskspace" => """[{"path":"/media","freeSpace":9000000000,"totalSpace":12000000000}]""",
            "/proxy/api/v3/customformat" => """[{"id":5,"specifications":[{"fields":[{"name":"value","value":{"pattern":"HDR"}}]}]}]""",
            "/proxy/api/v3/qualitydefinition" => """[{"id":1,"minSize":1.5,"maxSize":null}]""",
            "/proxy/api/v3/qualityprofile" => """[{"id":1,"minUpgradeFormatScore":20,"formatItems":[{"format":5,"score":-100}]}]""",
            "/proxy/api/v3/moviefile" or "/proxy/api/v3/episodefile" => "[]",
            "/proxy/api/v3/system/status" or "/proxy/api/v3/wanted/missing" or "/proxy/api/v3/wanted/cutoff" => "{}",
            _ => throw new InvalidOperationException("Unexpected Arr package smoke route."),
        };
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) };
    }
}

sealed class BazarrCatalogHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get || request.Content is not null)
        {
            throw new InvalidOperationException("Bazarr package smoke checks permit only body-free GET reads.");
        }
        var body = request.RequestUri!.AbsolutePath switch
        {
            "/proxy/api/system/settings" => """{"general":{"use_radarr":true},"radarr":{"only_monitored":true,"apikey":"synthetic-private"},"sonarr":{"only_monitored":false}}""",
            "/proxy/api/system/tasks" => """{"data":[{"job_id":"sync","job_running":false},{"job_id":"unknown"}]}""",
            "/proxy/api/movies" => """{"data":[{"radarrId":7,"monitored":false,"subtitles":[],"missing_subtitles":[]}]}""",
            "/proxy/api/system/status" => """{"data":{}}""",
            "/proxy/api/movies/blacklist" => """{"data":[{"radarrId":1,"subs_id":"example"}]}""",
            "/proxy/api/episodes/blacklist" => """{"data":[{"sonarrSeriesId":1,"episode_number":"1x2"}]}""",
            "/proxy/api/providers" => """{"data":[]}""",
            "/proxy/api/history/stats" => """{"series":[],"movies":[{"date":"2026-12-01","count":3}]}""",
            "/proxy/api/system/languages" => """[{"name":"English","code2":"en","code3":"eng","enabled":true}]""",
            "/proxy/api/movies/tags" or "/proxy/api/series/tags" => """{"data":[{"tag":"Example"}]}""",
            _ => throw new InvalidOperationException("Unexpected Bazarr package smoke route."),
        };
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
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

sealed class SeerrHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var body = path switch
        {
            "/proxy/api/v1/settings/jobs" when request.Method == HttpMethod.Get => """[{"id":"example-job","interval":"minutes","running":false,"cronSchedule":"*/5 * * * *"}]""",
            "/proxy/api/v1/settings/jobs/example-job/run" or "/proxy/api/v1/settings/jobs/example-job/cancel" when request.Method == HttpMethod.Post => """{"id":"example-job","running":true}""",
            "/proxy/api/v1/search" when request.Method == HttpMethod.Get => """{"page":1,"results":[{"id":1396,"mediaType":"tv","name":"Example"}]}""",
            "/proxy/api/v1/service/sonarr/0" when request.Method == HttpMethod.Get => """{"server":{"id":0},"profiles":[{"id":3,"name":"HD"}]}""",
            _ when path.StartsWith("/proxy/api/v1/request", StringComparison.Ordinal) && request.Method != HttpMethod.Get => """{"id":12,"status":1}""",
            _ => throw new InvalidOperationException("Unexpected Seerr package-smoke route."),
        };
        if (path == "/proxy/api/v1/request" && request.Method == HttpMethod.Post)
        {
            using var json = System.Text.Json.JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            if (json.RootElement.GetProperty("seasons").GetString() != "all")
            {
                throw new InvalidOperationException("Packed Seerr season selection did not serialize as all.");
            }
        }
        return new HttpResponseMessage(request.Method == HttpMethod.Delete ? HttpStatusCode.NoContent : HttpStatusCode.OK)
        {
            Content = request.Method == HttpMethod.Delete ? null : new StringContent(body),
        };
    }
}
