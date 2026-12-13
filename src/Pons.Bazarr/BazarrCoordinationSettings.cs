namespace Pons.Bazarr;

/// <summary>A whitelist of nonsecret library coordination flags from system settings.</summary>
/// <remarks>Missing/null flags remain unknown. No raw settings, credentials or extension data are retained.</remarks>
public sealed record BazarrCoordinationSettings
{
    /// <summary>Gets whether Radarr integration is enabled, when supplied.</summary>
    public bool? UseRadarr { get; init; }

    /// <summary>Gets whether Sonarr integration is enabled, when supplied.</summary>
    public bool? UseSonarr { get; init; }

    /// <summary>Gets the Radarr Download Only Monitored flag, when supplied.</summary>
    public bool? DownloadOnlyMonitoredMovies { get; init; }

    /// <summary>Gets the Sonarr Download Only Monitored flag, when supplied.</summary>
    public bool? DownloadOnlyMonitoredEpisodes { get; init; }

    /// <summary>Gets whether movie synchronization is limited to monitored movies, when supplied.</summary>
    public bool? SyncOnlyMonitoredMovies { get; init; }

    /// <summary>Gets whether series synchronization is limited to monitored series, when supplied.</summary>
    public bool? SyncOnlyMonitoredSeries { get; init; }

    /// <summary>Gets whether episode synchronization is limited to monitored episodes, when supplied.</summary>
    public bool? SyncOnlyMonitoredEpisodes { get; init; }
}
