using System.Text.Json.Serialization;

namespace Pons.Sonarr.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(IReadOnlyList<SonarrEpisode>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrHealthIssue>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrQualityProfile>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrRootFolder>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrSeries>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrTag>))]
[JsonSerializable(typeof(SonarrEpisode))]
[JsonSerializable(typeof(SonarrPage<SonarrHistoryItem>))]
[JsonSerializable(typeof(SonarrPage<SonarrQueueItem>))]
[JsonSerializable(typeof(SonarrSeries))]
[JsonSerializable(typeof(SonarrSystemStatus))]
[JsonSerializable(typeof(IReadOnlyList<SonarrEpisodeFile>))]
[JsonSerializable(typeof(SonarrEpisodeFile))]
[JsonSerializable(typeof(SonarrPage<SonarrEpisode>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrDiskSpace>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrCustomFormat>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrQualityDefinition>))]
[JsonSerializable(typeof(SonarrQueueStatus))]
[JsonSerializable(typeof(IReadOnlyList<SonarrQueueItem>))]
[JsonSerializable(typeof(IReadOnlyList<SonarrHistoryItem>))]
[JsonSerializable(typeof(SonarrCommand))]
[JsonSerializable(typeof(IReadOnlyList<SonarrCommand>))]
[JsonSerializable(typeof(SonarrRescanRequest))]
[JsonSerializable(typeof(SonarrSearchRequest))]
[JsonSerializable(typeof(SonarrSeasonSearchRequest))]
[JsonSerializable(typeof(SonarrMonitoringRequest))]
internal sealed partial class SonarrJsonContext : JsonSerializerContext;
