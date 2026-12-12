namespace Pons.OpenSubtitles;

/// <summary>A subtitle in search results.</summary>
public sealed record Subtitle
{
    /// <summary>Gets the resource type, normally <c>subtitle</c>.</summary>
    public string? Type { get; init; }

    private readonly string? _id;
    private readonly SubtitleAttributes? _attributes;

    /// <summary>Gets the subtitle id.</summary>
    public string Id
    {
        get => _id ?? "";
        init => _id = value;
    }

    /// <summary>Gets what is known about it.</summary>
    public SubtitleAttributes Attributes
    {
        get => _attributes ?? new SubtitleAttributes();
        init => _attributes = value;
    }
}
