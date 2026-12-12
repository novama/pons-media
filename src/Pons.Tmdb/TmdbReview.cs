using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Review data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbReview
{
    /// <summary>Gets the author value.</summary>
    [JsonPropertyName("author")]
    public string? Author { get; init; }

    /// <summary>Gets the author details value.</summary>
    [JsonPropertyName("author_details")]
    public TmdbReviewAuthor? AuthorDetails { get; init; }

    /// <summary>Gets the content value.</summary>
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    /// <summary>Gets the created at value.</summary>
    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the updated at value.</summary>
    [JsonPropertyName("updated_at")]
    public string? UpdatedAt { get; init; }

    /// <summary>Gets the url value.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>Gets the iso 639 1 value.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso6391 { get; init; }

    /// <summary>Gets the media id value.</summary>
    [JsonPropertyName("media_id")]
    public int? MediaId { get; init; }

    /// <summary>Gets the media title value.</summary>
    [JsonPropertyName("media_title")]
    public string? MediaTitle { get; init; }

    /// <summary>Gets the media type value.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
