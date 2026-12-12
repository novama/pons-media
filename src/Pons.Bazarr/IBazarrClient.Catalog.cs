namespace Pons.Bazarr;

public partial interface IBazarrClient
{
    /// <summary>Reads daily subtitle-history statistics without searching for or downloading subtitles.</summary>
    /// <param name="query">Optional server filters.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server-local daily counts, from a bare response object.</returns>
    Task<BazarrHistoryStatistics> GetHistoryStatisticsAsync(BazarrHistoryStatisticsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads the language catalog or the languages present in history.</summary>
    /// <param name="history">True selects history languages; null uses the server default.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The bare language array.</returns>
    Task<IReadOnlyList<BazarrLanguage>> GetLanguagesAsync(bool? history = null, CancellationToken cancellationToken = default);

    /// <summary>Reads the distinct movie tag labels.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The tags inside the server data envelope.</returns>
    Task<IReadOnlyList<BazarrTag>> GetMovieTagsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads the distinct series tag labels.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The tags inside the server data envelope.</returns>
    Task<IReadOnlyList<BazarrTag>> GetSeriesTagsAsync(CancellationToken cancellationToken = default);
}
