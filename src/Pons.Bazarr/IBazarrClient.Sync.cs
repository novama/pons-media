namespace Pons.Bazarr;

public partial interface IBazarrClient
{
    /// <summary>Asks Bazarr to synchronize one movie from Radarr.</summary>
    /// <remarks>Read the movie again to confirm the result.</remarks>
    Task SyncMovieAsync(int radarrId, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException("This client does not support movie synchronization."));

    /// <summary>Asks Bazarr to synchronize a series and its episodes from Sonarr.</summary>
    /// <remarks>Episode synchronization can queue subtitle downloads. Read the episodes again to confirm the result.</remarks>
    Task SyncSeriesAsync(int sonarrSeriesId, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException("This client does not support series synchronization."));
}
