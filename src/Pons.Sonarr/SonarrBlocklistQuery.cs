namespace Pons.Sonarr;

/// <summary>Filters and paging for Sonarr blocklist reads.</summary>
public sealed record SonarrBlocklistQuery
{
    /// <summary>Gets the page number starting at one.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the positive page size.</summary>
    public int PageSize { get; init; } = 50;

    /// <summary>Gets the sort key.</summary>
    public string SortKey { get; init; } = "date";

    /// <summary>Gets whether sorting is descending.</summary>
    public bool SortDescending { get; init; } = true;

    /// <summary>Gets the series filter. An empty list selects all series.</summary>
    public IReadOnlyList<int> SeriesIds { get => field ?? []; init; } = [];
}
