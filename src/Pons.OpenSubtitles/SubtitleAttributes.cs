using System.Text.Json;
using System.Text.Json.Serialization;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>The attributes of a subtitle.</summary>
public sealed record SubtitleAttributes
{
    /// <summary>Gets the number of discs in this subtitle release.</summary>
    public int? NbCd { get; init; }

    /// <summary>Gets the URL slug.</summary>
    public string? Slug { get; init; }

    /// <summary>Gets the number of thanks.</summary>
    public int? Thanks { get; init; }

    /// <summary>Gets the uploader id on the legacy service.</summary>
    public int? LegacyUploaderId { get; init; }

    /// <summary>Gets the subtitle identifier duplicated in the attributes.</summary>
    public string? SubtitleId { get; init; }

    /// <summary>Gets the count of downloads through the current service.</summary>
    public int NewDownloadCount { get; init; }

    /// <summary>Gets the subtitle's points.</summary>
    public double Points { get; init; }

    /// <summary>Gets the subtitle format; the official schemas disagree on its representation.</summary>
    public JsonElement? Format { get; init; }

    /// <summary>Gets uploader comments.</summary>
    public string? Comments { get; init; }

    /// <summary>Gets the identifier on the legacy service.</summary>
    public int? LegacySubtitleId { get; init; }

    /// <summary>Gets the uploader details.</summary>
    public SubtitleUploader? Uploader { get; init; }

    /// <summary>Gets related page and image links.</summary>
    [JsonConverter(typeof(RelatedLinksConverter))]
    public IReadOnlyList<SubtitleRelatedLink> RelatedLinks { get => field ?? []; init; }

    private readonly string? _language;
    private readonly IReadOnlyList<SubtitleFile>? _files;

    /// <summary>Gets the language code, such as <c>en</c>, <c>es</c> or <c>pt-br</c>.</summary>
    public string Language
    {
        get => _language ?? "";
        init => _language = value;
    }

    /// <summary>Gets the downloads so far.</summary>
    public int DownloadCount { get; init; }

    /// <summary>Gets a value indicating whether it describes sounds for the deaf and hard of hearing.</summary>
    public bool HearingImpaired { get; init; }

    /// <summary>Gets a value indicating whether it was made for an HD release.</summary>
    public bool Hd { get; init; }

    /// <summary>Gets the frame rate it was timed for; 0 when unknown.</summary>
    public double Fps { get; init; }

    /// <summary>Gets the number of votes.</summary>
    public int Votes { get; init; }

    /// <summary>Gets the average rating.</summary>
    public double Ratings { get; init; }

    /// <summary>Gets a value indicating whether the uploader is trusted.</summary>
    public bool? FromTrusted { get; init; }

    /// <summary>Gets a value indicating whether it covers only the parts in a foreign language.</summary>
    public bool ForeignPartsOnly { get; init; }

    /// <summary>Gets a value indicating whether it was translated by AI.</summary>
    public bool AiTranslated { get; init; }

    /// <summary>Gets a value indicating whether it was translated by a machine.</summary>
    public bool MachineTranslated { get; init; }

    /// <summary>Gets a value indicating whether it was made for the file whose hash was searched.</summary>
    public bool? MoviehashMatch { get; init; }

    /// <summary>Gets the release it was made for.</summary>
    public string? Release { get; init; }

    /// <summary>Gets when it was uploaded.</summary>
    public DateTimeOffset? UploadDate { get; init; }

    /// <summary>Gets the address of its page on opensubtitles.com.</summary>
    public Uri? Url { get; init; }

    /// <summary>Gets the movie or episode.</summary>
    public SubtitleFeature? FeatureDetails { get; init; }

    /// <summary>Gets the files to download (one per CD).</summary>
    public IReadOnlyList<SubtitleFile> Files
    {
        get => _files ?? [];
        init => _files = value;
    }
}
