namespace Pons.Sonarr.Serialization;

internal sealed record SonarrAddSeriesPayload(int TvdbId, string Title, int QualityProfileId, string RootFolderPath,
    bool Monitored, string MonitorNewItems, string SeriesType, bool SeasonFolder, int[] Tags, SonarrAddSeriesPayload.AddSettings AddOptions)
{
    internal sealed record AddSettings(string Monitor, bool SearchForMissingEpisodes);
}
