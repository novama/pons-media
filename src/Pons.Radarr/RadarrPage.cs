namespace Pons.Radarr;

/// <summary>A Page response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrPage<T>
{
    /// <summary>Gets the Page value reported by Radarr.</summary>
    public int Page { get; init; }

    /// <summary>Gets the PageSize value reported by Radarr.</summary>
    public int PageSize { get; init; }

    /// <summary>Gets the TotalRecords value reported by Radarr.</summary>
    public int TotalRecords { get; init; }

    /// <summary>Gets the SortKey value reported by Radarr.</summary>
    public string? SortKey { get; init; }

    /// <summary>Gets the SortDirection value reported by Radarr.</summary>
    public string? SortDirection { get; init; }

    /// <summary>Gets the Records value reported by Radarr.</summary>
    public IReadOnlyList<T> Records { get => field ?? []; init; } = [];
}
