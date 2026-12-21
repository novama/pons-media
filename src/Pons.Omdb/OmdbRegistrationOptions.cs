namespace Pons.Omdb;

/// <summary>Startup-only controls for registering the Omdb client.</summary>
/// <remarks>The registration callback runs immediately and its values are copied. This type is not
/// bound through IOptions or configuration reload; connection settings use OmdbOptions.</remarks>
public sealed class OmdbRegistrationOptions
{
    /// <summary>Gets or sets whether Pons adds its standard HTTP resilience pipeline. Defaults to true.</summary>
    /// <remarks>False skips only Pons's pipeline; application handlers, body deadlines, authentication,
    /// and operation diagnostics remain in effect.</remarks>
    public bool UseStandardResilience { get; set; } = true;
}
