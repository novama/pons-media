using System.Text.Json;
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

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the file type value.</summary>
    [JsonPropertyName("file_type")]
    public string? FileType { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
