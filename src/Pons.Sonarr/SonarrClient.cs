using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Options;
using Pons.Http;
using Pons.Sonarr.Serialization;

namespace Pons.Sonarr;

/// <summary>A Sonarr client with reads and explicit monitoring/rescan operations.</summary>
/// <remarks>Instances support concurrent calls. Settings are captured at construction.
/// The caller owns the supplied HttpClient. HTTP 404 returns null only for single-resource methods.
/// API errors and malformed JSON throw SonarrException. Network failures remain HttpRequestException;
/// caller cancellation and body deadlines remain OperationCanceledException.</remarks>
public sealed partial class SonarrClient : ISonarrClient
{
    /// <summary>The factory-managed HTTP client name.</summary>
    public const string HttpClientName = "Pons.Sonarr";

    private readonly HttpClient _httpClient;
    private readonly JsonHttpTransport _transport;
    private readonly Uri _baseAddress;
    private readonly string _apiKey;
    private readonly TimeSpan _bodyTimeout;

    /// <summary>Creates a client using validated connection settings.</summary>
    /// <param name="httpClient">The HTTP pipeline. Its base address is not used.</param>
    /// <param name="options">The server settings.</param>
    public SonarrClient(HttpClient httpClient, IOptions<SonarrOptions> options)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        var settings = options.Value;
        var validation = new Configuration.SonarrOptionsValidator().Validate(null, settings);
        if (validation.Failed)
        {
            throw new OptionsValidationException(Options.DefaultName, typeof(SonarrOptions), validation.Failures);
        }
        _httpClient = httpClient;
        _transport = new JsonHttpTransport(httpClient);
        _baseAddress = HttpApiUri.WithTrailingSlash(settings.BaseAddress!);
        _apiKey = settings.ApiKey;
        _bodyTimeout = settings.ResponseBodyTimeout;
    }

    /// <inheritdoc />
    public Task<SonarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "system/status", Metadata<SonarrSystemStatus>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "health", Metadata<IReadOnlyList<SonarrHealthIssue>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "qualityprofile", Metadata<IReadOnlyList<SonarrQualityProfile>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "rootfolder", Metadata<IReadOnlyList<SonarrRootFolder>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrTag>> GetTagsAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "tag", Metadata<IReadOnlyList<SonarrTag>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrSeries>> GetAllSeriesAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "series", Metadata<IReadOnlyList<SonarrSeries>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SonarrSeries?> GetSeriesAsync(int id, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return GetAsync(
            $"series/{Number(id)}", Metadata<SonarrSeries>(), true, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrSeries>> LookupSeriesAsync(string term,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        return RequiredAsync(
            HttpApiUri.WithQuery("series/lookup",
                [new("term", term)]), Metadata<IReadOnlyList<SonarrSeries>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrEpisode>> GetEpisodesAsync(int seriesId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        return RequiredAsync(
            HttpApiUri.WithQuery("episode",
                [new("seriesId", Number(seriesId))]), Metadata<IReadOnlyList<SonarrEpisode>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SonarrEpisode?> GetEpisodeAsync(int id, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return GetAsync(
            $"episode/{Number(id)}", Metadata<SonarrEpisode>(), true, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SonarrPage<SonarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        return RequiredAsync(
            HttpApiUri.WithQuery("queue",
                [new("page", Number(page)), new("pageSize", Number(pageSize))]),
            Metadata<SonarrPage<SonarrQueueItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SonarrPage<SonarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        return RequiredAsync(
            HttpApiUri.WithQuery("history",
                [new("page", Number(page)), new("pageSize", Number(pageSize))]),
            Metadata<SonarrPage<SonarrHistoryItem>>(), cancellationToken);
    }

    private async Task<T> RequiredAsync<T>(string endpoint, JsonTypeInfo<T> metadata,
        CancellationToken cancellationToken) where T : class =>
        await GetAsync(endpoint, metadata, false, cancellationToken).ConfigureAwait(false)
        ?? throw new SonarrException("Sonarr answered an empty response.");

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static JsonTypeInfo<T> Metadata<T>() =>
        (JsonTypeInfo<T>)SonarrJsonContext.Default.GetTypeInfo(typeof(T))!;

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
                throw new SonarrException(response.StatusCode, "Sonarr returned HTTP " +
                    ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
            }
            return response.Value;
        }
        catch (JsonException error)
        {
            throw new SonarrException("Sonarr returned an invalid JSON response.", error);
        }
    }
}
