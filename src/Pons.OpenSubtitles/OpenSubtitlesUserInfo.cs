namespace Pons.OpenSubtitles;

/// <summary>The account and its download quota today, from <c>GET /infos/user</c>.</summary>
public sealed record OpenSubtitlesUserInfo
{
    /// <summary>Gets whether the account has the browser extension installed.</summary>
    public bool ExtInstalled { get; init; }

    /// <summary>Gets the user id.</summary>
    public int UserId { get; init; }

    /// <summary>Gets the user name.</summary>
    public string? Username { get; init; }

    /// <summary>Gets the level, such as <c>Sub leecher</c> or <c>VIP Member</c>.</summary>
    public string? Level { get; init; }

    /// <summary>Gets a value indicating whether the account is VIP.</summary>
    public bool Vip { get; init; }

    /// <summary>Gets the downloads allowed per day.</summary>
    public int AllowedDownloads { get; init; }

    /// <summary>Gets the downloads counted in the current period.</summary>
    public int DownloadsCount { get; init; }

    /// <summary>Gets the downloads left in the current period.</summary>
    public int RemainingDownloads { get; init; }

    /// <summary>Gets when the quota is renewed.</summary>
    public DateTimeOffset? ResetTimeUtc { get; init; }
}
