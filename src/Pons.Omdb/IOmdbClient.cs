namespace Pons.Omdb;

/// <summary>Read-only title search and IMDb identity lookup through OMDb.</summary>
public interface IOmdbClient
{
    /// <summary>Reads one page of candidates without selecting a match.</summary>
    /// <param name="query">The title, optional year/type and page.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>A page; an explicit provider not-found result becomes an empty page.</returns>
    /// <exception cref="OmdbException">The API rejected the request or returned an invalid response.</exception>
    Task<OmdbSearchPage> SearchAsync(OmdbSearchQuery query, CancellationToken cancellationToken = default);

    /// <summary>Looks up a title by its IMDb title ID.</summary>
    /// <param name="imdbId">A lowercase tt prefix followed by at least seven ASCII digits.</param>
    /// <param name="query">Optional synopsis settings; null uses a short synopsis.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The matching title, or null for an explicit provider not-found result.</returns>
    /// <exception cref="OmdbException">The API rejected the request or returned an invalid response.</exception>
    Task<OmdbTitle?> GetByImdbIdAsync(string imdbId, OmdbDetailsQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Reads the provider's single title match; it is not proof of an unambiguous identity.</summary>
    /// <param name="query">The title and optional year, type and synopsis settings.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The selected title, or null for an explicit provider not-found result.</returns>
    /// <exception cref="OmdbException">The API rejected the request or returned an invalid response.</exception>
    Task<OmdbTitle?> GetByTitleAsync(OmdbTitleQuery query, CancellationToken cancellationToken = default);
}
