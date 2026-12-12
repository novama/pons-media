using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>Library data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliLibrary
{
    /// <summary>Gets the Plex library identifier.</summary>
    [JsonPropertyName("section_id")]
    public string? SectionId { get; init; }

    /// <summary>Gets the library name.</summary>
    [JsonPropertyName("section_name")]
    public string? SectionName { get; init; }

    /// <summary>Gets the library type.</summary>
    [JsonPropertyName("section_type")]
    public string? SectionType { get; init; }

    /// <summary>Gets whether the library is active.</summary>
    [JsonPropertyName("is_active")]
    public bool? IsActive { get; init; }

    /// <summary>Gets the top-level item count.</summary>
    [JsonPropertyName("count")]
    public long? Count { get; init; }

    /// <summary>Gets the intermediate item count.</summary>
    [JsonPropertyName("parent_count")]
    public long? ParentCount { get; init; }

    /// <summary>Gets the child item count.</summary>
    [JsonPropertyName("child_count")]
    public long? ChildCount { get; init; }
}
