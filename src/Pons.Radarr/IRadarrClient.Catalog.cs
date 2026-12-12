namespace Pons.Radarr;

public partial interface IRadarrClient
{
    /// <summary>Reads releases or episodes in a calendar range.</summary>
    /// <param name="query">Optional filters; null leaves date selection to the server.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<RadarrMovie>> GetCalendarAsync(RadarrCalendarQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads filesystem capacity without changing files.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<RadarrDiskSpace>> GetDiskSpaceAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads custom-format definitions and matching specifications.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<RadarrCustomFormat>> GetCustomFormatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads quality identities and file-size limits.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server response. These operations do not change remote media or settings.</returns>
    Task<IReadOnlyList<RadarrQualityDefinition>> GetQualityDefinitionsAsync(CancellationToken cancellationToken = default);

}
