using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    /// <summary>Reads /list/{list_id}/item_status using the documented v3 contract.</summary>
    /// <param name="listId">The list id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbListItemStatusResponse> CoreGetListItemStatusAsync(int listId, TmdbListItemStatusQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(listId);
        var parameters = (query ?? new TmdbListItemStatusQuery()).ToParameters(_options.Language);
        var path = $"list/{listId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/item_status";

        return GetV3Async(path, "/list/{list_id}/item_status", parameters,
                    TmdbJsonContext.Default.TmdbListItemStatusResponse, cancellationToken);
    }

    /// <summary>Reads /list/{list_id} using the documented v3 contract.</summary>
    /// <param name="listId">The list id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbListResponse> CoreGetListAsync(int listId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(listId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"list/{listId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/list/{list_id}", parameters,
                    TmdbJsonContext.Default.TmdbListResponse, cancellationToken);
    }
}
