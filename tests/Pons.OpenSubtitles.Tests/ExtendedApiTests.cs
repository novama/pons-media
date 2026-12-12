using System.Net;
using System.Text;
using System.Text.Json;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles.Tests;

public sealed class ExtendedApiTests : IDisposable
{
    private const string Api = "https://api.opensubtitles.com/api/v1/";
    private readonly RecordedOpenSubtitlesHandler _handler = new();
    private OpenSubtitlesClient? _client;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static AiFile File => new() { FileName = "example.srt", Content = Encoding.UTF8.GetBytes("字幕\nhello") };

    public void Dispose()
    {
        _client?.Dispose();
        _handler.Dispose();
    }

    private OpenSubtitlesClient Client(bool account = false)
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login.json");
        _client = new OpenSubtitlesClient(() => new HttpClient(_handler, disposeHandler: false),
            new OpenSubtitlesOptions
            {
                ApiKey = "test-key",
                UserAgent = "PonsTests v1.0",
                Username = account ? "someone" : null,
                Password = account ? "secret" : null,
                MinRequestInterval = TimeSpan.Zero,
            }, TimeProvider.System);
        return _client;
    }

    [Fact]
    public async Task Formats_ReadsTheNestedOutputFormats()
    {
        _handler.Answer(HttpMethod.Get, Api + "infos/formats", HttpStatusCode.OK,
            """{"data":{"output_formats":["srt","webvtt"]}}""");

        var formats = await Client().GetFormatsAsync(Token);

        formats.ShouldBe(["srt", "webvtt"]);
        _handler.Requests.ShouldHaveSingleItem().Headers["Api-Key"].ShouldBe("test-key");
    }

    [Fact]
    public async Task Discovery_ReadsFeaturesAndRichSubtitlePages()
    {
        const string suffix = "?language=pt-br&type=movie";
        _handler.Route(HttpMethod.Get, Api + "discover/popular" + suffix, "features-dracula-1931.json")
            .Route(HttpMethod.Get, Api + "discover/latest" + suffix, "subtitles-dracula-live.json")
            .Route(HttpMethod.Get, Api + "discover/most_downloaded" + suffix, "subtitles-dracula-live.json");
        var client = Client();
        var query = new SubtitleDiscoveryQuery { Language = " PT-BR ", Type = "Movie" };

        var popular = await client.GetPopularFeaturesAsync(query, Token);
        var latest = await client.GetLatestSubtitlesAsync(query, Token);
        var downloaded = await client.GetMostDownloadedSubtitlesAsync(query, Token);

        popular[0].Attributes.OriginalTitle.ShouldBe("Dracula");
        latest.PerPage.ShouldBe(50);
        latest.Data[0].Attributes.NewDownloadCount.ShouldBe(221);
        latest.Data[0].Attributes.Uploader!.Name.ShouldBe("arielbbb");
        latest.Data[0].Attributes.RelatedLinks[0].Label.ShouldBe("All subtitles for dracula");
        latest.Data[0].Attributes.FeatureDetails!.FeatureId.ShouldBe(530075);
        downloaded.Data.Count.ShouldBe(latest.Data.Count);
        _handler.Requests.ShouldAllBe(r => r.Method == HttpMethod.Get);
    }

    [Fact]
    public async Task DownloadOptions_PostsEveryConversionFieldAndKeepsNumbersInvariant()
    {
        _handler.Route(HttpMethod.Post, Api + "download", "download.json");
        var options = new SubtitleDownloadOptions
        {
            SubFormat = " WEBVTT ",
            FileName = "字幕.vtt",
            InFps = 23.976,
            OutFps = 25,
            Timeshift = -1.5,
            ForceDownload = false,
        };

        var download = await Client().GetDownloadWithOptionsAsync(9001, options, Token);

        using var body = JsonDocument.Parse(_handler.Requests.ShouldHaveSingleItem().Body!);
        var json = body.RootElement;
        json.GetProperty("file_id").GetInt32().ShouldBe(9001);
        json.GetProperty("sub_format").GetString().ShouldBe("webvtt");
        json.GetProperty("file_name").GetString().ShouldBe("字幕.vtt");
        json.GetProperty("in_fps").GetDouble().ShouldBe(23.976);
        json.GetProperty("out_fps").GetDouble().ShouldBe(25);
        json.GetProperty("timeshift").GetDouble().ShouldBe(-1.5);
        json.GetProperty("force_download").GetBoolean().ShouldBeFalse();
        download.Remaining.ShouldBe(17);
    }

    [Theory]
    [InlineData("credits", "GET", "ai-credits.json")]
    [InlineData("packages", "GET", "ai-packages.json")]
    [InlineData("receipt", "POST", "ai-packages.json")]
    [InlineData("translation-services", "GET", "ai-services.json")]
    [InlineData("transcription-services", "GET", "ai-services.json")]
    [InlineData("media", "POST", "ai-recent-media.json")]
    [InlineData("user", "POST", "ai-user.json")]
    [InlineData("payments", "POST", "ai-payments.json")]
    [InlineData("activities", "POST", "ai-activities.json")]
    public async Task AiAccountAndCatalog_ReadsTheDocumentedShape(string operation, string method, string fixture)
    {
        var path = operation switch
        {
            "credits" => "ai/credits",
            "packages" or "receipt" => "ai/credits/buy",
            "translation-services" => "ai/info/translation",
            "transcription-services" => "ai/info/transcription",
            "media" => "ai/recent_media",
            "user" => "ai/userinfo",
            "payments" => "ai/payment_history",
            _ => "ai/recent_activities",
        };
        _handler.Route(new HttpMethod(method), Api + path, fixture);
        var client = Client(account: true);

        switch (operation)
        {
            case "credits":
                (await client.GetAiCreditsAsync(Token)).Credits.ShouldBe(2019);
                break;
            case "packages":
                (await client.GetAiCreditPackagesAsync(Token)).ShouldHaveSingleItem().DiscountPercent.ShouldBe(10);
                break;
            case "receipt":
                (await client.GetAiCreditPackagesForReceiptAsync("reader@example.test", Token))
                    .ShouldHaveSingleItem().CheckoutUrl!.Host.ShouldBe("ai.opensubtitles.com");
                break;
            case "translation-services":
                (await client.GetTranslationServicesAsync(Token)).ShouldHaveSingleItem().Price.ShouldBe(0.0054m);
                break;
            case "transcription-services":
                (await client.GetTranscriptionServicesAsync(Token)).ShouldHaveSingleItem()
                    .LanguagesSupported.ShouldHaveSingleItem().LanguageCode.ShouldBe("en");
                break;
            case "media":
                (await client.GetAiRecentMediaAsync(Token)).ShouldHaveSingleItem().Files.ShouldBe(["example.srt"]);
                break;
            case "user":
                (await client.GetAiUserInfoAsync(Token)).OsLogin.ShouldBe("example-user");
                break;
            case "payments":
                (await client.GetAiPaymentHistoryAsync(Token)).ShouldHaveSingleItem()
                    .GetProperty("provider_defined").GetBoolean().ShouldBeTrue();
                break;
            case "activities":
                (await client.GetAiRecentActivitiesAsync(Token)).ShouldHaveSingleItem().Credits.ShouldBe(2);
                break;
        }

        var request = _handler.Requests.Last();
        request.Headers["Authorization"].ShouldBe("Bearer test-jwt");
        request.Headers["Api-Key"].ShouldBe("test-key");
        request.Method.Method.ShouldBe(method);
        if (operation == "receipt")
        {
            request.Body!.ShouldContain("reader@example.test");
        }
    }

    [Theory]
    [InlineData("translation")]
    [InlineData("transcription")]
    public async Task AiServiceCatalog_WithoutAccount_DoesNotLogIn(string service)
    {
        _handler.Route(HttpMethod.Get, Api + "ai/info/" + service, "ai-services.json");
        var client = Client();

        var result = service == "translation"
            ? await client.GetTranslationServicesAsync(Token)
            : await client.GetTranscriptionServicesAsync(Token);

        result.ShouldHaveSingleItem();
        _handler.Requests.ShouldHaveSingleItem().Headers.ShouldNotContainKey("Authorization");
    }

    [Theory]
    [InlineData("translate")]
    [InlineData("transcribe")]
    [InlineData("detect_language_audio")]
    [InlineData("detect_language")]
    [InlineData("download")]
    public async Task AiStart_PostsMultipartFilesAndReturnsAJobWithoutPolling(string operation)
    {
        _handler.Route(HttpMethod.Post, Api + "ai/" + operation, "ai-job-created.json");
        var client = Client(account: true);

        var job = operation switch
        {
            "translate" => await client.TranslateAsync(new AiTranslationRequest
            {
                Api = "example-provider",
                File = File,
                TranslateTo = "de",
                TranslateFrom = "en",
                FileId = 9001,
            }, Token),
            "transcribe" => await client.TranscribeAsync(new AiTranscriptionRequest
            {
                Api = "example-provider",
                File = File,
                Language = "en",
            }, Token),
            "detect_language_audio" => await client.DetectAudioLanguageAsync(new AiTranscriptionRequest
            {
                Api = "example-provider",
                File = File,
                Language = "auto",
            }, Token),
            "detect_language" => await client.DetectLanguageAsync(new AiLanguageDetectionRequest
            {
                File = File,
                Duration = 12.5,
            }, Token),
            _ => await client.StartAiDownloadAsync(new AiDownloadRequest
            {
                Fields = new Dictionary<string, string> { ["example_field"] = "example value" },
                File = File,
            }, Token),
        };

        (job.Status, job.CorrelationId).ShouldBe(("CREATED", "job-123"));
        _handler.Requests.Count.ShouldBe(2); // login and submission, no polling
        var request = _handler.Requests[1];
        request.Body!.ShouldContain("example.srt");
        request.Body!.ShouldContain("字幕\nhello");
        request.Uri.Query.ShouldBeEmpty(); // files and text never go into the URL
        request.Headers["Authorization"].ShouldBe("Bearer test-jwt");
        if (operation == "translate")
        {
            request.Body!.ShouldContain("translate_to");
            request.Body!.ShouldContain("translate_from");
            request.Body!.ShouldContain("file_id");
            request.Body!.ShouldContain("9001");
        }

        if (operation == "detect_language")
        {
            request.Body!.ShouldContain("12.5");
        }
    }

    [Fact]
    public async Task DetectSubtitleLanguage_MapsCaseSensitiveLanguageKeys()
    {
        _handler.Route(HttpMethod.Post, Api + "ai/detect_language_text", "ai-language.json");

        var detection = await Client(account: true).DetectSubtitleLanguageAsync(File, Token);

        detection.Format.ShouldBe("SubRip");
        (detection.Language!.W3C, detection.Language.Iso6391, detection.Language.Iso6392B)
            .ShouldBe(("en", "en", "eng"));
        _handler.Requests.Last().Body!.ShouldContain("example.srt");
    }

    [Theory]
    [InlineData("translate", false, "GET", "translate")]
    [InlineData("translate", true, "POST", "translation")]
    [InlineData("transcribe", false, "GET", "transcribe")]
    [InlineData("transcribe", true, "POST", "transcribe")]
    [InlineData("audio", false, "GET", "detect_language_audio")]
    [InlineData("language", true, "POST", "detectLanguage")]
    [InlineData("download", false, "GET", "download")]
    public async Task AiStatus_UsesTheCorrectVariantAndPreservesResultDetails(
        string operation, bool usePost, string method, string path)
    {
        _handler.Route(new HttpMethod(method), Api + "ai/" + path + "/job%20%3F%23", "ai-job-completed.json");
        var client = Client(account: true);

        var job = operation switch
        {
            "translate" => await client.GetTranslationStatusAsync("job ?#", usePost, Token),
            "transcribe" => await client.GetTranscriptionStatusAsync("job ?#", usePost, Token),
            "audio" => await client.GetAudioLanguageDetectionStatusAsync("job ?#", Token),
            "language" => await client.GetLanguageDetectionStatusAsync("job ?#", Token),
            _ => await client.GetAiDownloadStatusAsync("job ?#", Token),
        };

        job.Status.ShouldBe("COMPLETED");
        var result = job.Data.ShouldNotBeNull();
        result.TotalPrice.ShouldBe(2);
        result.Quality!.Value.GetProperty("valid").GetBoolean().ShouldBeTrue();
        result.Readability!.Value.GetProperty("captions").GetInt32().ShouldBe(5);
        result.AdditionalData!["future_field"].GetString().ShouldBe("retained");
        job.AdditionalData!["future_job_field"].GetBoolean().ShouldBeTrue();
        _handler.Requests.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData("ERROR")]
    [InlineData("TIMEOUT")]
    [InlineData("FUTURE_STATE")]
    public async Task AiJob_NonSuccessState_IsDataAndDoesNotStartAnotherJob(string state)
    {
        _handler.Answer(HttpMethod.Get, Api + "ai/transcribe/job", HttpStatusCode.OK,
            $$"""{"status":"{{state}}","errors":[{"code":"example"}]}""");

        var job = await Client(account: true).GetTranscriptionStatusAsync("job", cancellationToken: Token);

        job.Status.ShouldBe(state);
        job.Errors!.Value[0].GetProperty("code").GetString().ShouldBe("example");
        _handler.Requests.Count.ShouldBe(2);
    }

    [Fact]
    public async Task AiFile_FetchesAuthenticatedBytesFromTheConfiguredHostAfterAVipLogin()
    {
        // vip-api.opensubtitles.com does not serve the AI routes (observed live on 2026-12-12: HTTP 404).
        _handler.Route(HttpMethod.Post, Api + "login", "login-vip.json")
            .Answer(HttpMethod.Get, Api + "ai/files/42/example%20%3F%23.srt", HttpStatusCode.OK, "subtitle");

        var bytes = await Client(account: true).DownloadAiFileAsync(42, "example ?#.srt", Token);

        Encoding.UTF8.GetString(bytes).ShouldBe("subtitle");
        _handler.Requests.Last().Headers["Api-Key"].ShouldBe("test-key");
        _handler.Requests.Last().Headers["Authorization"].ShouldBe("Bearer vip-jwt");
    }

    [Fact]
    public async Task AiRequests_AfterAVipLogin_KeepTheConfiguredHostAndTheSessionToken()
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login-vip.json")
            .Route(HttpMethod.Get, Api + "ai/credits", "ai-credits.json")
            .Route(HttpMethod.Get, "https://vip-api.opensubtitles.com/api/v1/subtitles?languages=en,es&tmdb_id=138",
                "subtitles-dracula.json");
        var client = Client(account: true);

        await client.GetAiCreditsAsync(Token);
        await client.SearchAsync(new SubtitleSearch { Languages = ["en", "es"], TmdbId = 138 }, Token);

        _handler.Requests[1].Uri.Host.ShouldBe("api.opensubtitles.com");
        _handler.Requests[1].Headers["Authorization"].ShouldBe("Bearer vip-jwt");
        _handler.Requests[2].Uri.Host.ShouldBe("vip-api.opensubtitles.com");
    }

    [Fact]
    public async Task AiUpload_ExpiredToken_RecreatesTheCompleteMultipartBodyOnce()
    {
        _handler.Answer(HttpMethod.Post, Api + "ai/translate", HttpStatusCode.Unauthorized, "{}")
            .Route(HttpMethod.Post, Api + "ai/translate", "ai-job-created.json");

        await Client(account: true).TranslateAsync(new AiTranslationRequest
        {
            Api = "provider",
            File = File,
            TranslateTo = "de",
        }, Token);

        _handler.Requests.Count.ShouldBe(4);
        _handler.Requests.Where(r => r.Uri.AbsolutePath.EndsWith("/translate", StringComparison.Ordinal))
            .ShouldAllBe(r => r.Body!.Contains("字幕\nhello", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.NotAcceptable)]
    public async Task AiSubmission_HttpFailure_IsNotMistakenForDownloadQuota(HttpStatusCode status)
    {
        _handler.Answer(HttpMethod.Post, Api + "ai/translate", status,
            """{"message":"AI request refused","remaining":0}""");

        var error = await Should.ThrowAsync<OpenSubtitlesException>(() => Client(account: true).TranslateAsync(
            new AiTranslationRequest { Api = "provider", File = File, TranslateTo = "de" }, Token));

        error.StatusCode.ShouldBe(status);
        error.QuotaExceeded.ShouldBeFalse();
        error.Message.ShouldContain("AI request refused");
        _handler.Requests.Count.ShouldBe(2);
    }

    [Fact]
    public async Task ConversionDownload_QuotaFailure_KeepsQuotaDetails()
    {
        _handler.Route(HttpMethod.Post, Api + "download", "quota-used-up.json", HttpStatusCode.NotAcceptable);

        var error = await Should.ThrowAsync<OpenSubtitlesException>(() => Client().GetDownloadWithOptionsAsync(42,
            new SubtitleDownloadOptions { SubFormat = "srt" }, Token));

        error.QuotaExceeded.ShouldBeTrue();
        error.QuotaResetsAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task RelatedLinks_ObjectAndArray_AreBothReadable()
    {
        _handler.Answer(HttpMethod.Get, Api + "discover/latest", HttpStatusCode.OK,
            """{"data":[{"attributes":{"related_links":{"label":"example"}}}]}""");

        var page = await Client().GetLatestSubtitlesAsync(cancellationToken: Token);

        page.Data.ShouldHaveSingleItem().Attributes.RelatedLinks.ShouldHaveSingleItem().Label.ShouldBe("example");
    }

    [Fact]
    public void Guessit_UnknownFields_ArePreservedWithoutReflection()
    {
        var result = JsonSerializer.Deserialize("""{"title":"example","audio_channels":"5.1"}""",
            OpenSubtitlesJsonContext.Default.FileNameGuess)!;

        result.AdditionalData!["audio_channels"].GetString().ShouldBe("5.1");
    }
}
