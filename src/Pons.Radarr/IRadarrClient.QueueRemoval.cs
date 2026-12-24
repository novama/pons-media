namespace Pons.Radarr;

public partial interface IRadarrClient
{
    /// <summary>Removes one queue entry using the explicit download action.</summary>
    /// <remarks>RemoveWithData deletes the download and its data from the download client.
    /// Success acknowledges the response status. After an uncertain outcome, read the queue before retrying.</remarks>
    Task RemoveQueueItemAsync(int id, RadarrQueueRemoval removal, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException("This client does not support queue removal."));
}
