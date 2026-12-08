namespace Pons.Tmdb;

/// <summary>The configuration of the API: where the images are.</summary>
public sealed record TmdbConfiguration
{
    private readonly TmdbImageConfiguration? _images;

    /// <summary>Gets where the images are and in what sizes.</summary>
    public TmdbImageConfiguration Images
    {
        get => _images ?? new TmdbImageConfiguration();
        init => _images = value;
    }
}
