namespace Pons.Plex;

/// <summary>Describes the operations supported by the Plex client.</summary>
public interface IPlexClient
{
    /// <summary>Gets the identity of the server: its unique id and version. Also a quick check of the connection.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The identity.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    Task<PlexIdentity> GetIdentityAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the setup of the server: name, version, platform, sign-in state.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The setup.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    Task<PlexServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the library sections with their folders.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The sections.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    Task<IReadOnlyList<PlexLibrarySection>> GetLibrarySectionsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Starts a scan of a library section for new, changed or removed files: of the whole section, or only of one
    ///     folder of it. The scan runs on the server after this call returns.
    /// </summary>
    /// <param name="sectionId">The <see cref="PlexLibrarySection.Id" />.</param>
    /// <param name="path">
    ///     A folder of the section, as the server sees it, to scan only that folder (much faster in a large
    ///     library); <see langword="null" /> scans the whole section.
    /// </param>
    /// <param name="force">Whether to refresh the metadata of every item even when its files did not change.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the server accepted the scan.</returns>
    /// <exception cref="PlexException">The server refused it, such as for an unknown section (404).</exception>
    Task RefreshSectionAsync(int sectionId, string? path = null, bool force = false,
        CancellationToken cancellationToken = default);

    /// <summary>Cancels the scan of a library section.</summary>
    /// <param name="sectionId">The <see cref="PlexLibrarySection.Id" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the server accepted the cancellation.</returns>
    /// <exception cref="PlexException">The server refused it.</exception>
    Task CancelSectionRefreshAsync(int sectionId, CancellationToken cancellationToken = default);

    /// <summary>Gets the items of a library section, one page at a time.</summary>
    /// <param name="sectionId">The <see cref="PlexLibrarySection.Id" />.</param>
    /// <param name="start">The index of the first item, from 0.</param>
    /// <param name="size">The number of items to get.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The page; empty when the section does not exist.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    Task<PlexPage<PlexMetadata>> GetSectionItemsAsync(int sectionId, int start = 0, int size = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Lists a page of section items with optional external catalog ids and a video-type filter.</summary>
    /// <param name="sectionId">The nonnegative library section id.</param>
    /// <param name="query">The page and optional response filters.</param>
    /// <param name="cancellationToken">Cancels the request and response reading.</param>
    /// <returns>The page; empty for an unknown section.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    /// <exception cref="NotSupportedException">This implementation does not support filtered listings.</exception>
    /// <remarks>Older custom implementations must implement this method to support it.</remarks>
    Task<PlexPage<PlexMetadata>> QuerySectionItemsAsync(int sectionId, PlexSectionItemsQuery query,
        CancellationToken cancellationToken = default) =>
        Task.FromException<PlexPage<PlexMetadata>>(new NotSupportedException("This Plex client does not support filtered section listings."));

    /// <summary>Lists a page of direct children: seasons of a show or episodes of a season.</summary>
    /// <param name="ratingKey">The nonempty item key.</param>
    /// <param name="query">The page and catalog-id options; null uses their defaults.</param>
    /// <param name="cancellationToken">Cancels the request and response reading.</param>
    /// <returns>The page; empty for an unknown item or an item without children.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    /// <exception cref="NotSupportedException">This implementation does not support child listings.</exception>
    Task<PlexPage<PlexMetadata>> GetChildrenAsync(string ratingKey, PlexItemsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        Task.FromException<PlexPage<PlexMetadata>>(new NotSupportedException("This Plex client does not support child listings."));

    /// <summary>Lists a page of all leaves below an item, such as every episode of a show.</summary>
    /// <param name="ratingKey">The nonempty item key.</param>
    /// <param name="query">The page and catalog-id options; null uses their defaults.</param>
    /// <param name="cancellationToken">Cancels the request and response reading.</param>
    /// <returns>One page, not the complete enumeration; empty for an unknown item or no leaves.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    /// <exception cref="NotSupportedException">This implementation does not support leaf listings.</exception>
    Task<PlexPage<PlexMetadata>> GetAllLeavesAsync(string ratingKey, PlexItemsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        Task.FromException<PlexPage<PlexMetadata>>(new NotSupportedException("This Plex client does not support leaf listings."));

    /// <summary>Gets an item with its details, external ids, people and files.</summary>
    /// <param name="ratingKey">The <see cref="PlexMetadata.RatingKey" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The item, or <see langword="null" /> when it does not exist.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    Task<PlexMetadata?> GetMetadataAsync(string ratingKey, CancellationToken cancellationToken = default);

    /// <summary>Asks the server to refresh the metadata of an item from its agent. It runs after this call returns.</summary>
    /// <param name="ratingKey">The <see cref="PlexMetadata.RatingKey" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the server accepted the refresh.</returns>
    /// <exception cref="PlexException">The server refused it, such as for an unknown item (404).</exception>
    Task RefreshMetadataAsync(string ratingKey, CancellationToken cancellationToken = default);

    /// <summary>Searches every library section, or one, and groups the results by kind (movies, shows, episodes...).</summary>
    /// <param name="query">The text to search.</param>
    /// <param name="sectionId">A section to search in; every section when <see langword="null" />.</param>
    /// <param name="limit">The most items per kind.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The hubs, best results first; empty when nothing matches.</returns>
    /// <exception cref="PlexException">The server answered with an error.</exception>
    Task<IReadOnlyList<PlexHub>> SearchAsync(string query, int? sectionId = null, int? limit = null,
        CancellationToken cancellationToken = default);
}
