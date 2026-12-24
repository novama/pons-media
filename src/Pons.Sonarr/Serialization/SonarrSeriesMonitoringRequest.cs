namespace Pons.Sonarr.Serialization;

internal sealed record SonarrSeriesMonitoringRequest(int[] SeriesIds, bool Monitored);
