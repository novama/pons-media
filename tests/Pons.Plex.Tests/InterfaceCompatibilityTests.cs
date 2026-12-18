namespace Pons.Plex.Tests;

public sealed class InterfaceCompatibilityTests
{
    [Fact]
    public async Task ExistingCustomImplementation_StillWorks_AndRejectsUnsupportedNewOperations()
    {
        IPlexClient client = new ExistingImplementation();
        var token = TestContext.Current.CancellationToken;

        (await client.GetSectionItemsAsync(1, cancellationToken: token)).Items.ShouldBeEmpty();
        await Should.ThrowAsync<NotSupportedException>(() => client.QuerySectionItemsAsync(1, new(), token));
        await Should.ThrowAsync<NotSupportedException>(() => client.GetChildrenAsync("1", cancellationToken: token));
        await Should.ThrowAsync<NotSupportedException>(() => client.GetAllLeavesAsync("1", cancellationToken: token));
    }

    // Deliberately implements only the 1.2.0 interface surface.
    private sealed class ExistingImplementation : IPlexClient
    {
        public Task<PlexIdentity> GetIdentityAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<PlexServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<PlexLibrarySection>> GetLibrarySectionsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task RefreshSectionAsync(int sectionId, string? path = null, bool force = false, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task CancelSectionRefreshAsync(int sectionId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<PlexPage<PlexMetadata>> GetSectionItemsAsync(int sectionId, int start = 0, int size = 50, CancellationToken cancellationToken = default) => Task.FromResult(new PlexPage<PlexMetadata>());
        public Task<PlexMetadata?> GetMetadataAsync(string ratingKey, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task RefreshMetadataAsync(string ratingKey, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<PlexHub>> SearchAsync(string query, int? sectionId = null, int? limit = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
