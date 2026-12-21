namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Adds a series and returns its verified identity.</summary>
    /// <remarks>Cancellation or transport failure after dispatch can leave the outcome uncertain.</remarks>
    /// <param name="request">The media settings. Automatic search is opt-in.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task<SonarrSeries> AddSeriesAsync(SonarrAddSeriesRequest request, CancellationToken cancellationToken = default) =>
        Task.FromException<SonarrSeries>(new NotSupportedException());

    /// <summary>Queries indexers for episode releases.</summary>
    /// <remarks>Queries live indexers. The standard pipeline gives the request a longer deadline and does not retry it.</remarks>
    /// <param name="episodeId">The positive installed episode ID.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task<IReadOnlyList<SonarrRelease>> SearchEpisodeReleasesAsync(int episodeId, CancellationToken cancellationToken = default) =>
        Task.FromException<IReadOnlyList<SonarrRelease>>(new NotSupportedException());

    /// <summary>Queries indexers for season releases.</summary>
    /// <remarks>Queries live indexers. The standard pipeline gives the request a longer deadline and does not retry it.</remarks>
    /// <param name="seriesId">The positive installed series ID.</param>
    /// <param name="seasonNumber">The season number. Zero selects specials.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task<IReadOnlyList<SonarrRelease>> SearchSeasonReleasesAsync(int seriesId, int seasonNumber, CancellationToken cancellationToken = default) =>
        Task.FromException<IReadOnlyList<SonarrRelease>>(new NotSupportedException());

    /// <summary>Submits an explicit download from the provider's recent search cache.</summary>
    /// <remarks>Success acknowledges the submission. A missing or unusable cached release can return HTTP 404.</remarks>
    /// <remarks>Cancellation or transport failure after dispatch can leave the outcome uncertain.</remarks>
    /// <param name="guid">The opaque release identifier. Treat it as sensitive.</param>
    /// <param name="indexerId">The positive indexer ID.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1720:Identifier contains type name",
        Justification = "Guid is the provider's opaque release identifier.")]
    Task GrabReleaseAsync(string guid, int indexerId, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException());

    /// <summary>Reads blocklist entries.</summary>
    /// <param name="query">The paging and series filters.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task<SonarrPage<SonarrBlocklistItem>> GetBlocklistPageAsync(SonarrBlocklistQuery query, CancellationToken cancellationToken = default) =>
        Task.FromException<SonarrPage<SonarrBlocklistItem>>(new NotSupportedException());

    /// <summary>Removes one blocklist entry.</summary>
    /// <remarks>Cancellation or transport failure after dispatch can leave the outcome uncertain.</remarks>
    /// <param name="id">The positive blocklist entry ID.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task RemoveBlocklistItemAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException());
}
