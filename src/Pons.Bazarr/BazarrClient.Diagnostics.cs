using Pons.Http;

namespace Pons.Bazarr;

public sealed partial class BazarrClient
{
    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrMovieBlacklistItem>> GetMovieBlacklistAsync(BazarrPageQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        return ReadEnvelopeAsync<IReadOnlyList<BazarrMovieBlacklistItem>>(HttpApiUri.WithQuery("movies/blacklist",
            [new("start", Number(query.Start)), new("length", Number(query.Length))]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrEpisodeBlacklistItem>> GetEpisodeBlacklistAsync(BazarrPageQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        return ReadEnvelopeAsync<IReadOnlyList<BazarrEpisodeBlacklistItem>>(HttpApiUri.WithQuery("episodes/blacklist",
            [new("start", Number(query.Start)), new("length", Number(query.Length))]), cancellationToken);
    }
}
