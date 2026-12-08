using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    Converters = [typeof(LenientBooleanConverter)])]
[JsonSerializable(typeof(PlexEnvelope<PlexIdentity>))]
[JsonSerializable(typeof(PlexEnvelope<PlexServerInfo>))]
[JsonSerializable(typeof(PlexEnvelope<PlexSectionsContainer>))]
[JsonSerializable(typeof(PlexEnvelope<PlexMetadataContainer>))]
[JsonSerializable(typeof(PlexEnvelope<PlexHubsContainer>))]
internal sealed partial class PlexJsonContext : JsonSerializerContext;
