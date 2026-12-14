using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

public sealed partial class OpenSubtitlesClient
{
    /// <summary>Gets subtitle output formats accepted by download conversion.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The output format names.</returns>
    private async Task<IReadOnlyList<string>> CoreGetFormatsAsync(CancellationToken cancellationToken = default)
    {
        var result = await SendAsync(HttpMethod.Get, "infos/formats", null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeSubtitleFormats, false, cancellationToken).ConfigureAwait(false);
        return result.Data?.OutputFormats ?? [];
    }

    /// <summary>Gets popular movies and series.</summary>
    /// <param name="query">Optional language and feature-type filters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The discovery results.</returns>
    private async Task<IReadOnlyList<Feature>> CoreGetPopularFeaturesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var suffix = query?.ToQueryString();
        var path = "discover/popular" + (string.IsNullOrEmpty(suffix) ? "" : "?" + suffix);
        return (await SendAsync(HttpMethod.Get, path, null,
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListFeature, false, cancellationToken).ConfigureAwait(false)).Data ?? [];
    }

    /// <summary>Gets the latest subtitle uploads.</summary>
    /// <param name="query">Optional language and feature-type filters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The discovery results.</returns>
    private Task<SubtitlePage> CoreGetLatestSubtitlesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var suffix = query?.ToQueryString();
        var path = "discover/latest" + (string.IsNullOrEmpty(suffix) ? "" : "?" + suffix);
        return SendAsync(HttpMethod.Get, path, null, OpenSubtitlesJsonContext.Default.SubtitlePage, false,
            cancellationToken);
    }

    /// <summary>Gets the most downloaded subtitles.</summary>
    /// <param name="query">Optional language and feature-type filters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The discovery results.</returns>
    private Task<SubtitlePage> CoreGetMostDownloadedSubtitlesAsync(SubtitleDiscoveryQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var suffix = query?.ToQueryString();
        var path = "discover/most_downloaded" + (string.IsNullOrEmpty(suffix) ? "" : "?" + suffix);
        return SendAsync(HttpMethod.Get, path, null, OpenSubtitlesJsonContext.Default.SubtitlePage, false,
            cancellationToken);
    }

}
