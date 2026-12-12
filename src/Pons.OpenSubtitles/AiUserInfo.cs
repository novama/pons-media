namespace Pons.OpenSubtitles;

/// <summary>The authenticated AI account identity.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiUserInfo
{
    /// <summary>Gets the OpenSubtitles account id.</summary>
    public string? OsId { get; init; }

    /// <summary>Gets the account login.</summary>
    public string? OsLogin { get; init; }

}
