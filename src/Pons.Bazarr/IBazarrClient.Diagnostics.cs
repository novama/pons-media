namespace Pons.Bazarr;

public partial interface IBazarrClient
{
    /// <summary>Reads a bounded selection of movie subtitle blacklist entries.</summary>
    /// <param name="query">Offset and positive length; null uses start 0 and length 50.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The selected data array. The endpoint supplies no total count.</returns>
    Task<IReadOnlyList<BazarrMovieBlacklistItem>> GetMovieBlacklistAsync(BazarrPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads a bounded selection of episode subtitle blacklist entries.</summary>
    /// <param name="query">Offset and positive length; null uses start 0 and length 50.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The selected data array, without invented episode ids or total counts.</returns>
    Task<IReadOnlyList<BazarrEpisodeBlacklistItem>> GetEpisodeBlacklistAsync(BazarrPageQuery? query = null, CancellationToken cancellationToken = default);
}
