using System.Text.Json.Serialization;

namespace Pons.Omdb.Serialization;

[JsonSourceGenerationOptions(Converters = [typeof(OmdbNullableStringConverter)])]
[JsonSerializable(typeof(OmdbSearchResponse))]
[JsonSerializable(typeof(OmdbTitle))]
internal sealed partial class OmdbJsonContext : JsonSerializerContext;
