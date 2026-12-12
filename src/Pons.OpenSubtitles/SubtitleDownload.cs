namespace Pons.OpenSubtitles;

/// <summary>The answer of <c>POST /download</c>: a temporary link and the quota left.</summary>
public sealed record SubtitleDownload
{
    /// <summary>Gets the provider-formatted quota reset time.</summary>
    public string? ResetTime { get; init; }

    /// <summary>Gets the address of the file; valid for at most 3 hours, not to be cached.</summary>
    public required Uri Link { get; init; }

    /// <summary>Gets the file name.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the downloads counted in the current period.</summary>
    public int Requests { get; init; }

    /// <summary>Gets the downloads left in the current period.</summary>
    public int Remaining { get; init; }

    /// <summary>Gets the API's message about the quota.</summary>
    public string? Message { get; init; }

    /// <summary>Gets when the quota is renewed.</summary>
    public DateTimeOffset? ResetTimeUtc { get; init; }
}
