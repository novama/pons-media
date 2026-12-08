namespace Pons.Plex;

/// <summary>A folder of a library section.</summary>
public sealed record PlexLocation
{
    private readonly string? _path;

    /// <summary>Gets the id of the folder.</summary>
    public int Id { get; init; }

    /// <summary>Gets the path of the folder, as the server sees it.</summary>
    public string Path
    {
        get => _path ?? "";
        init => _path = value;
    }
}
