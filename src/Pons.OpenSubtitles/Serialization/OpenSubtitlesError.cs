namespace Pons.OpenSubtitles.Serialization;

/// <summary>An error body of the API.</summary>
/// <param name="Message">The message.</param>
/// <param name="Errors">More messages.</param>
/// <param name="Remaining">Downloads left, on a download refused for the quota.</param>
/// <param name="ResetTimeUtc">When the quota is renewed, on a download refused for the quota.</param>
internal sealed record OpenSubtitlesError(
    string? Message,
    IReadOnlyList<string>? Errors,
    int? Remaining,
    DateTimeOffset? ResetTimeUtc);
