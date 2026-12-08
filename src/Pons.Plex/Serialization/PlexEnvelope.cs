using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

/// <summary>The <c>MediaContainer</c> every answer is wrapped in.</summary>
/// <typeparam name="T">The content.</typeparam>
/// <param name="MediaContainer">The content.</param>
internal sealed record PlexEnvelope<T>([property: JsonPropertyName("MediaContainer")] T? MediaContainer);
