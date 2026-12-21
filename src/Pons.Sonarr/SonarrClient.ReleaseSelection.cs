using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Pons.Http;
using Pons.Sonarr.Serialization;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    public Task<SonarrSeries> AddSeriesAsync(SonarrAddSeriesRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(AddSeriesAsync), (Client: this, request, cancellationToken),
            static args => args.Client.CoreAddSeriesAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrRelease>> SearchEpisodeReleasesAsync(int episodeId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchEpisodeReleasesAsync), (Client: this, episodeId, cancellationToken),
            static args => args.Client.CoreSearchEpisodeReleasesAsync(args.episodeId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrRelease>> SearchSeasonReleasesAsync(int seriesId, int seasonNumber,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchSeasonReleasesAsync), (Client: this, seriesId, seasonNumber, cancellationToken),
            static args => args.Client.CoreSearchSeasonReleasesAsync(args.seriesId, args.seasonNumber, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task GrabReleaseAsync(string guid, int indexerId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GrabReleaseAsync), (Client: this, guid, indexerId, cancellationToken),
            static args => args.Client.CoreGrabReleaseAsync(args.guid, args.indexerId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrPage<SonarrBlocklistItem>> GetBlocklistPageAsync(SonarrBlocklistQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetBlocklistPageAsync), (Client: this, query, cancellationToken),
            static args => args.Client.CoreGetBlocklistPageAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task RemoveBlocklistItemAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RemoveBlocklistItemAsync), (Client: this, id, cancellationToken),
            static args => args.Client.CoreRemoveBlocklistItemAsync(args.id, args.cancellationToken), cancellationToken);

    private async Task<SonarrSeries> CoreAddSeriesAsync(SonarrAddSeriesRequest request, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.TvdbId, nameof(request));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.QualityProfileId, nameof(request));
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Title, nameof(request));
        ArgumentException.ThrowIfNullOrWhiteSpace(request.RootFolderPath, nameof(request));
        if (request.Monitor is not ("all" or "future" or "missing" or "existing" or "firstSeason" or "lastSeason"
            or "latestSeason" or "pilot" or "recent" or "monitorSpecials" or "unmonitorSpecials" or "none") ||
            request.MonitorNewItems is not ("all" or "none") ||
            request.SeriesType is not ("standard" or "daily" or "anime"))
        {
            throw new ArgumentException("Unsupported monitoring or series type.", nameof(request));
        }
        var tags = request.Tags.ToArray();
        if (tags.Any(tag => tag <= 0) || tags.Distinct().Count() != tags.Length)
        {
            throw new ArgumentException("Tags must contain distinct positive IDs.", nameof(request));
        }

        var body = new SonarrAddSeriesPayload(request.TvdbId, request.Title, request.QualityProfileId,
            request.RootFolderPath, request.Monitored, request.MonitorNewItems, request.SeriesType, request.SeasonFolder,
            tags, new(request.Monitor, request.SearchForMissingEpisodes));
        var result = await SendMutationAsync(HttpMethod.Post, "series", body, Metadata<SonarrAddSeriesPayload>(),
            Metadata<SonarrSeries>(), token, isMediaAddition: true).ConfigureAwait(false);
        if (result.Id <= 0 || result.TvdbId != request.TvdbId)
        {
            throw new SonarrException("Sonarr did not confirm the added series identity; its outcome is unconfirmed.");
        }
        return result;
    }

    private Task<IReadOnlyList<SonarrRelease>> CoreSearchEpisodeReleasesAsync(int episodeId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(episodeId);
        return ReadInteractiveReleasesAsync(HttpApiUri.WithQuery("release", [new("episodeId", Number(episodeId))]), token);
    }

    private Task<IReadOnlyList<SonarrRelease>> CoreSearchSeasonReleasesAsync(int seriesId, int seasonNumber,
        CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        return ReadInteractiveReleasesAsync(HttpApiUri.WithQuery("release",
            [new("seriesId", Number(seriesId)), new("seasonNumber", Number(seasonNumber))]), token);
    }

    private Task<SonarrPage<SonarrBlocklistItem>> CoreGetBlocklistPageAsync(SonarrBlocklistQuery query,
        CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(query);
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        AddIds(values, "seriesIds", query.SeriesIds, nameof(query));
        return RequiredAsync(HttpApiUri.WithQuery("blocklist", [.. values]),
            Metadata<SonarrPage<SonarrBlocklistItem>>(), token);
    }

    private async Task<IReadOnlyList<SonarrRelease>> ReadInteractiveReleasesAsync(string endpoint, CancellationToken token) =>
        await GetAsync(endpoint, Metadata<IReadOnlyList<SonarrRelease>>(), false, token, interactiveReleaseSearch: true)
            .ConfigureAwait(false) ?? throw new SonarrException("Sonarr returned an empty release response.");

    private async Task CoreGrabReleaseAsync(string guid, int indexerId, CancellationToken token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(guid);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(indexerId);
        using var content = JsonContent.Create(new SonarrGrabReleasePayload(guid, indexerId), Metadata<SonarrGrabReleasePayload>());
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
            throw new SonarrException(response.StatusCode, "Sonarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
    }
}
