namespace Pons.OpenSubtitles;

/// <summary>The credit balance of the authenticated account.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiCredits
{
    /// <summary>Gets the available credits.</summary>
    public int Credits { get; init; }

}
