using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

/// <summary>The content of <c>GET /hubs/search</c>.</summary>
/// <param name="Hub">The hubs.</param>
internal sealed record PlexHubsContainer([property: JsonPropertyName("Hub")] IReadOnlyList<PlexHub>? Hub);
