namespace Pons.OpenSubtitles;

/// <summary>The attributes of a subtitle.</summary>
public sealed record SubtitleAttributes
{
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
