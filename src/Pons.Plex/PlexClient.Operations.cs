namespace Pons.Plex;

public sealed partial class PlexClient
{
    /// <inheritdoc />
    public Task<PlexIdentity> GetIdentityAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetIdentityAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetIdentityAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<PlexServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetServerInfoAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetServerInfoAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<PlexLibrarySection>> GetLibrarySectionsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLibrarySectionsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLibrarySectionsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task RefreshSectionAsync(int sectionId, string? path = null, bool force = false,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RefreshSectionAsync),
            (Client: this, sectionId: sectionId, path: path, force: force, cancellationToken: cancellationToken),
            static args => args.Client.CoreRefreshSectionAsync(args.sectionId, args.path, args.force, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task CancelSectionRefreshAsync(int sectionId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(CancelSectionRefreshAsync),
            (Client: this, sectionId: sectionId, cancellationToken: cancellationToken),
            static args => args.Client.CoreCancelSectionRefreshAsync(args.sectionId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<PlexPage<PlexMetadata>> GetSectionItemsAsync(int sectionId, int start = 0, int size = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSectionItemsAsync),
            (Client: this, sectionId: sectionId, start: start, size: size, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSectionItemsAsync(args.sectionId, args.start, args.size, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<PlexPage<PlexMetadata>> QuerySectionItemsAsync(int sectionId, PlexSectionItemsQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(QuerySectionItemsAsync),
            (Client: this, sectionId, query, cancellationToken),
            static args => args.Client.CoreQuerySectionItemsAsync(args.sectionId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<PlexPage<PlexMetadata>> GetChildrenAsync(string ratingKey, PlexItemsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetChildrenAsync),
            (Client: this, ratingKey, query, cancellationToken),
            static args => args.Client.CoreGetChildrenAsync(args.ratingKey, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<PlexPage<PlexMetadata>> GetAllLeavesAsync(string ratingKey, PlexItemsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAllLeavesAsync),
            (Client: this, ratingKey, query, cancellationToken),
            static args => args.Client.CoreGetAllLeavesAsync(args.ratingKey, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<PlexMetadata?> GetMetadataAsync(string ratingKey,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMetadataAsync),
            (Client: this, ratingKey: ratingKey, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMetadataAsync(args.ratingKey, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task RefreshMetadataAsync(string ratingKey,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RefreshMetadataAsync),
            (Client: this, ratingKey: ratingKey, cancellationToken: cancellationToken),
            static args => args.Client.CoreRefreshMetadataAsync(args.ratingKey, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<PlexHub>> SearchAsync(string query, int? sectionId = null, int? limit = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchAsync),
            (Client: this, query: query, sectionId: sectionId, limit: limit, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchAsync(args.query, args.sectionId, args.limit, args.cancellationToken), cancellationToken);
}
