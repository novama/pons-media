namespace Pons.Plex;

/// <summary>Pagination and optional catalog-id and video-type filters for a library section.</summary>
public sealed record PlexSectionItemsQuery
{
    /// <summary>Gets the zero-based index of the first item. Default 0.</summary>
    public int Start { get; init; }

    /// <summary>Gets the positive page size. Default 50.</summary>
    public int Size { get; init; } = 50;

    /// <summary>Gets whether to request external catalog ids. Default false; the parameter is omitted.</summary>
    public bool IncludeGuids { get; init; }

    /// <summary>Gets the video kind to list; null retains the section's default kind.</summary>
    public PlexMetadataType? Type { get; init; }
}
