namespace Pons.Tmdb;

public partial interface ITmdbClient
{
    /// <summary>Reads /list/{list_id}/item_status using the documented v3 contract.</summary>
    /// <param name="listId">The list id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbListItemStatusResponse> GetListItemStatusAsync(int listId, TmdbListItemStatusQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /list/{list_id} using the documented v3 contract.</summary>
    /// <param name="listId">The list id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbListResponse> GetListAsync(int listId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);
}
