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
[JsonSerializable(typeof(IReadOnlyList<RadarrMovieFile>))]
[JsonSerializable(typeof(RadarrMovieFile))]
[JsonSerializable(typeof(RadarrPage<RadarrMovie>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrDiskSpace>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrCustomFormat>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrQualityDefinition>))]
[JsonSerializable(typeof(RadarrQueueStatus))]
[JsonSerializable(typeof(IReadOnlyList<RadarrQueueItem>))]
[JsonSerializable(typeof(IReadOnlyList<RadarrHistoryItem>))]
[JsonSerializable(typeof(RadarrCollectionDetails))]
[JsonSerializable(typeof(IReadOnlyList<RadarrCollectionDetails>))]
[JsonSerializable(typeof(RadarrCommand))]
[JsonSerializable(typeof(IReadOnlyList<RadarrCommand>))]
[JsonSerializable(typeof(RadarrRescanRequest))]
[JsonSerializable(typeof(RadarrSearchRequest))]
[JsonSerializable(typeof(RadarrMonitoringRequest))]
internal sealed partial class RadarrJsonContext : JsonSerializerContext;
