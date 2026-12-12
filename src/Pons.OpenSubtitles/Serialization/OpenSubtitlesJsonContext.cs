using System.Text.Json.Serialization;
using System.Text.Json;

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
[JsonSerializable(typeof(DataEnvelope<SubtitleFormats>))]
[JsonSerializable(typeof(DataEnvelope<AiCredits>))]
[JsonSerializable(typeof(DataEnvelope<IReadOnlyList<AiCreditPackage>>))]
[JsonSerializable(typeof(DataEnvelope<IReadOnlyList<AiService>>))]
[JsonSerializable(typeof(DataEnvelope<IReadOnlyList<AiRecentMedia>>))]
[JsonSerializable(typeof(DataEnvelope<IReadOnlyList<AiActivity>>))]
[JsonSerializable(typeof(DataEnvelope<IReadOnlyList<JsonElement>>))]
[JsonSerializable(typeof(DataEnvelope<SubtitleLanguageDetection>))]
[JsonSerializable(typeof(AiJob))]
[JsonSerializable(typeof(AiUserInfo))]
[JsonSerializable(typeof(SubtitleRelatedLink[]))]
[JsonSerializable(typeof(SubtitleRelatedLink))]
internal sealed partial class OpenSubtitlesJsonContext : JsonSerializerContext;
