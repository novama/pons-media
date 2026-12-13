using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Pons.Http;
using Pons.Internal;
using Pons.Seerr.Serialization;

namespace Pons.Seerr;

/// <summary>A Seerr client with catalog reads and explicit request/job-management operations.</summary>
/// <remarks>Instances support concurrent calls. Settings are captured at construction. The caller owns
/// the supplied HttpClient. Only single-resource GET reads translate HTTP 404 to null. Mutations can
/// trigger downloads or notifications; the default pipeline does not retry them automatically.</remarks>
public sealed partial class SeerrClient : ISeerrClient
{
    /// <summary>The factory-managed HTTP client name.</summary>
    public const string HttpClientName = "Pons.Seerr";

    private readonly HttpClient _httpClient;
    private readonly JsonHttpTransport _transport;
    private readonly Uri _baseAddress;
    private readonly string _apiKey;
    private readonly TimeSpan _bodyTimeout;

    /// <summary>Creates a client with validated connection settings.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">Server root, API key and response-body timeout.</param>
    public SeerrClient(HttpClient httpClient, IOptions<SeerrOptions> options)
        : this(httpClient, options, NullLogger<SeerrClient>.Instance)
    {
    }

    /// <summary>Creates a client with an application-provided logger.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">The client settings.</param>
    /// <param name="logger">Receives safe Debug operation-completion events.</param>
    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public SeerrClient(HttpClient httpClient, IOptions<SeerrOptions> options, ILogger<SeerrClient> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _diagnostics = new ClientOperationDiagnostics<SeerrClient>(logger);
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        var settings = options.Value;
        var validation = new Configuration.SeerrOptionsValidator().Validate(null, settings);
        if (validation.Failed)
        {
            throw new OptionsValidationException(Options.DefaultName, typeof(SeerrOptions), validation.Failures);
        }
        _httpClient = httpClient;
        _transport = new JsonHttpTransport(httpClient);
        _baseAddress = HttpApiUri.WithTrailingSlash(settings.BaseAddress!);
        _apiKey = settings.ApiKey;
        _bodyTimeout = settings.ResponseBodyTimeout;
    }

    private static JsonTypeInfo<T> Metadata<T>() => (JsonTypeInfo<T>)SeerrJsonContext.Default.GetTypeInfo(typeof(T))!;
    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
    private static string? Number(int? value) => value is { } number ? Number(number) : null;
    private static string? Flag(bool? value) => value is { } flag ? flag ? "true" : "false" : null;

    private HttpRequestMessage Request(HttpMethod method, string endpoint)
    {
        var request = new HttpRequestMessage(method, new Uri(_baseAddress, "api/v1/" + endpoint));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return request;
    }

    private Task<T?> ReadSingleAsync<T>(string endpoint, CancellationToken token) where T : class =>
        SendAsync(HttpMethod.Get, endpoint, Metadata<T>(), null, true, token);

    private async Task<T> ReadAsync<T>(string endpoint, CancellationToken token) where T : class =>
        await SendAsync(HttpMethod.Get, endpoint, Metadata<T>(), null, false, token).ConfigureAwait(false)
        ?? throw new SeerrException("Seerr answered an empty response.");

    private async Task<T?> SendAsync<T>(HttpMethod method, string endpoint, JsonTypeInfo<T> metadata,
        HttpContent? content, bool allowNotFound, CancellationToken token) where T : class
    {
        using var request = Request(method, endpoint);
        request.Content = content;
        try
        {
            var response = await _transport.SendAsync(request, metadata, _bodyTimeout, token).ConfigureAwait(false);
            if (allowNotFound && response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            EnsureSuccess(response.StatusCode);
            return response.Value;
        }
        catch (JsonException error)
        {
            throw new SeerrException("Seerr returned an invalid JSON response.", error);
        }
    }

    private async Task<SeerrMediaRequest> MutateAsync<T>(HttpMethod method, string path, T body,
        JsonTypeInfo<T> metadata, CancellationToken token) =>
        await SendAsync(method, path, Metadata<SeerrMediaRequest>(), JsonContent.Create(body, metadata), false, token)
            .ConfigureAwait(false) ?? throw new SeerrException("Seerr answered an empty request response.");

    private async Task<SeerrMediaRequest> ActAsync(int id, string action, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return await SendAsync(HttpMethod.Post, $"request/{Number(id)}/{action}", Metadata<SeerrMediaRequest>(),
            null, false, token).ConfigureAwait(false) ?? throw new SeerrException("Seerr answered an empty request response.");
    }

    private static void EnsureSuccess(HttpStatusCode status)
    {
        if ((int)status is < 200 or >= 300)
        {
            throw new SeerrException(status, "Seerr returned HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private static void OptionalText(string? text, string argumentName)
    {
        if (text is not null && (string.IsNullOrWhiteSpace(text) || text.Any(char.IsControl)))
        {
            throw new ArgumentException("Supplied text must be nonblank without control characters.", argumentName);
        }
    }

    private static void Choice(string? value, string argumentName, params string[] allowed)
    {
        if (value is not null && !allowed.Contains(value, StringComparer.Ordinal))
        {
            throw new ArgumentException("Unsupported parameter value.", argumentName);
        }
    }

    private static List<KeyValuePair<string, string?>> Catalog(int page, string? language, string argumentName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page, argumentName);
        OptionalText(language, argumentName);
        return [new("page", Number(page)), new("language", language)];
    }

    private static List<KeyValuePair<string, string?>> Paging(int take, int skip, string argumentName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take, argumentName);
        ArgumentOutOfRangeException.ThrowIfNegative(skip, argumentName);
        return [new("take", Number(take)), new("skip", Number(skip))];
    }
}
