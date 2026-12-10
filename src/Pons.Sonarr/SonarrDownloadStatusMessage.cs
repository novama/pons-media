namespace Pons.Sonarr;

/// <summary>DownloadStatusMessage data reported by Sonarr.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record SonarrDownloadStatusMessage
{
    /// <summary>Gets the diagnostic title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the diagnostic messages.</summary>
    public IReadOnlyList<string> Messages { get => field ?? []; init; } = [];
}
