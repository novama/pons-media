using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Pons.Http;
using Pons.Internal;
using Pons.Plex.Serialization;

namespace Pons.Plex;

/// <summary>
///     Client for the Plex Media Server API: server identity, library sections, section scans, items, metadata
///     refreshes and search.
/// </summary>
/// <remarks>
///     Every request carries the token and the client identification headers and asks for JSON. An item that does not
///     exist is <see langword="null" />; any other error throws <see cref="PlexException" />, never with the token.
///     Retries belong to the <see cref="HttpClient" /> pipeline, as <c>AddPlex</c> sets them up.
///     Response bodies have a separate deadline set by <see cref="PlexOptions.ResponseBodyTimeout" />.
///     A body deadline or caller cancellation throws <see cref="OperationCanceledException" />; partially read
///     bodies are not retried.
/// </remarks>
public sealed partial class PlexClient : IPlexClient
{
    /// <summary>The name of the <see cref="HttpClient" /> this client uses, to configure its resilience pipeline.</summary>
    public const string HttpClientName = "Pons.Plex";

    private readonly PlexOptions _options;
    private readonly HttpClient _httpClient;

    /// <summary>Creates a client without an application logger. Operation tracing remains available.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">The client settings.</param>
    public PlexClient(HttpClient httpClient, IOptions<PlexOptions> options)
        : this(httpClient, options, NullLogger<PlexClient>.Instance)
    {
    }

    /// <summary>Creates a client with an application-provided logger.</summary>
    /// <param name="httpClient">The caller-owned HTTP pipeline.</param>
    /// <param name="options">The client settings.</param>
    /// <param name="logger">Receives safe Debug operation-completion events.</param>
    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public PlexClient(HttpClient httpClient, IOptions<PlexOptions> options, ILogger<PlexClient> logger)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);
        _httpClient = httpClient;
        _options = options.Value;
        _diagnostics = new ClientOperationDiagnostics<PlexClient>(logger);
    }

    /// <summary>Gets the identity of the server: its unique id and version. Also a quick check of the connection.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The identity.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    private async Task<PlexIdentity> CoreGetIdentityAsync(CancellationToken cancellationToken = default) =>
        await SendAsync(HttpMethod.Get, "identity", PlexJsonContext.Default.PlexEnvelopePlexIdentity, false, cancellationToken)
            .ConfigureAwait(false) is { MediaContainer: { } identity }
            ? identity
            : throw new PlexException("Plex answered 'identity' without a MediaContainer.");

    /// <summary>Gets the setup of the server: name, version, platform, sign-in state.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The setup.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    private async Task<PlexServerInfo> CoreGetServerInfoAsync(CancellationToken cancellationToken = default) =>
        await SendAsync(HttpMethod.Get, "", PlexJsonContext.Default.PlexEnvelopePlexServerInfo, false, cancellationToken)
            .ConfigureAwait(false) is { MediaContainer: { } info }
            ? info
            : throw new PlexException("Plex answered '/' without a MediaContainer.");

    /// <summary>Gets the library sections with their folders.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The sections.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    private async Task<IReadOnlyList<PlexLibrarySection>> CoreGetLibrarySectionsAsync(
        CancellationToken cancellationToken = default) =>
        (await SendAsync(HttpMethod.Get, "library/sections/all", PlexJsonContext.Default.PlexEnvelopePlexSectionsContainer,
            false, cancellationToken).ConfigureAwait(false))?.MediaContainer?.Directory ?? [];

    /// <summary>
    ///     Starts a scan of a library section for new, changed or removed files: of the whole section, or only of one
    ///     folder of it. The scan runs on the server after this call returns.
    /// </summary>
    /// <param name="sectionId">The <see cref="PlexLibrarySection.Id" />.</param>
    /// <param name="path">
    ///     A folder of the section, as the server sees it, to scan only that folder (much faster in a large
    ///     library); <see langword="null" /> scans the whole section.
    /// </param>
    /// <param name="force">Whether to refresh the metadata of every item even when its files did not change.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the server accepted the scan.</returns>
    /// <exception cref="PlexException">The server refused it, such as for an unknown section (404).</exception>
    private async Task CoreRefreshSectionAsync(int sectionId, string? path = null, bool force = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sectionId);
        var target = Path($"library/sections/{Number(sectionId)}/refresh", ("force", force ? "1" : null),
            ("path", string.IsNullOrWhiteSpace(path) ? null : path));
        await SendAsync<PlexEnvelope<PlexIdentity>>(HttpMethod.Post, target, null, true, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels the scan of a library section.</summary>
    /// <param name="sectionId">The <see cref="PlexLibrarySection.Id" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the server accepted the cancellation.</returns>
    /// <exception cref="PlexException">The server refused it.</exception>
    private async Task CoreCancelSectionRefreshAsync(int sectionId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sectionId);
        await SendAsync<PlexEnvelope<PlexIdentity>>(HttpMethod.Delete, $"library/sections/{Number(sectionId)}/refresh",
            null, false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the items of a library section, one page at a time.</summary>
    /// <param name="sectionId">The <see cref="PlexLibrarySection.Id" />.</param>
    /// <param name="start">The index of the first item, from 0.</param>
    /// <param name="size">The number of items to get.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The page; empty when the section does not exist.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    private async Task<PlexPage<PlexMetadata>> CoreGetSectionItemsAsync(int sectionId, int start = 0, int size = 50,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sectionId);
        return await GetItemsPageAsync($"library/sections/{Number(sectionId)}/all", start, size, false, null,
            cancellationToken).ConfigureAwait(false);
    }

    private Task<PlexPage<PlexMetadata>> CoreQuerySectionItemsAsync(int sectionId, PlexSectionItemsQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sectionId);
        ArgumentNullException.ThrowIfNull(query);
        if (query.Type is { } type && !Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(query), "The metadata type must be Movie, Show, Season or Episode.");
        }
        return GetItemsPageAsync($"library/sections/{Number(sectionId)}/all", query.Start, query.Size,
            query.IncludeGuids, query.Type, cancellationToken);
    }

    private Task<PlexPage<PlexMetadata>> CoreGetChildrenAsync(string ratingKey, PlexItemsQuery? query,
        CancellationToken cancellationToken) => GetItemItemsAsync(ratingKey, "children", query, cancellationToken);

    private Task<PlexPage<PlexMetadata>> CoreGetAllLeavesAsync(string ratingKey, PlexItemsQuery? query,
        CancellationToken cancellationToken) => GetItemItemsAsync(ratingKey, "allLeaves", query, cancellationToken);

    private Task<PlexPage<PlexMetadata>> GetItemItemsAsync(string ratingKey, string suffix, PlexItemsQuery? query,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ratingKey);
        query ??= new PlexItemsQuery();
        return GetItemsPageAsync($"library/metadata/{Uri.EscapeDataString(ratingKey)}/{suffix}", query.Start,
            query.Size, query.IncludeGuids, null, cancellationToken);
    }

    private async Task<PlexPage<PlexMetadata>> GetItemsPageAsync(string path, int start, int size,
        bool includeGuids, PlexMetadataType? type, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        var container = (await SendAsync(HttpMethod.Get,
                Path(path, ("X-Plex-Container-Start", Number(start)), ("X-Plex-Container-Size", Number(size)),
                    ("includeGuids", includeGuids ? "1" : null), ("type", Number((int?)type))),
                PlexJsonContext.Default.PlexEnvelopePlexMetadataContainer, false, cancellationToken).ConfigureAwait(false))
            ?.MediaContainer;
        var items = container?.Metadata ?? [];
        return new PlexPage<PlexMetadata>
        {
            Offset = container?.Offset ?? start,
            TotalSize = container?.TotalSize ?? items.Count,
            Items = items,
        };
    }

    /// <summary>Gets an item with its details, external ids, people and files.</summary>
    /// <param name="ratingKey">The <see cref="PlexMetadata.RatingKey" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The item, or <see langword="null" /> when it does not exist.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    private async Task<PlexMetadata?> CoreGetMetadataAsync(string ratingKey, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ratingKey);
        var container = (await SendAsync(HttpMethod.Get, $"library/metadata/{Uri.EscapeDataString(ratingKey)}",
            PlexJsonContext.Default.PlexEnvelopePlexMetadataContainer, false, cancellationToken).ConfigureAwait(false))
            ?.MediaContainer;
        return container?.Metadata is { Count: > 0 } items ? items[0] : null;
    }

    /// <summary>Asks the server to refresh the metadata of an item from its agent. It runs after this call returns.</summary>
    /// <param name="ratingKey">The <see cref="PlexMetadata.RatingKey" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the server accepted the refresh.</returns>
    /// <exception cref="PlexException">The server refused it, such as for an unknown item (404).</exception>
    private async Task CoreRefreshMetadataAsync(string ratingKey, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ratingKey);
        await SendAsync<PlexEnvelope<PlexIdentity>>(HttpMethod.Put,
            $"library/metadata/{Uri.EscapeDataString(ratingKey)}/refresh", null, false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Searches every library section, or one, and groups the results by kind (movies, shows, episodes...).</summary>
    /// <param name="query">The text to search.</param>
    /// <param name="sectionId">A section to search in; every section when <see langword="null" />.</param>
    /// <param name="limit">The most items per kind.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The hubs, best results first; empty when nothing matches.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    private async Task<IReadOnlyList<PlexHub>> CoreSearchAsync(string query, int? sectionId = null, int? limit = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        return (await SendAsync(HttpMethod.Get,
                Path("hubs/search", ("query", query), ("sectionId", Number(sectionId)), ("limit", Number(limit))),
                PlexJsonContext.Default.PlexEnvelopePlexHubsContainer, false, cancellationToken).ConfigureAwait(false))
            ?.MediaContainer?.Hub ?? [];
    }

    private static string Path(string path, params (string Name, string? Value)[] query)
    {
        var builder = new StringBuilder(path);
        var separator = '?';
        foreach (var (name, value) in query)
        {
            if (value is null)
            {
                continue;
            }

            builder.Append(separator).Append(name).Append('=').Append(Uri.EscapeDataString(value));
            separator = '&';
        }

        return builder.ToString();
    }

    private async Task<T?> SendAsync<T>(HttpMethod method, string path, JsonTypeInfo<T>? typeInfo,
        bool getWhenNotAllowed, CancellationToken cancellationToken)
        where T : class
    {
        var endpoint = "/" + path.Split('?')[0];
        using var response = await SendRawAsync(method, path, method != HttpMethod.Get, cancellationToken)
            .ConfigureAwait(false);
        var answer = response;
        HttpResponseMessage? retried = null;
        try
        {
            if (getWhenNotAllowed && response.StatusCode == HttpStatusCode.MethodNotAllowed)
            {
                // Servers older than the published API document take GET for this call.
                retried = await SendRawAsync(HttpMethod.Get, path, true, cancellationToken).ConfigureAwait(false);
                answer = retried;
            }

            if (answer.StatusCode == HttpStatusCode.NotFound && method == HttpMethod.Get)
            {
                return null;
            }

            if (!answer.IsSuccessStatusCode)
            {
                var reason = answer.StatusCode == HttpStatusCode.Unauthorized
                    ? "the token was refused"
                    : answer.ReasonPhrase ?? "no message";
                throw new PlexException(answer.StatusCode,
                    $"Plex answered {(int)answer.StatusCode} for '{method} {endpoint}': {reason}.");
            }

            if (typeInfo is null || answer.Content.Headers.ContentLength == 0)
            {
                return null;
            }

            try
            {
                return await HttpResponseReader.ReadJsonAsync(answer, typeInfo, _options.ResponseBodyTimeout,
                    cancellationToken).ConfigureAwait(false);
            }
            catch (JsonException e)
            {
                throw new PlexException($"Plex answered a body that is not valid JSON for '{endpoint}'.", e);
            }
        }
        finally
        {
            retried?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string path, bool mutatesState,
        CancellationToken cancellationToken)
    {
        var baseAddress = _options.BaseAddress ?? throw new InvalidOperationException("PlexOptions.BaseAddress is not set.");
        baseAddress = HttpApiUri.WithTrailingSlash(baseAddress);

        using var request = new HttpRequestMessage(method, new Uri(baseAddress, path));
        if (mutatesState)
        {
            request.Options.Set(PlexRequestOptions.MutatesState, true);
        }
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Add("X-Plex-Token", _options.Token);
        request.Headers.Add("X-Plex-Client-Identifier", _options.ClientIdentifier);
        request.Headers.Add("X-Plex-Product", _options.Product);
        if (!string.IsNullOrWhiteSpace(_options.Version))
        {
            request.Headers.Add("X-Plex-Version", _options.Version);
        }

        return await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
    }

    private static string? Number(int? value) => value?.ToString(CultureInfo.InvariantCulture);
}
