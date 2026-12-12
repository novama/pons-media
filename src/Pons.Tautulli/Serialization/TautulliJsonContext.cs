using System.Text.Json.Serialization;

namespace Pons.Tautulli.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    Converters = new[] { typeof(StringOrIntegerConverter), typeof(FlagConverter), typeof(NullableInt64Converter) })]
[JsonSerializable(typeof(TautulliEnvelope))]
[JsonSerializable(typeof(TautulliServerInfo))]
[JsonSerializable(typeof(TautulliActivity))]
[JsonSerializable(typeof(TautulliHistory))]
[JsonSerializable(typeof(IReadOnlyList<TautulliLibrary>))]
[JsonSerializable(typeof(IReadOnlyList<TautulliUser>))]
[JsonSerializable(typeof(TautulliRecentlyAdded))]
[JsonSerializable(typeof(TautulliMediaItem))]
[JsonSerializable(typeof(IReadOnlyList<TautulliWatchTimeStats>))]
internal sealed partial class TautulliJsonContext : JsonSerializerContext;
