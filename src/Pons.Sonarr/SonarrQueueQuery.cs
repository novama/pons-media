namespace Pons.Sonarr;

/// <summary>Paging and filters for queue reads.</summary>
/// <remarks>Do not mutate supplied collections while a request or enumeration is running.</remarks>
public sealed record SonarrQueueQuery
{
    /// <summary>Gets the page number, starting at one.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the positive requested page size.</summary>
    public int PageSize { get; init; } = 50;

    /// <summary>Gets the server sort key; defaults to timeleft.</summary>
    public string SortKey { get; init; } = "timeleft";

    /// <summary>Gets whether sorting is descending rather than ascending.</summary>
    public bool SortDescending { get; init; }

    /// <summary>Gets the series identifiers; empty means no identifier filter.</summary>
    public IReadOnlyList<int> SeriesIds { get => field ?? []; init; } = [];

    /// <summary>Gets whether to include related series data.</summary>
    public bool? IncludeSeries { get; init; }

    /// <summary>Gets whether to include downloads without a matched series. Null uses the server default.</summary>
    public bool? IncludeUnknownSeriesItems { get; init; }

    /// <summary>Gets the server-defined queue statuses; empty means no status filter.</summary>
    public IReadOnlyList<string> Statuses { get => field ?? []; init; } = [];

    /// <summary>Gets the optional server-defined download protocol.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets whether to include episode data.</summary>
    public bool? IncludeEpisode { get; init; }
}
