namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Removes one queue entry using the explicit download action.</summary>
    /// <remarks>A tracked season pack is removed as a whole. Check other entries with the same DownloadId.
    /// Success acknowledges the response status. After an uncertain outcome, read the queue before retrying.</remarks>
    Task RemoveQueueItemAsync(int id, SonarrQueueRemoval removal, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException("This client does not support queue removal."));
}
