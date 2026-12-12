namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Reads episodes using one explicit selector and optional related-resource includes.</summary>
    /// <param name="query">Series with optional season, episode IDs, or an episode-file ID. Selectors cannot be combined.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>An unpaginated episode array; unmatched selectors can return an empty array.</returns>
    Task<IReadOnlyList<SonarrEpisode>> QueryEpisodesAsync(SonarrEpisodeQuery query, CancellationToken cancellationToken = default);
}
