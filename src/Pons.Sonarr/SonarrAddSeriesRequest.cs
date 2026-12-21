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

    /// <summary>Gets whether to request series-level monitoring. The default is <see langword="true"/>.</summary>
    /// <remarks>
    /// Sonarr adds the series as unmonitored when <see cref="Monitor"/> is <c>none</c>, even if this
    /// property is <see langword="true"/>. To add a monitored series, use <see langword="true"/>
    /// with a mode such as <c>future</c>.
    /// </remarks>
    public bool Monitored { get; init; } = true;

    /// <summary>Gets the initial episode monitoring mode. The default is <c>none</c>.</summary>
    /// <remarks>
    /// The <c>none</c> mode also makes the series unmonitored. Choose a mode such as <c>future</c>
    /// with <see cref="Monitored"/> set to <see langword="true"/> to add a monitored series.
    /// </remarks>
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
