namespace Pons.Tmdb;

/// <summary>The kind of a movie release, as TMDB numbers them.</summary>
public enum TmdbReleaseType
{
    /// <summary>Not given.</summary>
    None = 0,

    /// <summary>A premiere, such as at a festival.</summary>
    Premiere = 1,

    /// <summary>A limited theatrical release.</summary>
    TheatricalLimited = 2,

    /// <summary>A theatrical release.</summary>
    Theatrical = 3,

    /// <summary>A digital release.</summary>
    Digital = 4,

    /// <summary>A physical release, such as DVD or Blu-ray.</summary>
    Physical = 5,

    /// <summary>A television broadcast.</summary>
    TV = 6,
}
