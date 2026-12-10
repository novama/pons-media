using System.Text.Json.Serialization;

namespace Pons.Radarr.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(IReadOnlyList<RadarrHealthIssue>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrMovie>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrQualityProfile>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrRootFolder>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrTag>))]
[JsonSerializable(typeof(RadarrMovie))]
[JsonSerializable(typeof(RadarrPage<RadarrHistoryItem>))]
[JsonSerializable(typeof(RadarrPage<RadarrQueueItem>))]
[JsonSerializable(typeof(RadarrSystemStatus))]
internal sealed partial class RadarrJsonContext : JsonSerializerContext;
