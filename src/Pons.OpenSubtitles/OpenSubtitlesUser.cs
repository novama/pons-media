namespace Pons.OpenSubtitles;

/// <summary>The account that logged in, as the login answers it.</summary>
public sealed record OpenSubtitlesUser
{
    /// <summary>Gets the allowed translation count when supplied at login.</summary>
    public int? AllowedTranslations { get; init; }

    /// <summary>Gets whether the account has the browser extension installed.</summary>
    public bool ExtInstalled { get; init; }

    /// <summary>Gets the user id.</summary>
    public int UserId { get; init; }

    /// <summary>Gets the level, such as <c>Sub leecher</c> or <c>VIP Member</c>.</summary>
    public string? Level { get; init; }

    /// <summary>Gets the downloads allowed per day.</summary>
    public int? AllowedDownloads { get; init; }

    /// <summary>Gets a value indicating whether the account is VIP.</summary>
    public bool Vip { get; init; }
}
