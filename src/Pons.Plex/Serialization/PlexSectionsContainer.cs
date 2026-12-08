using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

/// <summary>The content of <c>GET /library/sections/all</c>.</summary>
/// <param name="Directory">The sections.</param>
internal sealed record PlexSectionsContainer(
    [property: JsonPropertyName("Directory")] IReadOnlyList<PlexLibrarySection>? Directory);
