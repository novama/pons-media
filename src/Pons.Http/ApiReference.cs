namespace Pons.Http;

/// <summary>An official reference used to describe a client's API contract.</summary>
public sealed record ApiReference
{
    /// <summary>Gets the reference's descriptive title.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the official documentation or provider source address.</summary>
    public required Uri Address { get; init; }
}
