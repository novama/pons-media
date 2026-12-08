using System.Text.Json.Serialization;

namespace Pons.Plex;

/// <summary>The <c>MediaContainer</c> every answer is wrapped in.</summary>
/// <typeparam name="T">The content.</typeparam>
/// <param name="MediaContainer">The content.</param>
internal sealed record PlexEnvelope<T>([property: JsonPropertyName("MediaContainer")] T? MediaContainer);

/// <summary>The content of <c>GET /library/sections/all</c>.</summary>
/// <param name="Directory">The sections.</param>
internal sealed record PlexSectionsContainer(
    [property: JsonPropertyName("Directory")] IReadOnlyList<PlexLibrarySection>? Directory);

/// <summary>The content of an answer with items.</summary>
/// <param name="Offset">The index of the first item.</param>
/// <param name="TotalSize">The number of items on every page.</param>
/// <param name="Size">The number of items in this answer.</param>
/// <param name="Metadata">The items.</param>
internal sealed record PlexMetadataContainer(int? Offset, int? TotalSize, int Size,
    [property: JsonPropertyName("Metadata")] IReadOnlyList<PlexMetadata>? Metadata);

/// <summary>The content of <c>GET /hubs/search</c>.</summary>
/// <param name="Hub">The hubs.</param>
internal sealed record PlexHubsContainer([property: JsonPropertyName("Hub")] IReadOnlyList<PlexHub>? Hub);
