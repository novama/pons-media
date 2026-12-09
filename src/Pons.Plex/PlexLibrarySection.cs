using System.Text.Json.Serialization;
using Pons.Plex.Serialization;

namespace Pons.Plex;

/// <summary>A library section (a library), such as Movies or TV Shows.</summary>
public sealed record PlexLibrarySection
{
    private readonly string? _title;
    private readonly string? _type;
    private readonly IReadOnlyList<PlexLocation>? _locations;

    /// <summary>Gets the section id, used by the other calls.</summary>
    [JsonPropertyName("key")]
    public int Id { get; init; }

    /// <summary>Gets the name, such as <c>Movies</c>.</summary>
    public string Title
    {
        get => _title ?? "";
        init => _title = value;
    }

    /// <summary>Gets the kind: <c>movie</c>, <c>show</c>, <c>artist</c> or <c>photo</c>.</summary>
    public string Type
    {
        get => _type ?? "";
        init => _type = value;
    }

    /// <summary>Gets the metadata agent, such as <c>tv.plex.agents.movie</c>.</summary>
    public string? Agent { get; init; }

    /// <summary>Gets the scanner, such as <c>Plex Movie</c>.</summary>
    public string? Scanner { get; init; }

    /// <summary>Gets the metadata language, such as <c>en-US</c>.</summary>
    public string? Language { get; init; }

    /// <summary>Gets the unique id of the section.</summary>
    public string? Uuid { get; init; }

    /// <summary>Gets a value indicating whether a scan is running.</summary>
    public bool Refreshing { get; init; }

    /// <summary>Gets a value indicating whether the section is hidden.</summary>
    public bool Hidden { get; init; }

    /// <summary>Gets when the section was created.</summary>
    [JsonConverter(typeof(UnixTimeConverter))]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets when the section was last scanned.</summary>
    [JsonConverter(typeof(UnixTimeConverter))]
    public DateTimeOffset? ScannedAt { get; init; }

    /// <summary>Gets when the content of the section last changed.</summary>
    [JsonConverter(typeof(UnixTimeConverter))]
    public DateTimeOffset? ContentChangedAt { get; init; }

    /// <summary>Gets the folders of the section.</summary>
    [JsonPropertyName("Location")]
    public IReadOnlyList<PlexLocation> Locations
    {
        get => _locations ?? [];
        init => _locations = value;
    }

    /// <summary>Gets whether a path is one of the folders of this section or inside one of them.</summary>
    /// <param name="path">The path, as the server sees it, such as <c>/data/movies/Dracula (1931)</c>.</param>
    /// <returns><see langword="true" /> when the path is in this section.</returns>
    /// <remarks>
    ///     Slashes and backslashes are the same and letter case is ignored, so a Windows path matches whatever the
    ///     separator.
    /// </remarks>
    public bool Contains(string path) => Contains(path, caseSensitive: false);

    /// <summary>Gets whether a path is in this section, using the server's path case rules.</summary>
    /// <param name="path">The path, as the server sees it.</param>
    /// <param name="caseSensitive">Whether the server distinguishes letter case in paths.</param>
    /// <returns>Whether the path is a section folder or is inside one.</returns>
    public bool Contains(string path, bool caseSensitive)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        var candidate = Normalize(path);
        return Locations.Any(location =>
        {
            var folder = Normalize(location.Path);
            return folder.Length > 0 &&
                   (candidate.Equals(folder, comparison) ||
                    candidate.StartsWith(folder.EndsWith('/') ? folder : folder + "/", comparison));
        });
    }

    private static string Normalize(string path)
    {
        var normalized = path.Replace('\\', '/');
        return normalized.Length > 0 && normalized.All(c => c == '/') ? "/" : normalized.TrimEnd('/');
    }
}
