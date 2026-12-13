using Pons.Http;

namespace Pons.Bazarr;

public sealed partial class BazarrClient
{
    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrMovieBlacklistItem>> CoreGetMovieBlacklistAsync(BazarrPageQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        return ReadEnvelopeAsync<IReadOnlyList<BazarrMovieBlacklistItem>>(HttpApiUri.WithQuery("movies/blacklist",
            [new("start", Number(query.Start)), new("length", Number(query.Length))]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrEpisodeBlacklistItem>> CoreGetEpisodeBlacklistAsync(BazarrPageQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        return ReadEnvelopeAsync<IReadOnlyList<BazarrEpisodeBlacklistItem>>(HttpApiUri.WithQuery("episodes/blacklist",
            [new("start", Number(query.Start)), new("length", Number(query.Length))]), cancellationToken);
    }
}
