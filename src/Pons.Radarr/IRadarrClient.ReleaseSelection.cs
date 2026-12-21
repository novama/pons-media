namespace Pons.Radarr;

public partial interface IRadarrClient
{
    /// <summary>Adds a movie and returns its verified identity.</summary>
    /// <remarks>Cancellation or transport failure after dispatch can leave the outcome uncertain.</remarks>
    /// <param name="request">The media settings. Automatic search is opt-in.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task<RadarrMovie> AddMovieAsync(RadarrAddMovieRequest request, CancellationToken cancellationToken = default) =>
        Task.FromException<RadarrMovie>(new NotSupportedException());

    /// <summary>Queries indexers for movie releases.</summary>
    /// <remarks>Queries live indexers. The standard pipeline gives the request a longer deadline and does not retry it.</remarks>
    /// <param name="movieId">The positive installed movie ID.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task<IReadOnlyList<RadarrRelease>> SearchReleasesAsync(int movieId, CancellationToken cancellationToken = default) =>
        Task.FromException<IReadOnlyList<RadarrRelease>>(new NotSupportedException());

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
    /// <param name="movieId">The positive installed movie ID.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task<IReadOnlyList<RadarrBlocklistItem>> GetMovieBlocklistAsync(int movieId, CancellationToken cancellationToken = default) =>
        Task.FromException<IReadOnlyList<RadarrBlocklistItem>>(new NotSupportedException());

    /// <summary>Removes one blocklist entry.</summary>
    /// <remarks>Cancellation or transport failure after dispatch can leave the outcome uncertain.</remarks>
    /// <param name="id">The positive blocklist entry ID.</param>
    /// <param name="cancellationToken">Cancels waiting for the request.</param>
    Task RemoveBlocklistItemAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException());
}
