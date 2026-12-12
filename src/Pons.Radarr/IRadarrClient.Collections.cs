namespace Pons.Radarr;

public partial interface IRadarrClient
{
    /// <summary>Reads collections known to the server, optionally selected by TMDb collection ID.</summary>
    /// <param name="tmdbId">An optional positive TMDb collection identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>An unpaginated collection array; an unmatched TMDb ID produces an empty array.</returns>
    Task<IReadOnlyList<RadarrCollectionDetails>> GetCollectionsAsync(int? tmdbId = null, CancellationToken cancellationToken = default);

    /// <summary>Reads a collection by its Radarr collection identifier.</summary>
    /// <param name="id">A positive Radarr collection identifier, distinct from a TMDb identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The collection, or null for HTTP 404.</returns>
    Task<RadarrCollectionDetails?> GetCollectionAsync(int id, CancellationToken cancellationToken = default);
}
