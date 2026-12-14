using System.Runtime.CompilerServices;

namespace Pons.OpenSubtitles;

public sealed partial class OpenSubtitlesClient
{
    /// <summary>Enumerates subtitle search pages lazily, without prefetching.</summary>
    /// <param name="search">The initial search, including its starting page.</param>
    /// <param name="maxPages">The positive page limit; throws if more results remain at the limit.</param>
    /// <param name="cancellationToken">Cancels requests and enumeration between items.</param>
    /// <returns>The subtitles in server order.</returns>
    /// <remarks>The results are not a snapshot; concurrent changes can duplicate or omit items.</remarks>
    private IAsyncEnumerable<Subtitle> CoreEnumerateSubtitlesAsync(SubtitleSearch search, int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(search);
        _ = search.ToQueryString();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        // Freeze the caller-owned list before enumeration starts.
        return EnumerateSubtitlesCoreAsync(search with { Languages = search.Languages.ToArray() }, maxPages,
            cancellationToken);
    }

    private async IAsyncEnumerable<Subtitle> EnumerateSubtitlesCoreAsync(SubtitleSearch search, int maxPages,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var pageNumber = search.Page;
        for (var pagesRead = 0; pagesRead < maxPages; pagesRead++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var page = await CoreSearchAsync(search with { Page = pageNumber }, cancellationToken).ConfigureAwait(false);
            if (page.Page != pageNumber || page.TotalPages < 0 || page.TotalCount < 0)
            {
                throw new OpenSubtitlesException("OpenSubtitles returned inconsistent pagination metadata.");
            }

            foreach (var subtitle in page.Data)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return subtitle;
            }

            if (page.Data.Count == 0 || pageNumber >= page.TotalPages)
            {
                yield break;
            }

            if (pagesRead == maxPages - 1 || pageNumber == int.MaxValue)
            {
                throw new OpenSubtitlesException("The subtitle page limit was reached while more results remain.");
            }

            pageNumber++;
        }
    }
}
