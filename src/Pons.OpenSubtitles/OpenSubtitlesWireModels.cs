namespace Pons.OpenSubtitles;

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

/// <summary>The body of <c>POST /login</c>.</summary>
internal sealed record LoginRequest(string Username, string Password);

/// <summary>The body of <c>POST /download</c>.</summary>
internal sealed record DownloadRequest(int FileId);

/// <summary>An answer whose content is in <c>data</c>.</summary>
/// <typeparam name="T">The content.</typeparam>
/// <param name="Data">The content.</param>
internal sealed record DataEnvelope<T>(T? Data);
