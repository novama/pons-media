using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json.Serialization.Metadata;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>
///     Client for the OpenSubtitles REST API endpoints that find and fetch subtitles: log in and out, the account's
///     quota, languages, file-name parsing, title and subtitle search, download links and files.
/// </summary>
/// <remarks>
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
    private static readonly TimeSpan LoginInterval = TimeSpan.FromSeconds(1);

    private readonly Func<HttpClient> _http;
    private readonly OpenSubtitlesOptions _options;
    private readonly TimeProvider _time;
    private readonly SemaphoreSlim _session = new(1, 1);
    private readonly SemaphoreSlim _pace = new(1, 1);
    private DateTimeOffset _nextRequest;
    private DateTimeOffset _nextLogin;
    private string? _token;
    private Uri _baseAddress;
    private bool _loginRefused;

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
        _http = http;
        _options = options;
        _time = time ?? throw new ArgumentNullException(nameof(time));
        _baseAddress = WithSlash(options.BaseAddress);
    }

    /// <summary>Gets the account that logged in, once logged in.</summary>
    public OpenSubtitlesUser? User { get; private set; }

    /// <summary>Logs in with the account of the settings, if not logged in yet.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The account; <see langword="null" /> when the settings have no account.</returns>
    /// <exception cref="OpenSubtitlesException">The login failed (<see cref="OpenSubtitlesException.LoginRefused" /> for wrong credentials).</exception>
    public async Task<OpenSubtitlesUser?> LoginAsync(CancellationToken cancellationToken = default)
    {
        await EnsureLoggedInAsync(cancellationToken).ConfigureAwait(false);
        return User;
    }

    /// <summary>Logs out, if logged in: the API destroys the token. A later request logs in again.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the session is closed.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the logout for a reason other than an expired token.</exception>
    public async Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        await _session.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_token is not { } token)
            {
                return;
            }

            using var request = Request(HttpMethod.Delete, new Uri(_baseAddress, "logout"), null, token);
            using var response = await PacedSendAsync(request, cancellationToken).ConfigureAwait(false);
            // A refused token is already gone.
            if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.Unauthorized)
            {
                throw await ErrorAsync(response, "logout", false, cancellationToken).ConfigureAwait(false);
            }

            _token = null;
            User = null;
            _baseAddress = WithSlash(_options.BaseAddress);
        }
        finally
        {
            _session.Release();
        }
    }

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
    /// <exception cref="OpenSubtitlesException">The link did not give a file.</exception>
    public async Task<byte[]> DownloadFileAsync(SubtitleDownload download, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(download);
        using var request = new HttpRequestMessage(HttpMethod.Get, download.Link);
        request.Headers.UserAgent.ParseAdd(_options.UserAgent);
        using var response = await PacedSendAsync(request, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new OpenSubtitlesException(response.StatusCode,
                $"The subtitle file '{download.FileName}' could not be fetched: HTTP {(int)response.StatusCode}.");
        }

        if (response.Content.Headers.ContentLength > MaxFileLength)
        {
            throw new OpenSubtitlesException($"The subtitle file '{download.FileName}' is larger than 10 MB.");
        }

        return await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _session.Dispose();
        _pace.Dispose();
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string path, Func<HttpContent>? content,
        JsonTypeInfo<T> typeInfo, bool countsDownload, CancellationToken cancellationToken)
        where T : class
    {
        var endpoint = path.Split('?')[0];
        for (var attempt = 1; ; attempt++)
        {
            await EnsureLoggedInAsync(cancellationToken).ConfigureAwait(false);
            var token = _token;
            using var request = Request(method, new Uri(_baseAddress, path), content?.Invoke(), token);
            using var response = await PacedSendAsync(request, cancellationToken).ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.Unauthorized && token is not null && attempt == 1)
            {
                // The token expired or was revoked: log in again once.
                await ForgetTokenAsync(token, cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw await ErrorAsync(response, endpoint, countsDownload, cancellationToken).ConfigureAwait(false);
            }

            return await ReadAsync(response, typeInfo, endpoint, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task EnsureLoggedInAsync(CancellationToken cancellationToken)
    {
        if (!_options.HasAccount || _token is not null)
        {
            return;
        }

        await _session.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_token is not null)
            {
                return;
            }

            if (_loginRefused)
            {
                throw new OpenSubtitlesException(HttpStatusCode.Unauthorized,
                    "OpenSubtitles refused the user name or password; fix them and restart.")
                { LoginRefused = true };
            }

            var wait = _nextLogin - _time.GetUtcNow();
            if (wait > TimeSpan.Zero)
            {
                await Task.Delay(wait, _time, cancellationToken).ConfigureAwait(false);
            }

            _nextLogin = _time.GetUtcNow() + LoginInterval;
            var body = new LoginRequest(_options.Username!, _options.Password!);
            using var request = Request(HttpMethod.Post, new Uri(WithSlash(_options.BaseAddress), "login"),
                JsonContent.Create(body, OpenSubtitlesJsonContext.Default.LoginRequest), null);
            using var response = await PacedSendAsync(request, cancellationToken).ConfigureAwait(false);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                _loginRefused = true;
                throw new OpenSubtitlesException(response.StatusCode,
                    "OpenSubtitles refused the user name or password; fix them and restart.")
                { LoginRefused = true };
            }

            if (!response.IsSuccessStatusCode)
            {
                throw await ErrorAsync(response, "login", false, cancellationToken).ConfigureAwait(false);
            }

            var login = await ReadAsync(response, OpenSubtitlesJsonContext.Default.OpenSubtitlesLogin, "login",
                cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(login.Token))
            {
                throw new OpenSubtitlesException("OpenSubtitles answered the login without a token.");
            }

            _baseAddress = ResolveBaseAddress(login.BaseUrl, _options.BaseAddress);
            User = login.User;
            _token = login.Token;
        }
        finally
        {
            _session.Release();
        }
    }

    private async Task ForgetTokenAsync(string token, CancellationToken cancellationToken)
    {
        await _session.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_token == token)
            {
                _token = null;
            }
        }
        finally
        {
            _session.Release();
        }
    }

    private HttpRequestMessage Request(HttpMethod method, Uri uri, HttpContent? content, string? token)
    {
        var request = new HttpRequestMessage(method, uri) { Content = content };
        request.Headers.Add("Api-Key", _options.ApiKey);
        request.Headers.UserAgent.ParseAdd(_options.UserAgent);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }

    private async Task<HttpResponseMessage> PacedSendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await _pace.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var wait = _nextRequest - _time.GetUtcNow();
            if (wait > TimeSpan.Zero)
            {
                await Task.Delay(wait, _time, cancellationToken).ConfigureAwait(false);
            }

            _nextRequest = _time.GetUtcNow() + _options.MinRequestInterval;
        }
        finally
        {
            _pace.Release();
        }

        return await _http().SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response, JsonTypeInfo<T> typeInfo, string endpoint,
        CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            return await response.Content.ReadFromJsonAsync(typeInfo, cancellationToken).ConfigureAwait(false)
                   ?? throw new OpenSubtitlesException($"OpenSubtitles answered an empty body for '{endpoint}'.");
        }
        catch (JsonException e)
        {
            throw new OpenSubtitlesException($"OpenSubtitles answered a body that is not valid for '{endpoint}'.", e);
        }
    }

    private static async Task<OpenSubtitlesException> ErrorAsync(HttpResponseMessage response, string endpoint,
        bool countsDownload, CancellationToken cancellationToken)
    {
        OpenSubtitlesError? error = null;
        try
        {
            error = await response.Content.ReadFromJsonAsync(OpenSubtitlesJsonContext.Default.OpenSubtitlesError,
                cancellationToken).ConfigureAwait(false);
        }
        catch (Exception e) when (e is JsonException or NotSupportedException or InvalidOperationException)
        {
            // Not JSON: keep the status alone.
        }

        var text = error?.Message ?? (error?.Errors is { Count: > 0 } errors ? string.Join("; ", errors) : null) ??
            response.ReasonPhrase ?? "no message";
        var status = (int)response.StatusCode;
        // The quota answer is not documented; a 406, or any refusal that reports no download left, is taken as it.
        var quota = countsDownload && (status == 406 || error?.Remaining <= 0);
        return new OpenSubtitlesException(response.StatusCode,
            quota
                ? $"The OpenSubtitles download quota is used up{(error?.ResetTimeUtc is { } at ? $" until {at:u}" : "")}: {text}"
                : $"OpenSubtitles answered {status} for '{endpoint}': {text}")
        {
            QuotaExceeded = quota,
            QuotaResetsAt = quota ? error?.ResetTimeUtc : null,
        };
    }

    /// <summary>The address later requests go to: the login's <c>base_url</c> (a host or an address), else the configured one.</summary>
    internal static Uri ResolveBaseAddress(string? baseUrl, Uri configured)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return WithSlash(configured);
        }

        if (Uri.TryCreate(baseUrl, UriKind.Absolute, out var absolute) && absolute.Scheme is "https" or "http")
        {
            return WithSlash(absolute.AbsolutePath is "/" or "" ? new Uri(absolute, configured.AbsolutePath) : absolute);
        }

        var builder = new UriBuilder(configured) { Host = baseUrl.Trim().TrimEnd('/') };
        return WithSlash(builder.Uri);
    }

    private static Uri WithSlash(Uri uri) =>
        uri.AbsoluteUri.EndsWith('/') ? uri : new Uri(uri.AbsoluteUri + "/");
}
