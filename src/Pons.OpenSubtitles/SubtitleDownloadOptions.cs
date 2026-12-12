namespace Pons.OpenSubtitles;

/// <summary>Optional server-side subtitle conversion and download settings.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record SubtitleDownloadOptions
{
    /// <summary>Gets an output format from <c>GET /infos/formats</c>.</summary>
    public string? SubFormat { get; init; }

    /// <summary>Gets the desired file name.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the input frame rate; supply both frame rates for conversion.</summary>
    public double? InFps { get; init; }

    /// <summary>Gets the output frame rate.</summary>
    public double? OutFps { get; init; }

    /// <summary>Gets the timing adjustment in seconds, positive or negative.</summary>
    public double? Timeshift { get; init; }

    /// <summary>Gets whether to request force-download response headers.</summary>
    public bool? ForceDownload { get; init; }

    internal void Validate()
    {
        if (SubFormat is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(SubFormat);
        }

        if (FileName is not null)
        {
            Serialization.QueryValidation.FileName(FileName);
        }

        if (InFps.HasValue != OutFps.HasValue)
        {
            throw new ArgumentException("Supply both input and output frame rates.");
        }

        if (InFps is { } input && (!double.IsFinite(input) || input <= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(InFps));
        }

        if (OutFps is { } output && (!double.IsFinite(output) || output <= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(OutFps));
        }

        if (Timeshift is { } shift && !double.IsFinite(shift))
        {
            throw new ArgumentOutOfRangeException(nameof(Timeshift));
        }
    }
}
