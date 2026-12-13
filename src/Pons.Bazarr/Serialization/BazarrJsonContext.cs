using System.Text.Json.Serialization;

namespace Pons.Bazarr.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(BazarrEnvelope<BazarrSystemStatus>))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrEpisode>>))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrHealthIssue>>))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrJob>>))]
[JsonSerializable(typeof(BazarrPage<BazarrHistoryItem>))]
[JsonSerializable(typeof(BazarrPage<BazarrMovie>))]
[JsonSerializable(typeof(BazarrPage<BazarrSeries>))]
[JsonSerializable(typeof(BazarrPage<BazarrWantedEpisode>))]
[JsonSerializable(typeof(BazarrPage<BazarrWantedMovie>))]
[JsonSerializable(typeof(IReadOnlyList<BazarrLanguageProfile>))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrProviderStatus>>))]
[JsonSerializable(typeof(BazarrHistoryStatistics))]
[JsonSerializable(typeof(IReadOnlyList<BazarrLanguage>))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrTag>>))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrMovieBlacklistItem>>))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrEpisodeBlacklistItem>>))]
[JsonSerializable(typeof(BazarrCoordinationWire))]
[JsonSerializable(typeof(BazarrEnvelope<IReadOnlyList<BazarrScheduledTask>>))]
internal sealed partial class BazarrJsonContext : JsonSerializerContext;
