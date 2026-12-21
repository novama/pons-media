namespace Pons.Sonarr;

/// <summary>Settings for adding a series to Sonarr.</summary>
public sealed record SonarrAddSeriesRequest
{
    /// <summary>Gets the positive external catalog ID.</summary>
    public required int TvdbId { get; init; }

    /// <summary>Gets the catalog title.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the positive quality profile ID.</summary>
    public required int QualityProfileId { get; init; }

    /// <summary>Gets the root folder on the provider server.</summary>
    public required string RootFolderPath { get; init; }

    /// <summary>Gets whether the provider should monitor the media.</summary>
    public bool Monitored { get; init; } = true;

    /// <summary>Gets the initial episode monitoring mode. The default is none.</summary>
    public string Monitor { get; init; } = "none";

    /// <summary>Gets whether to monitor new items: all or none.</summary>
    public string MonitorNewItems { get; init; } = "all";

    /// <summary>Gets the series type: standard, daily or anime.</summary>
    public string SeriesType { get; init; } = "standard";

    /// <summary>Gets whether to use season folders.</summary>
    public bool SeasonFolder { get; init; } = true;

    /// <summary>Gets the distinct positive tag IDs.</summary>
    public IReadOnlyList<int> Tags { get => field ?? []; init; } = [];

    /// <summary>Gets whether to explicitly start a search after adding the media.</summary>
    public bool SearchForMissingEpisodes { get; init; }
}
