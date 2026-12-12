using System.Text.Json;

namespace Pons.OpenSubtitles;

public partial interface IOpenSubtitlesClient
{
    /// <summary>Enumerates subtitle search pages lazily, without prefetching.</summary>
    /// <param name="search">The initial search, including its starting page.</param>
    /// <param name="maxPages">The positive page limit; throws if more results remain at the limit.</param>
    /// <param name="cancellationToken">Cancels requests and enumeration between items.</param>
    /// <returns>The subtitles in server order.</returns>
    /// <remarks>The results are not a snapshot; concurrent changes can duplicate or omit items.</remarks>
    IAsyncEnumerable<Subtitle> EnumerateSubtitlesAsync(SubtitleSearch search, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Gets subtitle output formats accepted by download conversion.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The output format names.</returns>
    Task<IReadOnlyList<string>> GetFormatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets popular movies and series.</summary>
    /// <param name="query">Optional language and feature-type filters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The discovery results.</returns>
    Task<IReadOnlyList<Feature>> GetPopularFeaturesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the latest subtitle uploads.</summary>
    /// <param name="query">Optional language and feature-type filters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The discovery results.</returns>
    Task<SubtitlePage> GetLatestSubtitlesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the most downloaded subtitles.</summary>
    /// <param name="query">Optional language and feature-type filters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The discovery results.</returns>
    Task<SubtitlePage> GetMostDownloadedSubtitlesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Requests a subtitle download link with conversion settings; spends download quota.</summary>
    /// <param name="fileId">The subtitle file id.</param>
    /// <param name="options">The conversion settings.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The download link and quota.</returns>
    Task<SubtitleDownload> GetDownloadWithOptionsAsync(int fileId, SubtitleDownloadOptions options,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the authenticated account credit balance.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<AiCredits> GetAiCreditsAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists credit packages and checkout links; does not purchase credits.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<IReadOnlyList<AiCreditPackage>> GetAiCreditPackagesAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists available AI translation providers and their languages.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<IReadOnlyList<AiService>> GetTranslationServicesAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists available AI transcription providers and their languages.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<IReadOnlyList<AiService>> GetTranscriptionServicesAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists recently processed media for the account.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<IReadOnlyList<AiRecentMedia>> GetAiRecentMediaAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the authenticated AI account identity.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<AiUserInfo> GetAiUserInfoAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets payment records whose fields are unspecified by the official reference.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<IReadOnlyList<JsonElement>> GetAiPaymentHistoryAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists recent translation and transcription activity.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    Task<IReadOnlyList<AiActivity>> GetAiRecentActivitiesAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists credit checkout links using the POST variant, optionally setting a receipt email.</summary>
    /// <param name="email">An optional receipt email address.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The credit packages; no purchase is made.</returns>
    Task<IReadOnlyList<AiCreditPackage>> GetAiCreditPackagesForReceiptAsync(string? email = null,
        CancellationToken cancellationToken = default);

    /// <summary>Starts a subtitle translation that consumes account credits.</summary>
    /// <param name="request">The file, provider and languages.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state. Poll explicitly using its correlation id.</returns>
    Task<AiJob> TranslateAsync(AiTranslationRequest request, CancellationToken cancellationToken = default);

    /// <summary>Starts media transcription that consumes account credits.</summary>
    /// <param name="request">The media file, provider and language.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state.</returns>
    Task<AiJob> TranscribeAsync(AiTranscriptionRequest request, CancellationToken cancellationToken = default);

    /// <summary>Starts legacy audio-language detection that consumes account credits.</summary>
    /// <param name="request">The media file, provider and language.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state.</returns>
    Task<AiJob> DetectAudioLanguageAsync(AiTranscriptionRequest request, CancellationToken cancellationToken = default);

    /// <summary>Detects a media file language, synchronously or as an asynchronous credit-consuming job.</summary>
    /// <param name="request">The file and optional duration.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The detection result or initial job state.</returns>
    Task<AiJob> DetectLanguageAsync(AiLanguageDetectionRequest request, CancellationToken cancellationToken = default);

    /// <summary>Detects a subtitle file language and format; requires account credits.</summary>
    /// <param name="file">The subtitle upload.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The language and format.</returns>
    Task<SubtitleLanguageDetection> DetectSubtitleLanguageAsync(AiFile file,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the current translation job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="usePost">Uses the documented POST status variant instead of GET.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    Task<AiJob> GetTranslationStatusAsync(string correlationId, bool usePost = false,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the current transcription job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="usePost">Uses the documented POST status variant instead of GET.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    Task<AiJob> GetTranscriptionStatusAsync(string correlationId, bool usePost = false,
        CancellationToken cancellationToken = default);

    /// <summary>Gets a legacy audio-language detection job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    Task<AiJob> GetAudioLanguageDetectionStatusAsync(string correlationId, CancellationToken cancellationToken = default);

    /// <summary>Gets an audio-language detection job state using the current POST route.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    Task<AiJob> GetLanguageDetectionStatusAsync(string correlationId, CancellationToken cancellationToken = default);

    /// <summary>Gets an AI media-download job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    Task<AiJob> GetAiDownloadStatusAsync(string correlationId, CancellationToken cancellationToken = default);

    /// <summary>Starts an AI media-download job with provider-defined multipart fields.</summary>
    /// <remarks>The official reference omits the request schema. This is a form-level adapter, not a verified workflow.</remarks>
    /// <param name="request">The form fields and optional file.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state.</returns>
    Task<AiJob> StartAiDownloadAsync(AiDownloadRequest request, CancellationToken cancellationToken = default);

    /// <summary>Fetches a processed AI file with authentication, limited to 100 MB.</summary>
    /// <remarks>Uses the configured or login-selected API host and an escaped relative path, not arbitrary result URLs.</remarks>
    /// <param name="mediaFileId">The processed media id.</param>
    /// <param name="fileName">The file name returned by the job or recent-media list.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The response bytes, including JSON when that is what the provider returns.</returns>
    Task<byte[]> DownloadAiFileAsync(int mediaFileId, string fileName,
        CancellationToken cancellationToken = default);

}
