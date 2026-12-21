namespace Pons.Radarr;

/// <summary>Settings for adding a movie to Radarr.</summary>
public sealed record RadarrAddMovieRequest
{
    /// <summary>Gets the positive external catalog ID.</summary>
    public required int TmdbId { get; init; }

    /// <summary>Gets the catalog title.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the positive quality profile ID.</summary>
    public required int QualityProfileId { get; init; }

    /// <summary>Gets the root folder on the provider server.</summary>
    public required string RootFolderPath { get; init; }

    /// <summary>Gets whether the provider should monitor the media.</summary>
    public bool Monitored { get; init; } = true;

    /// <summary>Gets the earliest availability: announced, inCinemas or released.</summary>
    public string MinimumAvailability { get; init; } = "released";

    /// <summary>Gets the distinct positive tag IDs.</summary>
    public IReadOnlyList<int> Tags { get => field ?? []; init; } = [];

    /// <summary>Gets whether to explicitly start a search after adding the media.</summary>
    public bool SearchForMovie { get; init; }
}
