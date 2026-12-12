namespace Pons.OpenSubtitles.Tests;

public sealed class ExtendedValidationTests : IDisposable
{
    private readonly RecordedOpenSubtitlesHandler _handler = new();
    private readonly OpenSubtitlesClient _client;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public ExtendedValidationTests()
    {
        _client = new OpenSubtitlesClient(() => new HttpClient(_handler, disposeHandler: false),
            new OpenSubtitlesOptions
            {
                ApiKey = "key",
                UserAgent = "Tests v1",
                Username = "user",
                Password = "password",
                MinRequestInterval = TimeSpan.Zero,
            }, TimeProvider.System);
    }

    public void Dispose()
    {
        _client.Dispose();
        _handler.Dispose();
    }

    [Fact]
    public void Search_NewParameters_AreSortedAndEscaped()
    {
        var search = new SubtitleSearch
        {
            Languages = [],
            FeatureId = 42,
            ParentFeatureId = 7,
            Type = "Episode",
            OrderBy = "Download_Count",
            OrderDirection = "DESC",
            MovieHash = "0123456789ABCDEF",
            MovieHashMatchesOnly = true,
        };

        search.ToQueryString().ShouldBe("id=42&moviehash=0123456789abcdef&moviehash_match=only" +
            "&order_by=download_count&order_direction=desc&parent_feature_id=7&type=episode");
    }

    [Fact]
    public void FeatureSearch_MatchingAndAlternativeTitles_AreSupported()
    {
        var search = new FeatureSearch
        {
            Query = " Title & More ",
            Type = " Movie ",
            QueryMatch = " EXACT ",
            FullSearch = true,
        };

        search.ToQueryString().ShouldBe("full_search=true&query=title%20%26%20more&query_match=exact&type=movie");
    }

    [Fact]
    public void UploaderSearch_UsesItsOwnModeAndSupportsPaging()
    {
        new SubtitleSearch { Languages = [], UploaderId = 42, Page = 2 }.ToQueryString()
            .ShouldBe("page=2&uploader_id=42");
        Should.Throw<ArgumentException>(() => new SubtitleSearch
        {
            Languages = ["en"],
            UploaderId = 42,
        }.ToQueryString());
    }

    [Theory]
    [InlineData("id")]
    [InlineData("hash")]
    [InlineData("hash-only")]
    [InlineData("direction")]
    [InlineData("type")]
    [InlineData("enum")]
    [InlineData("season")]
    [InlineData("feature-match")]
    public void InvalidSearchValues_AreRejectedBeforeSending(string kind)
    {
        Action operation = kind switch
        {
            "id" => () => new SubtitleSearch { Languages = [], FeatureId = 0 }.ToQueryString(),
            "hash" => () => new SubtitleSearch { Languages = [], MovieHash = "not-a-hash" }.ToQueryString(),
            "hash-only" => () => new SubtitleSearch { Languages = [], MovieHashMatchesOnly = true }.ToQueryString(),
            "direction" => () => new SubtitleSearch { Languages = [], OrderDirection = "random" }.ToQueryString(),
            "type" => () => new SubtitleSearch { Languages = [], Type = "invalid" }.ToQueryString(),
            "enum" => () => new SubtitleSearch { Languages = [], HearingImpaired = (SubtitleFilter)99 }.ToQueryString(),
            "season" => () => new SubtitleSearch { Languages = [], SeasonNumber = -1 }.ToQueryString(),
            _ => () => new FeatureSearch { Query = "x", QueryMatch = "invalid" }.ToQueryString(),
        };

        Should.Throw<ArgumentException>(operation);
        _handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("input-only")]
    [InlineData("output-only")]
    [InlineData("zero-fps")]
    [InlineData("infinite-fps")]
    [InlineData("nan-shift")]
    [InlineData("empty-format")]
    [InlineData("file-path")]
    public async Task InvalidDownloadConversion_DoesNotSpendQuota(string kind)
    {
        var options = kind switch
        {
            "input-only" => new SubtitleDownloadOptions { InFps = 24 },
            "output-only" => new SubtitleDownloadOptions { OutFps = 24 },
            "zero-fps" => new SubtitleDownloadOptions { InFps = 0, OutFps = 24 },
            "infinite-fps" => new SubtitleDownloadOptions { InFps = 24, OutFps = double.PositiveInfinity },
            "nan-shift" => new SubtitleDownloadOptions { Timeshift = double.NaN },
            "empty-format" => new SubtitleDownloadOptions { SubFormat = " " },
            _ => new SubtitleDownloadOptions { FileName = "../example.srt" },
        };

        await Should.ThrowAsync<ArgumentException>(() => _client.GetDownloadWithOptionsAsync(42, options, Token));

        _handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("empty-file")]
    [InlineData("file-path")]
    [InlineData("empty-provider")]
    [InlineData("empty-target")]
    [InlineData("invalid-file-id")]
    public async Task InvalidTranslation_DoesNotLogInOrSpendCredits(string kind)
    {
        var request = new AiTranslationRequest
        {
            Api = kind == "empty-provider" ? " " : "provider",
            TranslateTo = kind == "empty-target" ? " " : "de",
            FileId = kind == "invalid-file-id" ? 0 : null,
            File = new AiFile
            {
                FileName = kind == "file-path" ? "../file.srt" : "file.srt",
                Content = kind == "empty-file" ? ReadOnlyMemory<byte>.Empty : new byte[] { 1 },
            },
        };

        await Should.ThrowAsync<ArgumentException>(() => _client.TranslateAsync(request, Token));

        _handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InvalidDetectionDuration_DoesNotSubmit(double duration)
    {
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => _client.DetectLanguageAsync(
            new AiLanguageDetectionRequest
            {
                File = new AiFile { FileName = "file.mp3", Content = new byte[] { 1 } },
                Duration = duration,
            }, Token));

        _handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("../file.srt")]
    [InlineData("..")]
    [InlineData(".")]
    [InlineData("file\r\n.srt")]
    [InlineData("folder\\file.srt")]
    public async Task AiFile_UnsafePath_IsRejected(string name)
    {
        await Should.ThrowAsync<ArgumentException>(() => _client.DownloadAiFileAsync(42, name, Token));

        _handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("..")]
    [InlineData(".")]
    [InlineData("../job")]
    [InlineData("job\n")]
    public async Task AiStatus_UnsafeJobId_IsRejected(string id)
    {
        await Should.ThrowAsync<ArgumentException>(() => _client.GetTranslationStatusAsync(id,
            cancellationToken: Token));

        _handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("reserved")]
    [InlineData("newline")]
    public async Task AiDownload_InvalidForm_IsRejected(string kind)
    {
        var fields = new Dictionary<string, string>();
        if (kind != "empty")
        {
            fields[kind == "reserved" ? "file" : "field\r\n"] = "value";
        }

        await Should.ThrowAsync<ArgumentException>(() => _client.StartAiDownloadAsync(
            new AiDownloadRequest { Fields = fields }, Token));

        _handler.Requests.ShouldBeEmpty();
    }

    [Fact]
    public async Task AiAccountOperation_WithoutCredentials_IsRejectedLocally()
    {
        using var anonymous = new OpenSubtitlesClient(() => new HttpClient(_handler, disposeHandler: false),
            new OpenSubtitlesOptions { ApiKey = "key", UserAgent = "Tests v1" }, TimeProvider.System);

        await Should.ThrowAsync<InvalidOperationException>(() => anonymous.GetAiCreditsAsync(Token));

        _handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("en,es", "movie")]
    [InlineData(" ", "movie")]
    [InlineData("en", "invalid")]
    public async Task Discovery_InvalidFilters_AreRejected(string language, string type)
    {
        await Should.ThrowAsync<ArgumentException>(() => _client.GetPopularFeaturesAsync(
            new SubtitleDiscoveryQuery { Language = language, Type = type }, Token));

        _handler.Requests.ShouldBeEmpty();
    }
}
