using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>An image of a movie or series.</summary>
public sealed record TmdbImage
{
    private readonly string? _filePath;

    /// <summary>Gets the path of the image, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string FilePath
    {
        get => _filePath ?? "";
        init => _filePath = value;
    }

    /// <summary>Gets the width in pixels.</summary>
    public int Width { get; init; }

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; init; }

    /// <summary>Gets the width divided by the height.</summary>
    public double AspectRatio { get; init; }

    /// <summary>Gets the language of its text, an ISO 639-1 code such as <c>en</c>; <see langword="null" /> for an image without text.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Language { get; init; }

    /// <summary>Gets the average vote, from 0 to 10.</summary>
    public double VoteAverage { get; init; }

    /// <summary>Gets the number of votes.</summary>
    public int VoteCount { get; init; }
}
