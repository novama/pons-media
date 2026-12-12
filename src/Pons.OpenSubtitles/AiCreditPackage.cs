namespace Pons.OpenSubtitles;

/// <summary>A credit package and its checkout link; listing it does not purchase credits.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiCreditPackage
{
    /// <summary>Gets the package name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the formatted price.</summary>
    public string? Value { get; init; }

    /// <summary>Gets the discount percentage.</summary>
    public int DiscountPercent { get; init; }

    /// <summary>Gets the checkout address.</summary>
    public Uri? CheckoutUrl { get; init; }

}
