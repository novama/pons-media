namespace Pons.Plex;

/// <summary>The video metadata kinds supported by section-item queries.</summary>
public enum PlexMetadataType
{
    /// <summary>A movie.</summary>
    Movie = 1,
    /// <summary>A television show.</summary>
    Show = 2,
    /// <summary>A season of a show.</summary>
    Season = 3,
    /// <summary>An episode of a show.</summary>
    Episode = 4,
}
