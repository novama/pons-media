namespace Pons.OpenSubtitles;

/// <summary>The uploader of a subtitle.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record SubtitleUploader
{
    /// <summary>Gets the uploader account id.</summary>
    public int? UploaderId { get; init; }

    /// <summary>Gets the account name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the account rank.</summary>
    public string? Rank { get; init; }

}
