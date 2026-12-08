using System.Text.Json.Serialization;

namespace Pons.Tmdb.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(TmdbPage<TmdbMovieResult>))]
[JsonSerializable(typeof(TmdbPage<TmdbTvResult>))]
[JsonSerializable(typeof(TmdbFindResult))]
[JsonSerializable(typeof(TmdbMovie))]
[JsonSerializable(typeof(TmdbTv))]
[JsonSerializable(typeof(TmdbEpisode))]
[JsonSerializable(typeof(TmdbSeason))]
[JsonSerializable(typeof(TmdbImages))]
[JsonSerializable(typeof(TmdbGenreList))]
[JsonSerializable(typeof(TmdbConfiguration))]
[JsonSerializable(typeof(TmdbCredits))]
[JsonSerializable(typeof(TmdbExternalIds))]
[JsonSerializable(typeof(TmdbAlternativeTitles))]
[JsonSerializable(typeof(TmdbTranslations))]
[JsonSerializable(typeof(TmdbReleaseDates))]
[JsonSerializable(typeof(TmdbContentRatings))]
[JsonSerializable(typeof(TmdbError))]
internal sealed partial class TmdbJsonContext : JsonSerializerContext;
