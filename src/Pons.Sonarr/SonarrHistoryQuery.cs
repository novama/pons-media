namespace Pons.Sonarr;

/// <summary>Paging and filters for history reads.</summary>
/// <remarks>Do not mutate supplied collections while a request or enumeration is running.</remarks>
public sealed record SonarrHistoryQuery
{
    /// <summary>Gets the page number, starting at one.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the positive requested page size.</summary>
    public int PageSize { get; init; } = 50;

    /// <summary>Gets the server sort key; defaults to date.</summary>
    public string SortKey { get; init; } = "date";

    /// <summary>Gets whether sorting is descending rather than ascending.</summary>
    public bool SortDescending { get; init; } = true;

    /// <summary>Gets the series identifiers; empty means no identifier filter.</summary>
    public IReadOnlyList<int> SeriesIds { get => field ?? []; init; } = [];

    /// <summary>Gets the server event codes; zero is valid.</summary>
    public IReadOnlyList<int> EventTypes { get => field ?? []; init; } = [];

    /// <summary>Gets the optional download identifier.</summary>
    public string? DownloadId { get; init; }

    /// <summary>Gets whether to include related series data.</summary>
    public bool? IncludeSeries { get; init; }

    /// <summary>Gets the optional positive episode identifier.</summary>
    public int? EpisodeId { get; init; }

    /// <summary>Gets whether to include episode data.</summary>
    public bool? IncludeEpisode { get; init; }
}
