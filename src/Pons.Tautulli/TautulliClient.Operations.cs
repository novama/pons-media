namespace Pons.Tautulli;

public sealed partial class TautulliClient
{
    /// <inheritdoc />
    public Task<TautulliServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetServerInfoAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetServerInfoAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TautulliActivity> GetActivityAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetActivityAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetActivityAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TautulliHistory> GetHistoryAsync(TautulliHistoryQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistoryAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistoryAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TautulliLibrary>> GetLibrariesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLibrariesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLibrariesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TautulliUser>> GetUsersAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUsersAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUsersAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TautulliRecentlyAdded> GetRecentlyAddedAsync(int start = 0, int count = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRecentlyAddedAsync),
            (Client: this, start: start, count: count, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRecentlyAddedAsync(args.start, args.count, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TautulliMediaItem> GetMetadataAsync(string ratingKey,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMetadataAsync),
            (Client: this, ratingKey: ratingKey, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMetadataAsync(args.ratingKey, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TautulliWatchTimeStats>> GetLibraryWatchTimeStatsAsync(string sectionId, int? days = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLibraryWatchTimeStatsAsync),
            (Client: this, sectionId: sectionId, days: days, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLibraryWatchTimeStatsAsync(args.sectionId, args.days, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TautulliWatchTimeStats>> GetUserWatchTimeStatsAsync(string userId, int? days = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUserWatchTimeStatsAsync),
            (Client: this, userId: userId, days: days, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUserWatchTimeStatsAsync(args.userId, args.days, args.cancellationToken), cancellationToken);
}
