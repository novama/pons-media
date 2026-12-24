namespace Pons.Sonarr;

/// <summary>Paging and filters for wanted reads.</summary>
/// <remarks>Do not mutate supplied collections while a request or enumeration is running.</remarks>
public sealed record SonarrWantedQuery
{
    /// <summary>Gets the page number, starting at one.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the positive requested page size.</summary>
    public int PageSize { get; init; } = 50;

    /// <summary>Gets the server sort key; defaults to episodes.airDateUtc.</summary>
    public string SortKey { get; init; } = "episodes.airDateUtc";

    /// <summary>Gets whether sorting is descending rather than ascending.</summary>
    public bool SortDescending { get; init; }

    /// <summary>Gets the monitoring filter; null uses the server default of monitored entries only.</summary>
    public bool? Monitored { get; init; }

    /// <summary>Gets whether to embed the series with each episode. Null uses the server default.</summary>
    public bool? IncludeSeries { get; init; }
}
