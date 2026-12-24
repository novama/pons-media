using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Pons.Bazarr.Serialization;
using Pons.Http;
using Pons.Internal;

namespace Pons.Bazarr;

/// <summary>A client for Bazarr reads and explicit library synchronization.</summary>
/// <remarks>Instances support concurrent calls. Settings are captured at construction.
/// The caller owns the supplied HttpClient. HTTP 404 returns null only for single-resource methods.
/// API errors and malformed JSON throw BazarrException. Network failures remain HttpRequestException;
/// caller cancellation and body deadlines remain OperationCanceledException.</remarks>
public sealed partial class BazarrClient : IBazarrClient
{
    /// <summary>The factory-managed HTTP client name.</summary>
    public const string HttpClientName = "Pons.Bazarr";

    private readonly HttpClient _httpClient;
    private readonly JsonHttpTransport _transport;
    private readonly Uri _baseAddress;
    private readonly string _apiKey;
    private readonly TimeSpan _bodyTimeout;

    /// <summary>Creates a client using validated connection settings.</summary>
    /// <param name="httpClient">The HTTP pipeline. Its base address is not used.</param>
    /// <param name="options">The server settings.</param>
    public BazarrClient(HttpClient httpClient, IOptions<BazarrOptions> options)
        : this(httpClient, options, NullLogger<BazarrClient>.Instance)
    {
    }

    /// <summary>Creates a client with an application-provided logger.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">The client settings.</param>
    /// <param name="logger">Receives safe Debug operation-completion events.</param>
    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public BazarrClient(HttpClient httpClient, IOptions<BazarrOptions> options, ILogger<BazarrClient> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _diagnostics = new ClientOperationDiagnostics<BazarrClient>(logger);
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        var settings = options.Value;
        var validation = new Configuration.BazarrOptionsValidator().Validate(null, settings);
        if (validation.Failed)
        {
            throw new OptionsValidationException(Options.DefaultName, typeof(BazarrOptions), validation.Failures);
        }
        _httpClient = httpClient;
        _transport = new JsonHttpTransport(httpClient);
        _baseAddress = HttpApiUri.WithTrailingSlash(settings.BaseAddress!);
        _apiKey = settings.ApiKey;
        _bodyTimeout = settings.ResponseBodyTimeout;
    }

    /// <inheritdoc />
    private Task<BazarrSystemStatus> CoreGetSystemStatusAsync(CancellationToken cancellationToken = default)
    {
        return ReadEnvelopeAsync<BazarrSystemStatus>(
            "system/status", cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrHealthIssue>> CoreGetHealthAsync(CancellationToken cancellationToken = default)
    {
        return ReadEnvelopeAsync<IReadOnlyList<BazarrHealthIssue>>(
            "system/health", cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrJob>> CoreGetJobsAsync(CancellationToken cancellationToken = default)
    {
        return ReadEnvelopeAsync<IReadOnlyList<BazarrJob>>(
            "system/jobs", cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrLanguageProfile>> CoreGetLanguageProfilesAsync(CancellationToken cancellationToken = default)
    {
        return RequiredAsync(
            "system/languages/profiles", Metadata<IReadOnlyList<BazarrLanguageProfile>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrEpisode>> CoreGetEpisodesAsync(int seriesId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        return ReadEnvelopeAsync<IReadOnlyList<BazarrEpisode>>(
            HttpApiUri.WithQuery("episodes",
                [new("seriesid[]", Number(seriesId))]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<BazarrPage<BazarrMovie>> CoreGetMoviesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        return RequiredAsync(
            HttpApiUri.WithQuery("movies",
                [new("start", Number(start)), new("length", Number(length))]),
            Metadata<BazarrPage<BazarrMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<BazarrPage<BazarrSeries>> CoreGetSeriesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        return RequiredAsync(
            HttpApiUri.WithQuery("series",
                [new("start", Number(start)), new("length", Number(length))]),
            Metadata<BazarrPage<BazarrSeries>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<BazarrPage<BazarrWantedMovie>> CoreGetWantedMoviesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        return RequiredAsync(
            HttpApiUri.WithQuery("movies/wanted",
                [new("start", Number(start)), new("length", Number(length))]),
            Metadata<BazarrPage<BazarrWantedMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<BazarrPage<BazarrWantedEpisode>> CoreGetWantedEpisodesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        return RequiredAsync(
            HttpApiUri.WithQuery("episodes/wanted",
                [new("start", Number(start)), new("length", Number(length))]),
            Metadata<BazarrPage<BazarrWantedEpisode>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<BazarrPage<BazarrHistoryItem>> CoreGetMovieHistoryAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        return RequiredAsync(
            HttpApiUri.WithQuery("movies/history",
                [new("start", Number(start)), new("length", Number(length))]),
            Metadata<BazarrPage<BazarrHistoryItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<BazarrPage<BazarrHistoryItem>> CoreGetEpisodeHistoryAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        return RequiredAsync(
            HttpApiUri.WithQuery("episodes/history",
                [new("start", Number(start)), new("length", Number(length))]),
            Metadata<BazarrPage<BazarrHistoryItem>>(), cancellationToken);
    }

    private async Task<T> RequiredAsync<T>(string endpoint, JsonTypeInfo<T> metadata,
        CancellationToken cancellationToken) where T : class =>
        await GetAsync(endpoint, metadata, false, cancellationToken).ConfigureAwait(false)
        ?? throw new BazarrException("Bazarr answered an empty response.");

    private async Task<T> ReadEnvelopeAsync<T>(string endpoint, CancellationToken cancellationToken) where T : class =>
        (await RequiredAsync(endpoint, Metadata<BazarrEnvelope<T>>(), cancellationToken)
            .ConfigureAwait(false)).Data ?? throw new BazarrException("Bazarr answered without a data value.");

    private HttpRequestMessage CreateRequest(HttpMethod method, string endpoint)
    {
        var request = new HttpRequestMessage(method, new Uri(_baseAddress, "api/" + endpoint));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return request;
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static JsonTypeInfo<T> Metadata<T>() =>
        (JsonTypeInfo<T>)BazarrJsonContext.Default.GetTypeInfo(typeof(T))!;

    private async Task<T?> GetAsync<T>(string endpoint, JsonTypeInfo<T> metadata, bool allowNotFound,
        CancellationToken cancellationToken) where T : class
    {
        using var request = CreateRequest(HttpMethod.Get, endpoint);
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
                throw new BazarrException(response.StatusCode, "Bazarr returned HTTP " +
                    ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
            }
            return response.Value;
        }
        catch (JsonException error)
        {
            throw new BazarrException("Bazarr returned an invalid JSON response.", error);
        }
    }
}
