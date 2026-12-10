using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Pons.Http;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles.Http;

/// <summary>Builds the requests of the API, sends them spaced by the configured interval and reads the answers.</summary>
internal sealed class OpenSubtitlesTransport : IDisposable
{
    private readonly Func<HttpClient> _http;
    private readonly OpenSubtitlesOptions _options;
    private readonly RequestPacer _pacer;

    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesTransport" /> class.</summary>
    /// <param name="http">Gives the <see cref="HttpClient" /> to send with.</param>
    /// <param name="options">The settings.</param>
    /// <param name="time">The clock, for spacing requests.</param>
    public OpenSubtitlesTransport(Func<HttpClient> http, OpenSubtitlesOptions options, TimeProvider time)
    {
        _http = http;
        _options = options;
        _pacer = new RequestPacer(time, options.MinRequestInterval);
    }

    /// <summary>Creates a request with the API key, the user agent and, when given, the token.</summary>
    /// <param name="method">The method.</param>
    /// <param name="uri">The address.</param>
    /// <param name="content">The body, if any.</param>
    /// <param name="token">The session token, if any.</param>
    /// <returns>The request.</returns>
    public HttpRequestMessage CreateRequest(HttpMethod method, Uri uri, HttpContent? content, string? token)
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

    /// <summary>Sends a request once its turn comes.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">Cancels the wait and the request.</param>
    /// <returns>The answer, with its headers read.</returns>
    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Keep standalone clients paced too; the factory's inner handler also covers retry attempts.
        await _pacer.WaitTurnAsync(cancellationToken).ConfigureAwait(false);
        return await _http().SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Reads a successful answer.</summary>
    /// <typeparam name="T">The content.</typeparam>
    /// <param name="response">The answer.</param>
    /// <param name="typeInfo">How to read the content.</param>
    /// <param name="endpoint">The endpoint, for messages.</param>
    /// <param name="timeout">The response-body deadline.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The content.</returns>
    public static async Task<T> ReadAsync<T>(HttpResponseMessage response, JsonTypeInfo<T> typeInfo, string endpoint,
        TimeSpan timeout, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            return await HttpResponseReader.ReadJsonAsync(response, typeInfo, timeout, cancellationToken)
                       .ConfigureAwait(false)
                   ?? throw new OpenSubtitlesException($"OpenSubtitles answered an empty body for '{endpoint}'.");
        }
        catch (JsonException e)
        {
            throw new OpenSubtitlesException($"OpenSubtitles answered a body that is not valid for '{endpoint}'.", e);
        }
    }

    /// <summary>Turns a refusal into an exception, with the API's message.</summary>
    /// <param name="response">The answer.</param>
    /// <param name="endpoint">The endpoint, for messages.</param>
    /// <param name="countsDownload">Whether the request spends a download, so a refusal may be the quota.</param>
    /// <param name="timeout">The response-body deadline.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The exception to throw.</returns>
    public static async Task<OpenSubtitlesException> ErrorAsync(HttpResponseMessage response, string endpoint,
        bool countsDownload, TimeSpan timeout, CancellationToken cancellationToken)
    {
        OpenSubtitlesError? error = null;
        try
        {
            error = await HttpResponseReader.ReadJsonAsync(response, OpenSubtitlesJsonContext.Default.OpenSubtitlesError,
                timeout, cancellationToken).ConfigureAwait(false);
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

    /// <inheritdoc />
    public void Dispose() => _pacer.Dispose();
}
