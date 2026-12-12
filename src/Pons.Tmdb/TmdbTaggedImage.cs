using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Tagged Image data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbTaggedImage
{
    /// <summary>Gets the aspect ratio value.</summary>
    [JsonPropertyName("aspect_ratio")]
    public double? AspectRatio { get; init; }

    /// <summary>Gets the file path value.</summary>
    [JsonPropertyName("file_path")]
    public string? FilePath { get; init; }

    /// <summary>Gets the height value.</summary>
    [JsonPropertyName("height")]
    public int? Height { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the iso 639 1 value.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso6391 { get; init; }

    /// <summary>Gets the vote average value.</summary>
    [JsonPropertyName("vote_average")]
    public double? VoteAverage { get; init; }

    /// <summary>Gets the vote count value.</summary>
    [JsonPropertyName("vote_count")]
    public int? VoteCount { get; init; }

    /// <summary>Gets the width value.</summary>
    [JsonPropertyName("width")]
    public int? Width { get; init; }

    /// <summary>Gets the image type value.</summary>
    [JsonPropertyName("image_type")]
    public string? ImageType { get; init; }

    /// <summary>Gets the media value.</summary>
    [JsonPropertyName("media")]
    public TmdbTaggedImageMedia? Media { get; init; }

    /// <summary>Gets the media type value.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
