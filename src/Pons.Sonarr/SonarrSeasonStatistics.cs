namespace Pons.Sonarr;

/// <summary>Episode and file statistics for a Sonarr season.</summary>
public sealed record SonarrSeasonStatistics
{
    /// <summary>Gets the number of episodes with a file.</summary>
    public int EpisodeFileCount { get; init; }

    /// <summary>Gets the number of episodes with files or monitored episodes that have aired.</summary>
    public int EpisodeCount { get; init; }

    /// <summary>Gets the total number of episodes.</summary>
    public int TotalEpisodeCount { get; init; }

    /// <summary>Gets the file size in bytes.</summary>
    public long SizeOnDisk { get; init; }

    /// <summary>Gets the percentage of counted episodes with a file.</summary>
    public decimal PercentOfEpisodes { get; init; }

    /// <summary>Gets the next monitored episode's air time, when supplied.</summary>
    public DateTimeOffset? NextAiring { get; init; }

    /// <summary>Gets the previous monitored episode's air time, when supplied.</summary>
    public DateTimeOffset? PreviousAiring { get; init; }
}
