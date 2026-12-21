using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Pons.Http;
using Pons.Radarr.Serialization;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    public Task<RadarrMovie> AddMovieAsync(RadarrAddMovieRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(AddMovieAsync), (Client: this, request, cancellationToken),
            static args => args.Client.CoreAddMovieAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrRelease>> SearchReleasesAsync(int movieId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchReleasesAsync), (Client: this, movieId, cancellationToken),
            static args => args.Client.CoreSearchReleasesAsync(args.movieId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task GrabReleaseAsync(string guid, int indexerId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GrabReleaseAsync), (Client: this, guid, indexerId, cancellationToken),
            static args => args.Client.CoreGrabReleaseAsync(args.guid, args.indexerId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrBlocklistItem>> GetMovieBlocklistAsync(int movieId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieBlocklistAsync), (Client: this, movieId, cancellationToken),
            static args => args.Client.CoreGetMovieBlocklistAsync(args.movieId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task RemoveBlocklistItemAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RemoveBlocklistItemAsync), (Client: this, id, cancellationToken),
            static args => args.Client.CoreRemoveBlocklistItemAsync(args.id, args.cancellationToken), cancellationToken);

    private async Task<RadarrMovie> CoreAddMovieAsync(RadarrAddMovieRequest request, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.TmdbId, nameof(request));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.QualityProfileId, nameof(request));
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Title, nameof(request));
        ArgumentException.ThrowIfNullOrWhiteSpace(request.RootFolderPath, nameof(request));
        if (request.MinimumAvailability is not ("announced" or "inCinemas" or "released"))
        {
            throw new ArgumentException("Unsupported minimum availability.", nameof(request));
        }
        var tags = request.Tags.ToArray();
        if (tags.Any(tag => tag <= 0) || tags.Distinct().Count() != tags.Length)
        {
            throw new ArgumentException("Tags must contain distinct positive IDs.", nameof(request));
        }

        var body = new RadarrAddMoviePayload(request.TmdbId, request.Title, request.QualityProfileId,
            request.RootFolderPath, request.Monitored, request.MinimumAvailability, tags,
            new(request.SearchForMovie));
        var result = await SendMutationAsync(HttpMethod.Post, "movie", body, Metadata<RadarrAddMoviePayload>(),
            Metadata<RadarrMovie>(), token, isMediaAddition: true).ConfigureAwait(false);
        if (result.Id <= 0 || result.TmdbId != request.TmdbId)
        {
            throw new RadarrException("Radarr did not confirm the added movie identity; its outcome is unconfirmed.");
        }
        return result;
    }

    private Task<IReadOnlyList<RadarrRelease>> CoreSearchReleasesAsync(int movieId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        return ReadInteractiveReleasesAsync(HttpApiUri.WithQuery("release", [new("movieId", Number(movieId))]), token);
    }

    private Task<IReadOnlyList<RadarrBlocklistItem>> CoreGetMovieBlocklistAsync(int movieId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        return RequiredAsync(HttpApiUri.WithQuery("blocklist/movie", [new("movieId", Number(movieId))]),
            Metadata<IReadOnlyList<RadarrBlocklistItem>>(), token);
    }

    private async Task<IReadOnlyList<RadarrRelease>> ReadInteractiveReleasesAsync(string endpoint, CancellationToken token) =>
        await GetAsync(endpoint, Metadata<IReadOnlyList<RadarrRelease>>(), false, token, interactiveReleaseSearch: true)
            .ConfigureAwait(false) ?? throw new RadarrException("Radarr returned an empty release response.");

    private async Task CoreGrabReleaseAsync(string guid, int indexerId, CancellationToken token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(guid);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(indexerId);
        using var content = JsonContent.Create(new RadarrGrabReleasePayload(guid, indexerId), Metadata<RadarrGrabReleasePayload>());
        await SendStatusOnlyAsync(HttpMethod.Post, "release", content, token).ConfigureAwait(false);
    }

    private Task CoreRemoveBlocklistItemAsync(int id, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return SendStatusOnlyAsync(HttpMethod.Delete, $"blocklist/{Number(id)}", null, token);
    }

    private async Task SendStatusOnlyAsync(HttpMethod method, string endpoint, HttpContent? content, CancellationToken token)
    {
        using var request = new HttpRequestMessage(method, new Uri(_baseAddress, "api/v3/" + endpoint))
        {
            Content = content,
        };
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new RadarrException(response.StatusCode, "Radarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
    }
}
