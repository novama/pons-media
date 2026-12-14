using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Pons.Http;
using Pons.Internal;
using Pons.Tautulli.Serialization;

namespace Pons.Tautulli;

/// <summary>A read-only client for Tautulli API v2.</summary>
/// <remarks>Instances support concurrent reads and capture settings at construction. The caller owns the
/// supplied HttpClient. HTTP errors, unsuccessful API envelopes and invalid JSON throw TautulliException.
/// Network failures remain HttpRequestException. Cancellation and body deadlines remain OperationCanceledException.
/// Only the explicitly supported read commands are exposed; Tautulli also has mutating GET commands.</remarks>
public sealed partial class TautulliClient : ITautulliClient
{
    /// <summary>The factory-managed HTTP client name.</summary>
    public const string HttpClientName = "Pons.Tautulli";

    private readonly JsonHttpTransport _transport;
    private readonly Uri _baseAddress;
    private readonly string _apiKey;
    private readonly TimeSpan _bodyTimeout;

    /// <summary>Creates a client using validated connection settings.</summary>
    /// <param name="httpClient">The HTTP pipeline; its base address is not used.</param>
    /// <param name="options">The connection settings.</param>
    public TautulliClient(HttpClient httpClient, IOptions<TautulliOptions> options)
        : this(httpClient, options, NullLogger<TautulliClient>.Instance)
    {
    }

    /// <summary>Creates a client with an application-provided logger.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">The client settings.</param>
    /// <param name="logger">Receives safe Debug operation-completion events.</param>
    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public TautulliClient(HttpClient httpClient, IOptions<TautulliOptions> options, ILogger<TautulliClient> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _diagnostics = new ClientOperationDiagnostics<TautulliClient>(logger);
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        var settings = options.Value;
        var validation = new Configuration.TautulliOptionsValidator().Validate(null, settings);
        if (validation.Failed)
        {
            throw new OptionsValidationException(Options.DefaultName, typeof(TautulliOptions), validation.Failures);
        }

        _transport = new JsonHttpTransport(httpClient);
        _baseAddress = HttpApiUri.WithTrailingSlash(settings.BaseAddress!);
        _apiKey = settings.ApiKey;
        _bodyTimeout = settings.ResponseBodyTimeout;
    }

    /// <inheritdoc />
    private Task<TautulliServerInfo> CoreGetServerInfoAsync(CancellationToken cancellationToken = default) =>
        ReadAsync("get_tautulli_info", Metadata<TautulliServerInfo>(), [], cancellationToken);

    /// <inheritdoc />
    private Task<TautulliActivity> CoreGetActivityAsync(CancellationToken cancellationToken = default) =>
        ReadAsync("get_activity", Metadata<TautulliActivity>(), [], cancellationToken);

    /// <inheritdoc />
    private Task<TautulliHistory> CoreGetHistoryAsync(TautulliHistoryQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new TautulliHistoryQuery();
        if (query.Start < 0 || query.Length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(query), "Start must be nonnegative and Length positive.");
        }

        return ReadAsync("get_history", Metadata<TautulliHistory>(),
            [new("start", Number(query.Start)), new("length", Number(query.Length)),
                new("user_id", query.UserId), new("section_id", query.SectionId), new("rating_key", query.RatingKey),
                new("search", query.Search), new("media_type", query.MediaType),
                new("include_activity", query.IncludeActivity ? "1" : "0"),
                new("grouping", query.Grouping is { } grouping ? grouping ? "1" : "0" : null),
                new("order_column", "date"), new("order_dir", "desc")], cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<TautulliLibrary>> CoreGetLibrariesAsync(CancellationToken cancellationToken = default) =>
        ReadAsync("get_libraries", Metadata<IReadOnlyList<TautulliLibrary>>(), [], cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<TautulliUser>> CoreGetUsersAsync(CancellationToken cancellationToken = default) =>
        ReadAsync("get_users", Metadata<IReadOnlyList<TautulliUser>>(), [], cancellationToken);

    /// <inheritdoc />
    private Task<TautulliRecentlyAdded> CoreGetRecentlyAddedAsync(int start = 0, int count = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        return ReadAsync("get_recently_added", Metadata<TautulliRecentlyAdded>(),
            [new("start", Number(start)), new("count", Number(count))], cancellationToken);
    }

    /// <inheritdoc />
    private Task<TautulliMediaItem> CoreGetMetadataAsync(string ratingKey, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ratingKey);
        return ReadAsync("get_metadata", Metadata<TautulliMediaItem>(), [new("rating_key", ratingKey)], cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<TautulliWatchTimeStats>> CoreGetLibraryWatchTimeStatsAsync(string sectionId, int? days = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sectionId);
        ValidateDays(days);
        return ReadAsync("get_library_watch_time_stats", Metadata<IReadOnlyList<TautulliWatchTimeStats>>(),
            [new("section_id", sectionId), new("query_days", days?.ToString(CultureInfo.InvariantCulture))],
            cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<TautulliWatchTimeStats>> CoreGetUserWatchTimeStatsAsync(string userId, int? days = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ValidateDays(days);
        return ReadAsync("get_user_watch_time_stats", Metadata<IReadOnlyList<TautulliWatchTimeStats>>(),
            [new("user_id", userId), new("query_days", days?.ToString(CultureInfo.InvariantCulture))], cancellationToken);
    }

    private static void ValidateDays(int? days)
    {
        if (days < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(days), "Use a nonnegative lookback, or null for server defaults.");
        }
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static JsonTypeInfo<T> Metadata<T>() =>
        (JsonTypeInfo<T>)TautulliJsonContext.Default.GetTypeInfo(typeof(T))!;

    private async Task<T> ReadAsync<T>(string command, JsonTypeInfo<T> metadata,
        KeyValuePair<string, string?>[] parameters, CancellationToken cancellationToken) where T : class
    {
        var path = HttpApiUri.WithQuery("api/v2", [new("cmd", command), new("out_type", "json"), .. parameters]);
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_baseAddress, path));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        try
        {
            var result = await _transport.SendAsync(request, TautulliJsonContext.Default.TautulliEnvelope,
                _bodyTimeout, cancellationToken).ConfigureAwait(false);
            if (!result.IsSuccessStatusCode)
            {
                throw new TautulliException(result.StatusCode, "Tautulli returned HTTP " +
                    ((int)result.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
            }

            var response = result.Value?.Response;
            if (response is null || !string.Equals(response.Result, "success", StringComparison.Ordinal))
            {
                // Never include provider messages, which may echo credentials or private query values.
                throw new TautulliException(result.StatusCode, $"Tautulli did not report success for '{command}'.")
                {
                    IsInvalidResponse = response is null || string.IsNullOrWhiteSpace(response.Result),
                };
            }

            if (response.Data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            {
                throw new TautulliException(result.StatusCode, $"Tautulli answered without data for '{command}'.")
                {
                    IsInvalidResponse = true,
                };
            }

            return response.Data.Deserialize(metadata)
                ?? throw new TautulliException(result.StatusCode, $"Tautulli answered empty data for '{command}'.")
                {
                    IsInvalidResponse = true,
                };
        }
        catch (JsonException error)
        {
            throw new TautulliException($"Tautulli returned invalid JSON for '{command}'.", error);
        }
    }
}
