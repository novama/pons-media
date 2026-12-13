namespace Pons.Bazarr;

public partial interface IBazarrClient
{
    /// <summary>Reads only whitelisted nonsecret coordination flags from system settings.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>Nullable movie/episode monitoring and integration flags, without raw settings or credentials.</returns>
    Task<BazarrCoordinationSettings> GetCoordinationSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads scheduler task execution snapshots, separately from progress jobs.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The task array; missing/null running values remain unknown rather than false.</returns>
    Task<IReadOnlyList<BazarrScheduledTask>> GetScheduledTasksAsync(CancellationToken cancellationToken = default);
}
