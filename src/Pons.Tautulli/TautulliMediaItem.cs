using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>MediaItem data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliMediaItem
{
    /// <summary>Gets the Plex media identifier.</summary>
    [JsonPropertyName("rating_key")]
    public string? RatingKey { get; init; }

    /// <summary>Gets the media title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the full media title.</summary>
    [JsonPropertyName("full_title")]
    public string? FullTitle { get; init; }

    /// <summary>Gets the series or artist title.</summary>
    [JsonPropertyName("grandparent_title")]
    public string? GrandparentTitle { get; init; }

    /// <summary>Gets the server-defined media type.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets the Plex library identifier.</summary>
    [JsonPropertyName("section_id")]
    public string? SectionId { get; init; }

    /// <summary>Gets the library name.</summary>
    [JsonPropertyName("library_name")]
    public string? LibraryName { get; init; }

    /// <summary>Gets the parent media identifier.</summary>
    [JsonPropertyName("parent_rating_key")]
    public string? ParentRatingKey { get; init; }

    /// <summary>Gets the grandparent media identifier.</summary>
    [JsonPropertyName("grandparent_rating_key")]
    public string? GrandparentRatingKey { get; init; }

    /// <summary>Gets the release year as reported, including empty values.</summary>
    [JsonPropertyName("year")]
    public string? Year { get; init; }

    /// <summary>Gets the media summary.</summary>
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>Gets the server-relative thumbnail address.</summary>
    [JsonPropertyName("thumb")]
    public string? Thumb { get; init; }

    /// <summary>Gets the duration in milliseconds.</summary>
    [JsonPropertyName("duration")]
    public long? DurationMilliseconds { get; init; }

    /// <summary>Gets the server-reported addition timestamp, normally Unix seconds.</summary>
    [JsonPropertyName("added_at")]
    public string? AddedAt { get; init; }

    /// <summary>Gets the genres.</summary>
    [JsonPropertyName("genres")]
    public IReadOnlyList<string> Genres { get => field ?? []; init; } = [];

    /// <summary>Gets the external media identifiers.</summary>
    [JsonPropertyName("guids")]
    public IReadOnlyList<string> Guids { get => field ?? []; init; } = [];
}
