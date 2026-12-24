namespace Pons.Sonarr;

/// <summary>Episode and file statistics for a Sonarr series.</summary>
public sealed record SonarrSeriesStatistics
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

    /// <summary>Gets the number of seasons excluding specials.</summary>
    public int SeasonCount { get; init; }
}
