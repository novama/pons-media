namespace Pons.Radarr.Serialization;

internal sealed record RadarrAddMoviePayload(int TmdbId, string Title, int QualityProfileId, string RootFolderPath,
    bool Monitored, string MinimumAvailability, int[] Tags, RadarrAddMoviePayload.AddSettings AddOptions)
{
    internal sealed record AddSettings(bool SearchForMovie);
}
