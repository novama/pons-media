using System.Text.Json;

namespace Pons.OpenSubtitles;

public sealed partial class OpenSubtitlesClient
{
    /// <inheritdoc />
    public Task<AiCredits> GetAiCreditsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiCreditsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiCreditsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<AiCreditPackage>> GetAiCreditPackagesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiCreditPackagesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiCreditPackagesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<AiService>> GetTranslationServicesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTranslationServicesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTranslationServicesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<AiService>> GetTranscriptionServicesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTranscriptionServicesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTranscriptionServicesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<AiRecentMedia>> GetAiRecentMediaAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiRecentMediaAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiRecentMediaAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiUserInfo> GetAiUserInfoAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiUserInfoAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiUserInfoAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<JsonElement>> GetAiPaymentHistoryAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiPaymentHistoryAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiPaymentHistoryAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<AiActivity>> GetAiRecentActivitiesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiRecentActivitiesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiRecentActivitiesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<AiCreditPackage>> GetAiCreditPackagesForReceiptAsync(string? email = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiCreditPackagesForReceiptAsync),
            (Client: this, email: email, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiCreditPackagesForReceiptAsync(args.email, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> TranslateAsync(AiTranslationRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(TranslateAsync),
            (Client: this, request: request, cancellationToken: cancellationToken),
            static args => args.Client.CoreTranslateAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> TranscribeAsync(AiTranscriptionRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(TranscribeAsync),
            (Client: this, request: request, cancellationToken: cancellationToken),
            static args => args.Client.CoreTranscribeAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> DetectAudioLanguageAsync(AiTranscriptionRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DetectAudioLanguageAsync),
            (Client: this, request: request, cancellationToken: cancellationToken),
            static args => args.Client.CoreDetectAudioLanguageAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> DetectLanguageAsync(AiLanguageDetectionRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DetectLanguageAsync),
            (Client: this, request: request, cancellationToken: cancellationToken),
            static args => args.Client.CoreDetectLanguageAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SubtitleLanguageDetection> DetectSubtitleLanguageAsync(AiFile file,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DetectSubtitleLanguageAsync),
            (Client: this, file: file, cancellationToken: cancellationToken),
            static args => args.Client.CoreDetectSubtitleLanguageAsync(args.file, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> GetTranslationStatusAsync(string correlationId, bool usePost = false,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTranslationStatusAsync),
            (Client: this, correlationId: correlationId, usePost: usePost, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTranslationStatusAsync(args.correlationId, args.usePost, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> GetTranscriptionStatusAsync(string correlationId, bool usePost = false,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTranscriptionStatusAsync),
            (Client: this, correlationId: correlationId, usePost: usePost, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTranscriptionStatusAsync(args.correlationId, args.usePost, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> GetAudioLanguageDetectionStatusAsync(string correlationId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAudioLanguageDetectionStatusAsync),
            (Client: this, correlationId: correlationId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAudioLanguageDetectionStatusAsync(args.correlationId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> GetLanguageDetectionStatusAsync(string correlationId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLanguageDetectionStatusAsync),
            (Client: this, correlationId: correlationId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLanguageDetectionStatusAsync(args.correlationId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> GetAiDownloadStatusAsync(string correlationId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiDownloadStatusAsync),
            (Client: this, correlationId: correlationId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiDownloadStatusAsync(args.correlationId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<AiJob> StartAiDownloadAsync(AiDownloadRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(StartAiDownloadAsync),
            (Client: this, request: request, cancellationToken: cancellationToken),
            static args => args.Client.CoreStartAiDownloadAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<byte[]> DownloadAiFileAsync(int mediaFileId, string fileName,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DownloadAiFileAsync),
            (Client: this, mediaFileId: mediaFileId, fileName: fileName, cancellationToken: cancellationToken),
            static args => args.Client.CoreDownloadAiFileAsync(args.mediaFileId, args.fileName, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<OpenSubtitlesUser?> LoginAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(LoginAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreLoginAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task LogoutAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(LogoutAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreLogoutAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<OpenSubtitlesUserInfo> GetUserInfoAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUserInfoAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUserInfoAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SubtitleLanguage>> GetLanguagesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLanguagesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLanguagesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<Feature>> SearchFeaturesAsync(FeatureSearch search,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchFeaturesAsync),
            (Client: this, search: search, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchFeaturesAsync(args.search, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<FileNameGuess> GuessFileNameAsync(string fileName,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GuessFileNameAsync),
            (Client: this, fileName: fileName, cancellationToken: cancellationToken),
            static args => args.Client.CoreGuessFileNameAsync(args.fileName, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SubtitlePage> SearchAsync(SubtitleSearch search,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchAsync),
            (Client: this, search: search, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchAsync(args.search, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SubtitleDownload> GetDownloadAsync(int fileId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetDownloadAsync),
            (Client: this, fileId: fileId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetDownloadAsync(args.fileId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<byte[]> DownloadFileAsync(SubtitleDownload download,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DownloadFileAsync),
            (Client: this, download: download, cancellationToken: cancellationToken),
            static args => args.Client.CoreDownloadFileAsync(args.download, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetFormatsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetFormatsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetFormatsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<Feature>> GetPopularFeaturesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPopularFeaturesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPopularFeaturesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SubtitlePage> GetLatestSubtitlesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLatestSubtitlesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLatestSubtitlesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SubtitlePage> GetMostDownloadedSubtitlesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMostDownloadedSubtitlesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMostDownloadedSubtitlesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SubtitleDownload> GetDownloadWithOptionsAsync(int fileId, SubtitleDownloadOptions options,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetDownloadWithOptionsAsync),
            (Client: this, fileId: fileId, options: options, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetDownloadWithOptionsAsync(args.fileId, args.options, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<Subtitle> EnumerateSubtitlesAsync(SubtitleSearch search, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateSubtitlesAsync), CoreEnumerateSubtitlesAsync(search, maxPages, cancellationToken), cancellationToken);
}
