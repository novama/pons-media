using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

/// <summary>The content of an answer with items.</summary>
/// <param name="Offset">The index of the first item.</param>
/// <param name="TotalSize">The number of items on every page.</param>
/// <param name="Size">The number of items in this answer.</param>
/// <param name="Metadata">The items.</param>
internal sealed record PlexMetadataContainer(int? Offset, int? TotalSize, int Size,
    [property: JsonPropertyName("Metadata")] IReadOnlyList<PlexMetadata>? Metadata);
