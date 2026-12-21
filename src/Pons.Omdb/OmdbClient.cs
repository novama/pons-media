using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Pons.Http;
using Pons.Internal;
using Pons.Omdb.Serialization;

namespace Pons.Omdb;

/// <summary>A concurrent, read-only OMDb client with explicit page reads and no automatic provider fallback.</summary>
/// <remarks>Settings are captured at construction. The caller owns HttpClient. Network failures remain
/// HttpRequestException; caller cancellation and body deadlines remain OperationCanceledException.</remarks>
public sealed partial class OmdbClient : IOmdbClient
{
    /// <summary>The factory-managed HTTP client name.</summary>
    public const string HttpClientName = "Pons.Omdb";

    private const int MaximumErrorBodyBytes = 4096;

    private readonly HttpClient _httpClient;
    private readonly Uri _baseAddress;
    private readonly string _apiKey;
    private readonly TimeSpan _bodyTimeout;
    private readonly ClientOperationDiagnostics<OmdbClient> _diagnostics;

    /// <summary>Creates a client with validated settings and quiet diagnostics.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">The connection settings.</param>
    public OmdbClient(HttpClient httpClient, IOptions<OmdbOptions> options)
        : this(httpClient, options, NullLogger<OmdbClient>.Instance) { }

    /// <summary>Creates a client with safe application-provided operation logging.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">The connection settings.</param>
    /// <param name="logger">Receives safe Debug completion events.</param>
    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public OmdbClient(HttpClient httpClient, IOptions<OmdbOptions> options, ILogger<OmdbClient> logger)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);
        var settings = options.Value;
        var validation = new Configuration.OmdbOptionsValidator().Validate(null, settings);
        if (validation.Failed)
        {
            throw new OptionsValidationException(Options.DefaultName, typeof(OmdbOptions), validation.Failures);
        }
        _httpClient = httpClient;
        _baseAddress = HttpApiUri.WithTrailingSlash(settings.BaseAddress);
        _apiKey = settings.ApiKey;
        _bodyTimeout = settings.ResponseBodyTimeout;
        _diagnostics = new ClientOperationDiagnostics<OmdbClient>(logger);
    }

    private Task<OmdbSearchPage> CoreSearchAsync(OmdbSearchQuery query, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentException.ThrowIfNullOrWhiteSpace(query.Title, nameof(query));
        ValidateFilters(query.Type, query.Year, nameof(query));
        ArgumentOutOfRangeException.ThrowIfLessThan(query.Page, 1, nameof(query));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(query.Page, 100, nameof(query));
        return ReadSearchAsync(query, token);
    }

    private async Task<OmdbSearchPage> ReadSearchAsync(OmdbSearchQuery query, CancellationToken token)
    {
        var (value, status) = await ReadAsync(
            [new("s", query.Title), new("type", TypeValue(query.Type)), new("y", Number(query.Year)),
             new("page", Number(query.Page))], OmdbJsonContext.Default.OmdbSearchResponse, token).ConfigureAwait(false);
        if (!ValidateResponse(value.Response, value.Error, status))
        {
            return new OmdbSearchPage { Page = query.Page };
        }
        if (value.Search is null || value.TotalResults is not >= 0 ||
            value.TotalResults < value.Search.Count ||
            (value.Search.Count == 0 && value.TotalResults > 0) ||
            value.Search.Any(item => item is null || !IsIdentity(item.ImdbId, item.Title)))
        {
            throw new OmdbException("OMDb returned an invalid search page.");
        }
        return new OmdbSearchPage { Page = query.Page, TotalResults = value.TotalResults.Value, Results = value.Search };
    }

    private Task<OmdbTitle?> CoreGetByImdbIdAsync(string imdbId, OmdbDetailsQuery? query, CancellationToken token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imdbId);
        if (!ImdbIdPattern().IsMatch(imdbId))
        {
            throw new ArgumentException("Use an IMDb title ID with a tt prefix and at least seven digits.", nameof(imdbId));
        }
        var plot = PlotValue(query?.Plot ?? OmdbPlot.Brief, nameof(query));
        return ReadTitleAsync([new("i", imdbId), new("plot", plot)], imdbId, token);
    }

    private Task<OmdbTitle?> CoreGetByTitleAsync(OmdbTitleQuery query, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentException.ThrowIfNullOrWhiteSpace(query.Title, nameof(query));
        ValidateFilters(query.Type, query.Year, nameof(query));
        var plot = PlotValue(query.Plot, nameof(query));
        return ReadTitleAsync([new("t", query.Title), new("type", TypeValue(query.Type)),
            new("y", Number(query.Year)), new("plot", plot)], null, token);
    }

    private async Task<OmdbTitle?> ReadTitleAsync(KeyValuePair<string, string?>[] parameters,
        string? expectedId, CancellationToken token)
    {
        var (value, status) = await ReadAsync(parameters, OmdbJsonContext.Default.OmdbTitle, token).ConfigureAwait(false);
        if (!ValidateResponse(value.Response, value.Error, status))
        {
            return null;
        }
        if (!IsIdentity(value.ImdbId, value.Title) ||
            (expectedId is not null && !string.Equals(value.ImdbId, expectedId, StringComparison.Ordinal)))
        {
            throw new OmdbException("OMDb returned an invalid or mismatched title identity.");
        }
        return value;
    }

    private async Task<(T Value, HttpStatusCode Status)> ReadAsync<T>(KeyValuePair<string, string?>[] parameters,
        JsonTypeInfo<T> metadata, CancellationToken token) where T : class
    {
        // "./" addresses OMDb's root while preserving proxy prefixes and using the shared escaping rules.
        var endpoint = HttpApiUri.WithQuery("./", [new("apikey", _apiKey), new("r", "json"), .. parameters]);
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_baseAddress, endpoint));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var code = await ReadHttpErrorCodeAsync(response, token).ConfigureAwait(false);
            var message = "OMDb returned HTTP " + ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".";
            throw code is null
                ? new OmdbException(response.StatusCode, message)
                : new OmdbException(response.StatusCode, message, code);
        }

        try
        {
            var value = await HttpResponseReader.ReadJsonAsync(response, metadata, _bodyTimeout, token)
                .ConfigureAwait(false);
            return (value ?? throw new OmdbException("OMDb returned an empty JSON response."), response.StatusCode);
        }
        catch (JsonException error)
        {
            throw new OmdbException("OMDb returned invalid JSON.", error);
        }
    }

    private async Task<string?> ReadHttpErrorCodeAsync(HttpResponseMessage response, CancellationToken token)
    {
        if (response.StatusCode is not (HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or
            HttpStatusCode.TooManyRequests))
        {
            return null;
        }

        try
        {
            var body = await HttpResponseReader.ReadBytesAsync(response, MaximumErrorBodyBytes, _bodyTimeout, token)
                .ConfigureAwait(false);
            var error = JsonSerializer.Deserialize(body, OmdbJsonContext.Default.OmdbErrorResponse);
            return string.Equals(error?.Response, "False", StringComparison.OrdinalIgnoreCase)
                ? AuthenticationOrQuotaCode(error?.Error)
                : null;
        }
        catch (Exception error) when (error is JsonException or HttpRequestException or IOException)
        {
            // A malformed, oversized or unreadable error body still has a usable HTTP status.
            return null;
        }
    }

    private static bool ValidateResponse(string? response, string? error, HttpStatusCode status)
    {
        if (string.Equals(response, "True", StringComparison.OrdinalIgnoreCase) && error is null)
        {
            return true;
        }
        if (!string.Equals(response, "False", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(error))
        {
            throw new OmdbException("OMDb returned an invalid response envelope.");
        }
        if (error is "Movie not found!" or "Series not found!" or "Episode not found!")
        {
            return false;
        }
        var code = AuthenticationOrQuotaCode(error) ??
            (error == "Too many results." ? "SearchTooBroad" : "ProviderError");
        // Never reflect arbitrary provider error text, which can contain the query or credentials.
        throw new OmdbException(status, "OMDb rejected the request (" + code + ").", code);
    }

    private static string? AuthenticationOrQuotaCode(string? error) => error switch
    {
        "Invalid API key!" or "No API key provided." => "AuthenticationFailed",
        "Request limit reached!" or "Daily request limit reached!" => "QuotaExceeded",
        _ => null,
    };

    private static bool IsIdentity(string? id, string? title) =>
        id is not null && ImdbIdPattern().IsMatch(id) && !string.IsNullOrWhiteSpace(title);

    private static void ValidateFilters(OmdbMediaType? type, int? year, string parameterName)
    {
        if (type is { } value && !Enum.IsDefined(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, "Type must select a movie or series.");
        }
        if (year is < 1 or > 9999)
        {
            throw new ArgumentOutOfRangeException(parameterName, "Year must be between 1 and 9999.");
        }
    }

    private static string? TypeValue(OmdbMediaType? type) => type switch
    {
        null => null,
        OmdbMediaType.Movie => "movie",
        OmdbMediaType.Series => "series",
        _ => throw new InvalidOperationException("The media filter was not validated."),
    };

    private static string PlotValue(OmdbPlot plot, string parameterName) => plot switch
    {
        OmdbPlot.Brief => "short",
        OmdbPlot.Full => "full",
        _ => throw new ArgumentOutOfRangeException(parameterName, "Plot must select brief or full."),
    };

    private static string? Number(int? value) => value?.ToString(CultureInfo.InvariantCulture);

    [GeneratedRegex(@"^tt[0-9]{7,}\z", RegexOptions.NonBacktracking)]
    private static partial Regex ImdbIdPattern();
}
