namespace Pons.Plex;

/// <summary>A tag of an item: a genre, a country, a director, a writer or an actor.</summary>
public sealed record PlexTag
{
    private readonly string? _tag;

    /// <summary>Gets the id of the tag.</summary>
    public int? Id { get; init; }

    /// <summary>Gets the text, such as <c>Horror</c> or the name of a person.</summary>
    public string Tag
    {
        get => _tag ?? "";
        init => _tag = value;
    }

    /// <summary>Gets the character, for an actor.</summary>
    public string? Role { get; init; }

    /// <summary>Gets the address of a picture of the person, for people.</summary>
    public string? Thumb { get; init; }
}
