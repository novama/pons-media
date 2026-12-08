using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(OpenSubtitlesLogin))]
[JsonSerializable(typeof(SubtitlePage))]
[JsonSerializable(typeof(SubtitleDownload))]
[JsonSerializable(typeof(OpenSubtitlesError))]
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(DownloadRequest))]
[JsonSerializable(typeof(FileNameGuess))]
[JsonSerializable(typeof(DataEnvelope<OpenSubtitlesUserInfo>))]
[JsonSerializable(typeof(DataEnvelope<IReadOnlyList<SubtitleLanguage>>))]
[JsonSerializable(typeof(DataEnvelope<IReadOnlyList<Feature>>))]
internal sealed partial class OpenSubtitlesJsonContext : JsonSerializerContext;
