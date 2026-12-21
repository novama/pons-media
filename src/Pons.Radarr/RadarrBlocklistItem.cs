namespace Pons.Radarr;

/// <summary>An individual blocklist entry reported by Radarr.</summary>
public sealed record RadarrBlocklistItem
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the MovieId value reported by Radarr.</summary>
    public int MovieId { get; init; }

    /// <summary>Gets the SourceTitle value reported by Radarr.</summary>
    public string? SourceTitle { get; init; }

    /// <summary>Gets the Protocol value reported by Radarr.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets the Indexer value reported by Radarr.</summary>
    public string? Indexer { get; init; }

    /// <summary>Gets the Message value reported by Radarr.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the Date value reported by Radarr.</summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>Gets the Quality value reported by Radarr.</summary>
    public RadarrQualityInfo? Quality { get; init; }
}
