using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Pons.Http;
using Pons.Internal;
using Pons.OpenSubtitles.Http;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>
///     Client for the OpenSubtitles REST API: subtitle and feature search, discovery, conversion, account data,
///     download links and files, and explicit AI translation, transcription and language-detection jobs.
/// </summary>
/// <remarks>
///     <para>
///         Response bodies have a separate deadline set by <see cref="OpenSubtitlesOptions.ResponseBodyTimeout" />.
///         A body deadline or caller cancellation throws <see cref="OperationCanceledException" />; partially read
///         bodies are not retried.
///     </para>
///     <para>
///         One instance keeps the session: with an account it logs in before the first request, sends the token
///         with every request to the address the login returned, and logs in again once when the token is refused.
///         A refused user name or password is not tried again by the same instance.
///     </para>
///     <para>
///         Requests are spaced by <see cref="OpenSubtitlesOptions.MinRequestInterval" />, logins by at least one
///         second. Retries of transient errors belong to the <see cref="HttpClient" /> pipeline, as
///         <c>AddOpenSubtitles</c> sets them up (never for POST, so a download is not counted twice).
///     </para>
/// </remarks>
public sealed partial class OpenSubtitlesClient : IOpenSubtitlesClient
{
    /// <summary>The name of the <see cref="HttpClient" /> this client uses.</summary>
    public const string HttpClientName = "Pons.OpenSubtitles";

    private const int MaxFileLength = 10 * 1024 * 1024;

    private readonly OpenSubtitlesOptions _options;
    private readonly OpenSubtitlesTransport _transport;
    private readonly OpenSubtitlesSession _session;

    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesClient" /> class.</summary>
    /// <param name="httpClientFactory">Creates the <see cref="HttpClient" /> named <see cref="HttpClientName" />.</param>
    /// <param name="options">The settings.</param>
    /// <param name="time">The clock, for spacing requests.</param>
    public OpenSubtitlesClient(IHttpClientFactory httpClientFactory, IOptions<OpenSubtitlesOptions> options,
        TimeProvider time) : this(httpClientFactory, options, time, NullLogger<OpenSubtitlesClient>.Instance)
    {
    }

    /// <summary>Creates a session-aware client with an application-provided logger.</summary>
    /// <param name="httpClientFactory">Creates the named HTTP pipeline.</param>
    /// <param name="options">The client settings.</param>
    /// <param name="time">The clock used for request pacing.</param>
    /// <param name="logger">Receives safe Debug operation-completion events.</param>
    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public OpenSubtitlesClient(IHttpClientFactory httpClientFactory, IOptions<OpenSubtitlesOptions> options,
        TimeProvider time, ILogger<OpenSubtitlesClient> logger)
        : this(() => httpClientFactory.CreateClient(HttpClientName),
            (options ?? throw new ArgumentNullException(nameof(options))).Value, time, logger)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);
    }

    internal OpenSubtitlesClient(Func<HttpClient> http, OpenSubtitlesOptions options, TimeProvider time,
        ILogger<OpenSubtitlesClient>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(time);
        _diagnostics = new ClientOperationDiagnostics<OpenSubtitlesClient>(logger ?? NullLogger<OpenSubtitlesClient>.Instance);
        _options = options;
        _transport = new OpenSubtitlesTransport(http, options, time);
        _session = new OpenSubtitlesSession(_transport, options, time);
    }

    /// <summary>Gets the account that logged in, once logged in.</summary>
    public OpenSubtitlesUser? User => _session.Current.User;

    /// <summary>Logs in with the account of the settings, if not logged in yet.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The account; <see langword="null" /> when the settings have no account.</returns>
    /// <exception cref="OpenSubtitlesException">The login failed (<see cref="OpenSubtitlesException.LoginRefused" /> for wrong credentials).</exception>
    private async Task<OpenSubtitlesUser?> CoreLoginAsync(CancellationToken cancellationToken = default) =>
        (await _session.EnsureAsync(cancellationToken).ConfigureAwait(false)).User;

    /// <summary>Logs out, if logged in: the API destroys the token. A later request logs in again.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the session is closed.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the logout for a reason other than an expired token.</exception>
    private Task CoreLogoutAsync(CancellationToken cancellationToken = default) => _session.LogOutAsync(cancellationToken);

    /// <summary>Gets the account and its download quota today, without spending a download. Needs an account.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The account and its quota.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request, as it does without an account.</exception>
    private async Task<OpenSubtitlesUserInfo> CoreGetUserInfoAsync(CancellationToken cancellationToken = default) =>
        (await SendAsync(HttpMethod.Get, "infos/user", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeOpenSubtitlesUserInfo, false, cancellationToken)
            .ConfigureAwait(false)).Data
        ?? throw new OpenSubtitlesException("OpenSubtitles answered 'infos/user' without data.");

    /// <summary>Gets the languages subtitles can be in, with the codes <see cref="SubtitleSearch.Languages" /> takes.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The languages.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    private async Task<IReadOnlyList<SubtitleLanguage>> CoreGetLanguagesAsync(CancellationToken cancellationToken = default) =>
        (await SendAsync(HttpMethod.Get, "infos/languages", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListSubtitleLanguage, false, cancellationToken)
            .ConfigureAwait(false)).Data ?? [];

    /// <summary>Searches movies, series and episodes by title or id, with how many subtitles each has.</summary>
    /// <param name="search">What to search.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The features found.</returns>
    /// <exception cref="ArgumentException">The search has nothing to search by.</exception>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    private async Task<IReadOnlyList<Feature>> CoreSearchFeaturesAsync(FeatureSearch search,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(search);
        var path = "features?" + search.ToQueryString();
        return (await SendAsync(HttpMethod.Get, path, null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListFeature, false, cancellationToken)
            .ConfigureAwait(false)).Data ?? [];
    }

    /// <summary>Reads what the name of a video file tells: title, year, season, episode, resolution, source, group.</summary>
    /// <param name="fileName">The file name, such as <c>Breaking.Bad.S05E14.720p.HDTV.x264-EVOLVE.mkv</c>.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>What the API's guessit found.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    private Task<FileNameGuess> CoreGuessFileNameAsync(string fileName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        return SendAsync(HttpMethod.Get, "utilities/guessit?filename=" + Uri.EscapeDataString(fileName.Trim()), null,
            OpenSubtitlesJsonContext.Default.FileNameGuess, false, cancellationToken);
    }

    /// <summary>Searches subtitles.</summary>
    /// <param name="search">What to search.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A page of results.</returns>
    /// <exception cref="ArgumentException">A search parameter or parameter combination is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The search page is below one.</exception>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    private Task<SubtitlePage> CoreSearchAsync(SubtitleSearch search, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(search);
        var path = "subtitles?" + search.ToQueryString();
        return SendAsync(HttpMethod.Get, path, null, OpenSubtitlesJsonContext.Default.SubtitlePage, false,
            cancellationToken);
    }

    /// <summary>Asks for the download link of a subtitle file. This is what counts against the download quota.</summary>
    /// <param name="fileId">The <see cref="SubtitleFile.FileId" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The link and the quota left.</returns>
    /// <exception cref="OpenSubtitlesException">
    ///     The API refused it; <see cref="OpenSubtitlesException.QuotaExceeded" /> when the quota is used up.
    /// </exception>
    private Task<SubtitleDownload> CoreGetDownloadAsync(int fileId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fileId);
        return SendAsync(HttpMethod.Post, "download",
            () => JsonContent.Create(new DownloadRequest(fileId), OpenSubtitlesJsonContext.Default.DownloadRequest),
            OpenSubtitlesJsonContext.Default.SubtitleDownload, true, cancellationToken);
    }

    /// <summary>Fetches the file of a download link (UTF-8 text).</summary>
    /// <param name="download">The answer of <see cref="GetDownloadAsync" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The bytes of the file.</returns>
    /// <exception cref="OpenSubtitlesException">The link did not give a file, or the file exceeds 10 MiB.</exception>
    private async Task<byte[]> CoreDownloadFileAsync(SubtitleDownload download, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(download);
        using var request = new HttpRequestMessage(HttpMethod.Get, download.Link);
        request.Headers.UserAgent.ParseAdd(_options.UserAgent);
        using var response = await _transport.SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new OpenSubtitlesException(response.StatusCode,
                $"The subtitle file '{download.FileName}' could not be fetched: HTTP {(int)response.StatusCode}.");
        }

        try
        {
            return await HttpResponseReader.ReadBytesAsync(response, MaxFileLength, _options.ResponseBodyTimeout,
                cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException e) when (e.HttpRequestError == HttpRequestError.ConfigurationLimitExceeded)
        {
            throw new OpenSubtitlesException($"The subtitle file '{download.FileName}' is larger than 10 MiB.", e);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _session.Dispose();
        _transport.Dispose();
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string path, Func<HttpContent>? content,
        JsonTypeInfo<T> typeInfo, bool countsDownload, CancellationToken cancellationToken)
        where T : class
    {
        var endpoint = path.Split('?')[0];
        for (var attempt = 1; ; attempt++)
        {
            var session = await _session.EnsureAsync(cancellationToken).ConfigureAwait(false);
            using var request = _transport.CreateRequest(method, new Uri(BaseAddressFor(session, path), path),
                content?.Invoke(), session.Token);
            using var response = await _transport.SendAsync(request, cancellationToken).ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.Unauthorized && session.Token is { } token && attempt == 1)
            {
                // The token expired or was revoked: log in again once.
                await _session.ForgetAsync(token, cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw await OpenSubtitlesTransport.ErrorAsync(response, endpoint, countsDownload, _options.ResponseBodyTimeout, cancellationToken)
                    .ConfigureAwait(false);
            }

            return await OpenSubtitlesTransport.ReadAsync(response, typeInfo, endpoint, _options.ResponseBodyTimeout, cancellationToken)
                .ConfigureAwait(false);
        }
    }

    // The login's base_url can select vip-api.opensubtitles.com, which does not serve the AI routes (it answers
    // 404): AI requests keep the configured address and still carry the session token.
    private Uri BaseAddressFor(SessionState session, string path) =>
        path.StartsWith("ai/", StringComparison.Ordinal)
            ? OpenSubtitlesSession.WithSlash(_options.BaseAddress)
            : session.BaseAddress;
}
