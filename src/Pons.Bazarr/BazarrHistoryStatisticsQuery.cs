namespace Pons.Bazarr;

/// <summary>Optional filters for subtitle-history statistics.</summary>
/// <remarks>Omitted fields use server defaults: month and All. Values apply to one read request.</remarks>
public sealed record BazarrHistoryStatisticsQuery
{
    /// <summary>Gets week, month, trimester or year; null uses the server default.</summary>
    public string? TimeFrame { get; init; }

    /// <summary>Gets a server action code or All; null uses the server default.</summary>
    public string? Action { get; init; }

    /// <summary>Gets a provider name or All; null uses the server default.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the server language filter or All; null uses the server default.</summary>
    public string? Language { get; init; }
}
