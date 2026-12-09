using System.Buffers;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Options;
using Pons.OpenSubtitles.Http;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>
///     Client for the OpenSubtitles REST API endpoints that find and fetch subtitles: log in and out, the account's
///     quota, languages, file-name parsing, title and subtitle search, download links and files.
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
public sealed class OpenSubtitlesClient : IDisposable
{
    /// <summary>The name of the <see cref="HttpClient" /> this client uses.</summary>
    public const string HttpClientName = "Pons.OpenSubtitles";

    private const long MaxFileLength = 10 * 1024 * 1024;

    private readonly OpenSubtitlesOptions _options;
    private readonly OpenSubtitlesTransport _transport;
    private readonly OpenSubtitlesSession _session;

    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesClient" /> class.</summary>
    /// <param name="httpClientFactory">Creates the <see cref="HttpClient" /> named <see cref="HttpClientName" />.</param>
    /// <param name="options">The settings.</param>
    /// <param name="time">The clock, for spacing requests.</param>
    public OpenSubtitlesClient(IHttpClientFactory httpClientFactory, IOptions<OpenSubtitlesOptions> options,
        TimeProvider time)
        : this(() => httpClientFactory.CreateClient(HttpClientName),
            (options ?? throw new ArgumentNullException(nameof(options))).Value, time)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);
    }

    internal OpenSubtitlesClient(Func<HttpClient> http, OpenSubtitlesOptions options, TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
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
    public async Task<OpenSubtitlesUser?> LoginAsync(CancellationToken cancellationToken = default) =>
        (await _session.EnsureAsync(cancellationToken).ConfigureAwait(false)).User;

    /// <summary>Logs out, if logged in: the API destroys the token. A later request logs in again.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the session is closed.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the logout for a reason other than an expired token.</exception>
    public Task LogoutAsync(CancellationToken cancellationToken = default) => _session.LogOutAsync(cancellationToken);

    /// <summary>Gets the account and its download quota today, without spending a download. Needs an account.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The account and its quota.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request, as it does without an account.</exception>
    public async Task<OpenSubtitlesUserInfo> GetUserInfoAsync(CancellationToken cancellationToken = default) =>
        (await SendAsync(HttpMethod.Get, "infos/user", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeOpenSubtitlesUserInfo, false, cancellationToken)
            .ConfigureAwait(false)).Data
        ?? throw new OpenSubtitlesException("OpenSubtitles answered 'infos/user' without data.");

    /// <summary>Gets the languages subtitles can be in, with the codes <see cref="SubtitleSearch.Languages" /> takes.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The languages.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    public async Task<IReadOnlyList<SubtitleLanguage>> GetLanguagesAsync(CancellationToken cancellationToken = default) =>
        (await SendAsync(HttpMethod.Get, "infos/languages", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListSubtitleLanguage, false, cancellationToken)
            .ConfigureAwait(false)).Data ?? [];

    /// <summary>Searches movies, series and episodes by title or id, with how many subtitles each has.</summary>
    /// <param name="search">What to search.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The features found.</returns>
    /// <exception cref="ArgumentException">The search has nothing to search by.</exception>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    public async Task<IReadOnlyList<Feature>> SearchFeaturesAsync(FeatureSearch search,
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
    public Task<FileNameGuess> GuessFileNameAsync(string fileName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        return SendAsync(HttpMethod.Get, "utilities/guessit?filename=" + Uri.EscapeDataString(fileName.Trim()), null,
            OpenSubtitlesJsonContext.Default.FileNameGuess, false, cancellationToken);
    }

    /// <summary>Searches subtitles.</summary>
    /// <param name="search">What to search.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A page of results.</returns>
    /// <exception cref="ArgumentException">The search has no language or nothing to search by.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The search page is below one.</exception>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    public Task<SubtitlePage> SearchAsync(SubtitleSearch search, CancellationToken cancellationToken = default)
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
    public Task<SubtitleDownload> GetDownloadAsync(int fileId, CancellationToken cancellationToken = default)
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
    public async Task<byte[]> DownloadFileAsync(SubtitleDownload download, CancellationToken cancellationToken = default)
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

        if (response.Content.Headers.ContentLength > MaxFileLength)
        {
            throw new OpenSubtitlesException($"The subtitle file '{download.FileName}' is larger than 10 MiB.");
        }

        using var bodyTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        bodyTimeout.CancelAfter(_options.ResponseBodyTimeout);
        using var input = await response.Content.ReadAsStreamAsync(bodyTimeout.Token).ConfigureAwait(false);
        using var output = new MemoryStream();
        var buffer = ArrayPool<byte>.Shared.Rent(81920);
        try
        {
            while (true)
            {
                // Read at most one byte past the limit, even when the server omits or understates its length.
                var capacity = (int)Math.Min(buffer.Length, MaxFileLength - output.Length + 1);
                var read = await input.ReadAsync(buffer.AsMemory(0, capacity), bodyTimeout.Token).ConfigureAwait(false);
                if (read == 0)
                {
                    return output.ToArray();
                }

                if (output.Length + read > MaxFileLength)
                {
                    throw new OpenSubtitlesException($"The subtitle file '{download.FileName}' is larger than 10 MiB.");
                }

                output.Write(buffer, 0, read);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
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
            using var request = _transport.CreateRequest(method, new Uri(session.BaseAddress, path), content?.Invoke(),
                session.Token);
            using var response = await _transport.SendAsync(request, cancellationToken).ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.Unauthorized && session.Token is { } token && attempt == 1)
            {
                // The token expired or was revoked: log in again once.
                await _session.ForgetAsync(token, cancellationToken).ConfigureAwait(false);
                continue;
            }

            using var bodyTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            bodyTimeout.CancelAfter(_options.ResponseBodyTimeout);
            if (!response.IsSuccessStatusCode)
            {
                throw await OpenSubtitlesTransport.ErrorAsync(response, endpoint, countsDownload, bodyTimeout.Token)
                    .ConfigureAwait(false);
            }

            return await OpenSubtitlesTransport.ReadAsync(response, typeInfo, endpoint, bodyTimeout.Token)
                .ConfigureAwait(false);
        }
    }
}
