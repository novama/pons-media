namespace Pons.Sonarr;

/// <summary>A Page response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrPage<T>
{
    /// <summary>Gets the Page value reported by Sonarr.</summary>
    public int Page { get; init; }

    /// <summary>Gets the PageSize value reported by Sonarr.</summary>
    public int PageSize { get; init; }

    /// <summary>Gets the TotalRecords value reported by Sonarr.</summary>
    public int TotalRecords { get; init; }

    /// <summary>Gets the SortKey value reported by Sonarr.</summary>
    public string? SortKey { get; init; }

    /// <summary>Gets the SortDirection value reported by Sonarr.</summary>
    public string? SortDirection { get; init; }

    /// <summary>Gets the Records value reported by Sonarr.</summary>
    public IReadOnlyList<T> Records { get => field ?? []; init; } = [];
}
