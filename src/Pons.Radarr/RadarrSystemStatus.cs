namespace Pons.Radarr;

/// <summary>A SystemStatus response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrSystemStatus
{
    /// <summary>Gets the AppName value reported by Radarr.</summary>
    public string? AppName { get; init; }

    /// <summary>Gets the InstanceName value reported by Radarr.</summary>
    public string? InstanceName { get; init; }

    /// <summary>Gets the Version value reported by Radarr.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the Branch value reported by Radarr.</summary>
    public string? Branch { get; init; }

    /// <summary>Gets the OsName value reported by Radarr.</summary>
    public string? OsName { get; init; }

    /// <summary>Gets the OsVersion value reported by Radarr.</summary>
    public string? OsVersion { get; init; }

    /// <summary>Gets the IsDocker value reported by Radarr.</summary>
    public bool IsDocker { get; init; }

    /// <summary>Gets the IsLinux value reported by Radarr.</summary>
    public bool IsLinux { get; init; }

    /// <summary>Gets the IsOsx value reported by Radarr.</summary>
    public bool IsOsx { get; init; }

    /// <summary>Gets the IsWindows value reported by Radarr.</summary>
    public bool IsWindows { get; init; }

    /// <summary>Gets the StartTime value reported by Radarr.</summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>Gets the UrlBase value reported by Radarr.</summary>
    public string? UrlBase { get; init; }
}
