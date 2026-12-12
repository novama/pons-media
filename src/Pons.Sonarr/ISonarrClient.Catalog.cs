namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Reads releases or episodes in a calendar range.</summary>
    /// <param name="query">Optional filters; null leaves date selection to the server.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<SonarrEpisode>> GetCalendarAsync(SonarrCalendarQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads filesystem capacity without changing files.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<SonarrDiskSpace>> GetDiskSpaceAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads custom-format definitions and matching specifications.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<SonarrCustomFormat>> GetCustomFormatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads quality identities and file-size limits.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<SonarrQualityDefinition>> GetQualityDefinitionsAsync(CancellationToken cancellationToken = default);

}
