namespace Pons.Omdb;

/// <summary>Optional details requested when looking up an IMDb ID.</summary>
public sealed record OmdbDetailsQuery
{
    /// <summary>Gets the requested synopsis length; defaults to short.</summary>
    public OmdbPlot Plot { get; init; }
}
