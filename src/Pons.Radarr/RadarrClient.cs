using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Options;
using Pons.Http;
using Pons.Radarr.Serialization;

namespace Pons.Radarr;

/// <summary>A Radarr client with reads and explicit monitoring/rescan operations.</summary>
/// <remarks>Instances support concurrent calls. Settings are captured at construction.
/// The caller owns the supplied HttpClient. HTTP 404 returns null only for single-resource methods.
/// API errors and malformed JSON throw RadarrException. Network failures remain HttpRequestException;
/// caller cancellation and body deadlines remain OperationCanceledException.</remarks>
public sealed partial class RadarrClient : IRadarrClient
{
    /// <summary>The factory-managed HTTP client name.</summary>
    public const string HttpClientName = "Pons.Radarr";

    private readonly HttpClient _httpClient;
    private readonly JsonHttpTransport _transport;
    private readonly Uri _baseAddress;
    private readonly string _apiKey;
    private readonly TimeSpan _bodyTimeout;

    /// <summary>Creates a client using validated connection settings.</summary>
    /// <param name="httpClient">The HTTP pipeline. Its base address is not used.</param>
    /// <param name="options">The server settings.</param>
    public RadarrClient(HttpClient httpClient, IOptions<RadarrOptions> options)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        var settings = options.Value;
        var validation = new Configuration.RadarrOptionsValidator().Validate(null, settings);
        if (validation.Failed)
        {
            throw new OptionsValidationException(Options.DefaultName, typeof(RadarrOptions), validation.Failures);
        }
        _httpClient = httpClient;
        _transport = new JsonHttpTransport(httpClient);
        _baseAddress = HttpApiUri.WithTrailingSlash(settings.BaseAddress!);
        _apiKey = settings.ApiKey;
        _bodyTimeout = settings.ResponseBodyTimeout;
    }

    /// <inheritdoc />
    public Task<RadarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "system/status", Metadata<RadarrSystemStatus>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "health", Metadata<IReadOnlyList<RadarrHealthIssue>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "qualityprofile", Metadata<IReadOnlyList<RadarrQualityProfile>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "rootfolder", Metadata<IReadOnlyList<RadarrRootFolder>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrTag>> GetTagsAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "tag", Metadata<IReadOnlyList<RadarrTag>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovie>> GetMoviesAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "movie", Metadata<IReadOnlyList<RadarrMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<RadarrMovie?> GetMovieAsync(int id, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return GetAsync(
            $"movie/{Number(id)}", Metadata<RadarrMovie>(), true, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovie>> LookupMoviesAsync(string term,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        return RequiredAsync(
            HttpApiUri.WithQuery("movie/lookup",
                [new("term", term)]), Metadata<IReadOnlyList<RadarrMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<RadarrPage<RadarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        return RequiredAsync(
            HttpApiUri.WithQuery("queue",
                [new("page", Number(page)), new("pageSize", Number(pageSize))]),
            Metadata<RadarrPage<RadarrQueueItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<RadarrPage<RadarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        return RequiredAsync(
            HttpApiUri.WithQuery("history",
                [new("page", Number(page)), new("pageSize", Number(pageSize))]),
            Metadata<RadarrPage<RadarrHistoryItem>>(), cancellationToken);
    }

    private async Task<T> RequiredAsync<T>(string endpoint, JsonTypeInfo<T> metadata,
        CancellationToken cancellationToken) where T : class =>
        await GetAsync(endpoint, metadata, false, cancellationToken).ConfigureAwait(false)
        ?? throw new RadarrException("Radarr answered an empty response.");

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static JsonTypeInfo<T> Metadata<T>() =>
        (JsonTypeInfo<T>)RadarrJsonContext.Default.GetTypeInfo(typeof(T))!;

    private async Task<T?> GetAsync<T>(string endpoint, JsonTypeInfo<T> metadata, bool allowNotFound,
        CancellationToken cancellationToken) where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_baseAddress, "api/v3/" + endpoint));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        try
        {
            var response = await _transport.SendAsync(request, metadata, _bodyTimeout, cancellationToken)
                .ConfigureAwait(false);
            if (allowNotFound && response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            if (!response.IsSuccessStatusCode)
            {
                // Do not include response bodies, query values or credentials in diagnostics.
                throw new RadarrException(response.StatusCode, "Radarr returned HTTP " +
                    ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
            }
            return response.Value;
        }
        catch (JsonException error)
        {
            throw new RadarrException("Radarr returned an invalid JSON response.", error);
        }
    }
}
