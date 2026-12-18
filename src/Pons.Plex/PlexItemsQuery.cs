namespace Pons.Plex;

/// <summary>Pagination and optional catalog ids for an item's children or leaves.</summary>
public sealed record PlexItemsQuery
{
    /// <summary>Gets the zero-based index of the first item. Default 0.</summary>
    public int Start { get; init; }

    /// <summary>Gets the positive page size. Default 50.</summary>
    public int Size { get; init; } = 50;

    /// <summary>Gets whether to request external catalog ids. Default false; the parameter is omitted.</summary>
    public bool IncludeGuids { get; init; }
}
