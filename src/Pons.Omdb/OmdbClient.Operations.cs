namespace Pons.Omdb;

public sealed partial class OmdbClient
{
    /// <inheritdoc />
    public Task<OmdbSearchPage> SearchAsync(OmdbSearchQuery query, CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchAsync), (Client: this, query, cancellationToken),
            static args => args.Client.CoreSearchAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<OmdbTitle?> GetByImdbIdAsync(string imdbId, OmdbDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetByImdbIdAsync), (Client: this, imdbId, query, cancellationToken),
            static args => args.Client.CoreGetByImdbIdAsync(args.imdbId, args.query, args.cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<OmdbTitle?> GetByTitleAsync(OmdbTitleQuery query, CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetByTitleAsync), (Client: this, query, cancellationToken),
            static args => args.Client.CoreGetByTitleAsync(args.query, args.cancellationToken), cancellationToken);
}
