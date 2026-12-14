using System.Net.Http.Json;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

public sealed partial class OpenSubtitlesClient
{
    /// <summary>Requests a subtitle download link with conversion settings; spends download quota.</summary>
    /// <param name="fileId">The subtitle file id.</param>
    /// <param name="options">The conversion settings.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The download link and quota.</returns>
    private Task<SubtitleDownload> CoreGetDownloadWithOptionsAsync(int fileId, SubtitleDownloadOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fileId);
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();
        var body = new DownloadRequest(fileId)
        {
            SubFormat = options.SubFormat?.Trim().ToLowerInvariant(),
            FileName = options.FileName,
            InFps = options.InFps,
            OutFps = options.OutFps,
            Timeshift = options.Timeshift,
            ForceDownload = options.ForceDownload,
        };
        return SendAsync(HttpMethod.Post, "download",
            () => JsonContent.Create(body, OpenSubtitlesJsonContext.Default.DownloadRequest),
            OpenSubtitlesJsonContext.Default.SubtitleDownload, true, cancellationToken);
    }

}
