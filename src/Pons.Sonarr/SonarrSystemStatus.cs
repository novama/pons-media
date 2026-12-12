namespace Pons.Sonarr;

/// <summary>A SystemStatus response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrSystemStatus
{
    /// <summary>Gets the AppName value reported by Sonarr.</summary>
    public string? AppName { get; init; }

    /// <summary>Gets the InstanceName value reported by Sonarr.</summary>
    public string? InstanceName { get; init; }

    /// <summary>Gets the Version value reported by Sonarr.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the Branch value reported by Sonarr.</summary>
    public string? Branch { get; init; }

    /// <summary>Gets the OsName value reported by Sonarr.</summary>
    public string? OsName { get; init; }

    /// <summary>Gets the OsVersion value reported by Sonarr.</summary>
    public string? OsVersion { get; init; }

    /// <summary>Gets the IsDocker value reported by Sonarr.</summary>
    public bool IsDocker { get; init; }

    /// <summary>Gets the IsLinux value reported by Sonarr.</summary>
    public bool IsLinux { get; init; }

    /// <summary>Gets the IsOsx value reported by Sonarr.</summary>
    public bool IsOsx { get; init; }

    /// <summary>Gets the IsWindows value reported by Sonarr.</summary>
    public bool IsWindows { get; init; }

    /// <summary>Gets the StartTime value reported by Sonarr.</summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>Gets the UrlBase value reported by Sonarr.</summary>
    public string? UrlBase { get; init; }
}
