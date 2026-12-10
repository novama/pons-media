namespace Pons.Bazarr;

/// <summary>Paging and filters for page reads.</summary>
/// <remarks>Do not mutate supplied collections while a request or enumeration is running.</remarks>
public sealed record BazarrPageQuery
{
    /// <summary>Gets the zero-based paging offset.</summary>
    public int Start { get; init; }

    /// <summary>Gets the positive page length.</summary>
    public int Length { get; init; } = 50;
}
