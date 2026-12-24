namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Sets monitoring on one series.</summary>
    /// <remarks>Changes the series flag only. After an uncertain outcome, read the series before retrying.</remarks>
    Task<SonarrSeries> SetSeriesMonitoredAsync(int seriesId, bool monitored,
        CancellationToken cancellationToken = default) =>
        Task.FromException<SonarrSeries>(new NotSupportedException("This client does not support series monitoring."));
}
