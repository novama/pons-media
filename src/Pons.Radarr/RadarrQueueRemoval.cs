namespace Pons.Radarr;

/// <summary>Explicit actions to take when removing a queue entry.</summary>
public sealed record RadarrQueueRemoval
{
    /// <summary>Gets the action to take in the download client.</summary>
    public required RadarrQueueDownloadAction Download { get; init; }

    /// <summary>Gets whether to blocklist the release. A failed tracked download can trigger a new search.</summary>
    public bool Blocklist { get; init; }

    /// <summary>Gets whether to suppress a replacement search when blocklisting a tracked download.</summary>
    public bool SkipRedownload { get; init; }
}
