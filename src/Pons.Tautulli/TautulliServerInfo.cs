using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>ServerInfo data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliServerInfo
{
    /// <summary>Gets the Tautulli version.</summary>
    [JsonPropertyName("tautulli_version")]
    public string? Version { get; init; }

    /// <summary>Gets the installation type.</summary>
    [JsonPropertyName("tautulli_install_type")]
    public string? InstallType { get; init; }

    /// <summary>Gets the source branch.</summary>
    [JsonPropertyName("tautulli_branch")]
    public string? Branch { get; init; }

    /// <summary>Gets the source commit.</summary>
    [JsonPropertyName("tautulli_commit")]
    public string? Commit { get; init; }

    /// <summary>Gets the operating system.</summary>
    [JsonPropertyName("tautulli_platform")]
    public string? Platform { get; init; }

    /// <summary>Gets the operating-system release.</summary>
    [JsonPropertyName("tautulli_platform_release")]
    public string? PlatformRelease { get; init; }

    /// <summary>Gets the Python version.</summary>
    [JsonPropertyName("tautulli_python_version")]
    public string? PythonVersion { get; init; }
}
