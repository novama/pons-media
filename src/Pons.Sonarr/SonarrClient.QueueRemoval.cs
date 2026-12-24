using Pons.Http;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    public Task RemoveQueueItemAsync(int id, SonarrQueueRemoval removal, CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RemoveQueueItemAsync), (Client: this, id, removal, cancellationToken),
            static args => args.Client.CoreRemoveQueueItemAsync(args.id, args.removal, args.cancellationToken), cancellationToken);

    private Task CoreRemoveQueueItemAsync(int id, SonarrQueueRemoval removal, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(removal);
        if (!Enum.IsDefined(removal.Download))
        {
            throw new ArgumentException("Select an explicit download action.", nameof(removal));
        }
        if (removal.SkipRedownload && !removal.Blocklist)
        {
            throw new ArgumentException("Skipping redownload requires blocklisting.", nameof(removal));
        }

        var endpoint = HttpApiUri.WithQuery($"queue/{Number(id)}",
            [
                new("removeFromClient", Flag(removal.Download == SonarrQueueDownloadAction.RemoveWithData)),
                new("blocklist", Flag(removal.Blocklist)),
                new("skipRedownload", Flag(removal.SkipRedownload)),
                new("changeCategory", Flag(removal.Download == SonarrQueueDownloadAction.ChangeCategory)),
            ]);
        return SendStatusOnlyAsync(HttpMethod.Delete, endpoint, null, token);
    }
}
