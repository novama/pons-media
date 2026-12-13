using System.Text.Json.Serialization;

namespace Pons.Seerr.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    NumberHandling = JsonNumberHandling.AllowReadingFromString, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(SeerrSystemStatus))]
[JsonSerializable(typeof(SeerrCatalogPage))]
[JsonSerializable(typeof(SeerrMovieDetails))]
[JsonSerializable(typeof(SeerrTvDetails))]
[JsonSerializable(typeof(SeerrSeason))]
[JsonSerializable(typeof(SeerrMediaRequest))]
[JsonSerializable(typeof(SeerrRequestCounts))]
[JsonSerializable(typeof(SeerrUser))]
[JsonSerializable(typeof(SeerrUserQuota))]
[JsonSerializable(typeof(SeerrServiceDetails))]
[JsonSerializable(typeof(IReadOnlyList<SeerrServiceServer>))]
[JsonSerializable(typeof(SeerrPage<SeerrMediaRequest>))]
[JsonSerializable(typeof(SeerrPage<SeerrMediaInfo>))]
[JsonSerializable(typeof(SeerrPage<SeerrUser>))]
[JsonSerializable(typeof(SeerrCreateRequest))]
[JsonSerializable(typeof(SeerrUpdateRequest))]
[JsonSerializable(typeof(SeerrJob))]
[JsonSerializable(typeof(IReadOnlyList<SeerrJob>))]
internal sealed partial class SeerrJsonContext : JsonSerializerContext;
