using System.Globalization;
using System.Net;
using System.Text.Json;
using Pons.Http;
using Pons.OpenSubtitles.Http;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

public sealed partial class OpenSubtitlesClient
{
    /// <summary>Gets the authenticated account credit balance.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<AiCredits> CoreGetAiCreditsAsync(CancellationToken cancellationToken = default)
    {
        RequireAccount();
        var result = await SendAsync(HttpMethod.Get, "ai/credits", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeAiCredits, false, cancellationToken).ConfigureAwait(false);
        return result.Data ?? throw new OpenSubtitlesException("OpenSubtitles returned no AI credit balance.");
    }

    /// <summary>Lists credit packages and checkout links; does not purchase credits.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<IReadOnlyList<AiCreditPackage>> CoreGetAiCreditPackagesAsync(CancellationToken cancellationToken = default)
    {
        RequireAccount();
        var result = await SendAsync(HttpMethod.Get, "ai/credits/buy", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListAiCreditPackage, false, cancellationToken).ConfigureAwait(false);
        return result.Data ?? [];
    }

    /// <summary>Lists available AI translation providers and their languages.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<IReadOnlyList<AiService>> CoreGetTranslationServicesAsync(CancellationToken cancellationToken = default)
    {
        var result = await SendAsync(HttpMethod.Get, "ai/info/translation", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListAiService, false, cancellationToken).ConfigureAwait(false);
        return result.Data ?? [];
    }

    /// <summary>Lists available AI transcription providers and their languages.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<IReadOnlyList<AiService>> CoreGetTranscriptionServicesAsync(CancellationToken cancellationToken = default)
    {
        var result = await SendAsync(HttpMethod.Get, "ai/info/transcription", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListAiService, false, cancellationToken).ConfigureAwait(false);
        return result.Data ?? [];
    }

    /// <summary>Lists recently processed media for the account.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<IReadOnlyList<AiRecentMedia>> CoreGetAiRecentMediaAsync(CancellationToken cancellationToken = default)
    {
        RequireAccount();
        var result = await SendAsync(HttpMethod.Post, "ai/recent_media", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListAiRecentMedia, false, cancellationToken).ConfigureAwait(false);
        return result.Data ?? [];
    }

    /// <summary>Gets the authenticated AI account identity.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<AiUserInfo> CoreGetAiUserInfoAsync(CancellationToken cancellationToken = default)
    {
        RequireAccount();
        var result = await SendAsync(HttpMethod.Post, "ai/userinfo", null,
            OpenSubtitlesJsonContext.Default.AiUserInfo, false, cancellationToken).ConfigureAwait(false);
        return result;
    }

    /// <summary>Gets payment records whose fields are unspecified by the official reference.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<IReadOnlyList<JsonElement>> CoreGetAiPaymentHistoryAsync(CancellationToken cancellationToken = default)
    {
        RequireAccount();
        var result = await SendAsync(HttpMethod.Post, "ai/payment_history", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListJsonElement, false, cancellationToken).ConfigureAwait(false);
        return result.Data ?? [];
    }

    /// <summary>Lists recent translation and transcription activity.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider response.</returns>
    private async Task<IReadOnlyList<AiActivity>> CoreGetAiRecentActivitiesAsync(CancellationToken cancellationToken = default)
    {
        RequireAccount();
        var result = await SendAsync(HttpMethod.Post, "ai/recent_activities", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListAiActivity, false, cancellationToken).ConfigureAwait(false);
        return result.Data ?? [];
    }

    /// <summary>Lists credit checkout links using the POST variant, optionally setting a receipt email.</summary>
    /// <param name="email">An optional receipt email address.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The credit packages; no purchase is made.</returns>
    private async Task<IReadOnlyList<AiCreditPackage>> CoreGetAiCreditPackagesForReceiptAsync(string? email = null,
        CancellationToken cancellationToken = default)
    {
        RequireAccount();
        if (email is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
        }

        var result = await SendAsync(HttpMethod.Post, "ai/credits/buy",
            () => CreateForm(email is null ? [] : [new("email", email)], null),
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListAiCreditPackage, false, cancellationToken)
            .ConfigureAwait(false);
        return result.Data ?? [];
    }

    /// <summary>Starts a subtitle translation that consumes account credits.</summary>
    /// <param name="request">The file, provider and languages.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state. Poll explicitly using its correlation id.</returns>
    private Task<AiJob> CoreTranslateAsync(AiTranslationRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        RequireAccount();
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Api);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.TranslateTo);
        ArgumentNullException.ThrowIfNull(request.File);
        request.File.Validate();
        QueryValidation.Positive(request.FileId, nameof(request.FileId));
        if (request.TranslateFrom is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(request.TranslateFrom);
        }

        var fields = new List<KeyValuePair<string, string>>
        {
            new("api", request.Api), new("translate_to", request.TranslateTo),
        };
        if (request.TranslateFrom is { } from)
        {
            fields.Add(new("translate_from", from));
        }

        if (request.FileId is { } id)
        {
            fields.Add(new("file_id", QueryValidation.Number(id)));
        }

        return SendAiFormAsync("ai/translate", fields, request.File, cancellationToken);
    }

    /// <summary>Starts media transcription that consumes account credits.</summary>
    /// <param name="request">The media file, provider and language.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state.</returns>
    private Task<AiJob> CoreTranscribeAsync(AiTranscriptionRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        RequireAccount();
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Api);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Language);
        ArgumentNullException.ThrowIfNull(request.File);
        request.File.Validate();
        return SendAiFormAsync("ai/transcribe",
            [new("api", request.Api), new("language", request.Language)], request.File, cancellationToken);
    }

    /// <summary>Starts legacy audio-language detection that consumes account credits.</summary>
    /// <param name="request">The media file, provider and language.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state.</returns>
    private Task<AiJob> CoreDetectAudioLanguageAsync(AiTranscriptionRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        RequireAccount();
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Api);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Language);
        ArgumentNullException.ThrowIfNull(request.File);
        request.File.Validate();
        return SendAiFormAsync("ai/detect_language_audio",
            [new("api", request.Api), new("language", request.Language)], request.File, cancellationToken);
    }

    /// <summary>Detects a media file language, synchronously or as an asynchronous credit-consuming job.</summary>
    /// <param name="request">The file and optional duration.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The detection result or initial job state.</returns>
    private Task<AiJob> CoreDetectLanguageAsync(AiLanguageDetectionRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        RequireAccount();
        ArgumentNullException.ThrowIfNull(request.File);
        request.File.Validate();
        if (request.Duration is { } duration && (!double.IsFinite(duration) || duration <= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(request));
        }

        return SendAiFormAsync("ai/detect_language", request.Duration is { } seconds
            ? [new("duration", seconds.ToString(CultureInfo.InvariantCulture))] : [], request.File, cancellationToken);
    }

    /// <summary>Detects a subtitle file language and format; requires account credits.</summary>
    /// <param name="file">The subtitle upload.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The language and format.</returns>
    private async Task<SubtitleLanguageDetection> CoreDetectSubtitleLanguageAsync(AiFile file,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        RequireAccount();
        file.Validate();
        var result = await SendAsync(HttpMethod.Post, "ai/detect_language_text", () => CreateForm([], file),
            OpenSubtitlesJsonContext.Default.DataEnvelopeSubtitleLanguageDetection, false, cancellationToken)
            .ConfigureAwait(false);
        return result.Data ?? throw new OpenSubtitlesException("OpenSubtitles returned no language detection data.");
    }

    /// <summary>Gets the current translation job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="usePost">Uses the documented POST status variant instead of GET.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    private Task<AiJob> CoreGetTranslationStatusAsync(string correlationId, bool usePost = false,
        CancellationToken cancellationToken = default)
    {
        RequireAccount();
        QueryValidation.PathSegment(correlationId, nameof(correlationId));
        var path = (usePost ? "ai/translation/" : "ai/translate/") + Uri.EscapeDataString(correlationId);
        return SendAsync(usePost ? HttpMethod.Post : HttpMethod.Get, path, null,
            OpenSubtitlesJsonContext.Default.AiJob, false, cancellationToken);
    }

    /// <summary>Gets the current transcription job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="usePost">Uses the documented POST status variant instead of GET.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    private Task<AiJob> CoreGetTranscriptionStatusAsync(string correlationId, bool usePost = false,
        CancellationToken cancellationToken = default)
    {
        RequireAccount();
        QueryValidation.PathSegment(correlationId, nameof(correlationId));
        var path = (usePost ? "ai/transcribe/" : "ai/transcribe/") + Uri.EscapeDataString(correlationId);
        return SendAsync(usePost ? HttpMethod.Post : HttpMethod.Get, path, null,
            OpenSubtitlesJsonContext.Default.AiJob, false, cancellationToken);
    }

    /// <summary>Gets a legacy audio-language detection job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    private Task<AiJob> CoreGetAudioLanguageDetectionStatusAsync(string correlationId, CancellationToken cancellationToken = default)
    {
        RequireAccount();
        QueryValidation.PathSegment(correlationId, nameof(correlationId));
        var path = "ai/detect_language_audio/" + Uri.EscapeDataString(correlationId);
        return SendAsync(HttpMethod.Get, path, null,
            OpenSubtitlesJsonContext.Default.AiJob, false, cancellationToken);
    }

    /// <summary>Gets an audio-language detection job state using the current POST route.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    private Task<AiJob> CoreGetLanguageDetectionStatusAsync(string correlationId, CancellationToken cancellationToken = default)
    {
        RequireAccount();
        QueryValidation.PathSegment(correlationId, nameof(correlationId));
        var path = "ai/detectLanguage/" + Uri.EscapeDataString(correlationId);
        return SendAsync(HttpMethod.Post, path, null,
            OpenSubtitlesJsonContext.Default.AiJob, false, cancellationToken);
    }

    /// <summary>Gets an AI media-download job state.</summary>
    /// <remarks>Does not poll or start another job. ERROR and TIMEOUT are returned as job data.</remarks>
    /// <param name="correlationId">The job id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The current state, including provider errors and result data.</returns>
    private Task<AiJob> CoreGetAiDownloadStatusAsync(string correlationId, CancellationToken cancellationToken = default)
    {
        RequireAccount();
        QueryValidation.PathSegment(correlationId, nameof(correlationId));
        var path = "ai/download/" + Uri.EscapeDataString(correlationId);
        return SendAsync(HttpMethod.Get, path, null,
            OpenSubtitlesJsonContext.Default.AiJob, false, cancellationToken);
    }

    /// <summary>Starts an AI media-download job with provider-defined multipart fields.</summary>
    /// <remarks>The official reference omits the request schema. This is a form-level adapter, not a verified workflow.</remarks>
    /// <param name="request">The form fields and optional file.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The initial job state.</returns>
    private Task<AiJob> CoreStartAiDownloadAsync(AiDownloadRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        RequireAccount();
        ArgumentNullException.ThrowIfNull(request.Fields);
        if (request.Fields.Count == 0 && request.File is null)
        {
            throw new ArgumentException("Supply form fields or a file.", nameof(request));
        }

        foreach (var (key, value) in request.Fields)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            ArgumentNullException.ThrowIfNull(value);
            if (key.Contains('\r', StringComparison.Ordinal) || key.Contains('\n', StringComparison.Ordinal) ||
                string.Equals(key, "file", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid or reserved form field name.", nameof(request));
            }
        }

        request.File?.Validate();
        var fields = request.Fields.ToArray();
        return SendAiFormAsync("ai/download", fields, request.File, cancellationToken);
    }

    /// <summary>Fetches a processed AI file with authentication, limited to 100 MB.</summary>
    /// <remarks>Uses the configured API host and an escaped relative path, not arbitrary result URLs.</remarks>
    /// <param name="mediaFileId">The processed media id.</param>
    /// <param name="fileName">The file name returned by the job or recent-media list.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The response bytes, including JSON when that is what the provider returns.</returns>
    private async Task<byte[]> CoreDownloadAiFileAsync(int mediaFileId, string fileName,
        CancellationToken cancellationToken = default)
    {
        RequireAccount();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mediaFileId);
        QueryValidation.FileName(fileName);
        var path = "ai/files/" + QueryValidation.Number(mediaFileId) + "/" + Uri.EscapeDataString(fileName);
        for (var attempt = 0; ; attempt++)
        {
            var session = await _session.EnsureAsync(cancellationToken).ConfigureAwait(false);
            using var request = _transport.CreateRequest(HttpMethod.Get, new Uri(BaseAddressFor(session, path), path),
                null, session.Token);
            using var response = await _transport.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.Unauthorized && session.Token is { } token && attempt == 0)
            {
                await _session.ForgetAsync(token, cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw await OpenSubtitlesTransport.ErrorAsync(response, "ai/files", false, _options.ResponseBodyTimeout,
                    cancellationToken).ConfigureAwait(false);
            }

            try
            {
                return await HttpResponseReader.ReadBytesAsync(response, 100_000_000, _options.ResponseBodyTimeout,
                    cancellationToken).ConfigureAwait(false);
            }
            catch (HttpRequestException e) when (e.HttpRequestError == HttpRequestError.ConfigurationLimitExceeded)
            {
                throw new OpenSubtitlesException("The AI file exceeds 100 MB.", e);
            }
        }
    }

    private void RequireAccount()
    {
        if (string.IsNullOrWhiteSpace(_options.Username) || string.IsNullOrWhiteSpace(_options.Password))
        {
            throw new InvalidOperationException("This AI operation requires a configured OpenSubtitles account.");
        }
    }

    private Task<AiJob> SendAiFormAsync(string path, IEnumerable<KeyValuePair<string, string>> fields,
        AiFile? file, CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Post, path, () => CreateForm(fields, file), OpenSubtitlesJsonContext.Default.AiJob,
            false, cancellationToken);

    private static MultipartFormDataContent CreateForm(IEnumerable<KeyValuePair<string, string>> fields, AiFile? file)
    {
        var form = new MultipartFormDataContent();
        try
        {
            foreach (var (key, value) in fields)
            {
                form.Add(new StringContent(value), key);
            }

            if (file is not null)
            {
                form.Add(new ReadOnlyMemoryContent(file.Content), "file", file.FileName);
            }

            return form;
        }
        catch
        {
            form.Dispose();
            throw;
        }
    }
}
