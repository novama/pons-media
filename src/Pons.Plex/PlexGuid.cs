namespace Pons.Plex;

/// <summary>The id of an item in another catalog.</summary>
public sealed record PlexGuid
{
    private readonly string? _id;

    /// <summary>Gets the id with its catalog, such as <c>imdb://tt0021814</c>, <c>tmdb://138</c> or <c>tvdb://81189</c>.</summary>
    public string Id
    {
        get => _id ?? "";
        init => _id = value;
    }
}
