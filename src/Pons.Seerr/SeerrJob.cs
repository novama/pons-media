using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>A recurring background-job snapshot reported by Seerr.</summary>
/// <remarks>Running is server-reported, not proof of global idleness. Some jobs have no running observer.
/// Run/cancel replies are immediate snapshots rather than completion acknowledgments.</remarks>
public sealed record SeerrJob
{
    /// <summary>Gets the opaque job identifier used by the job-management routes.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the provider job type without restricting future values.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the provider interval category without restricting future values.</summary>
    public string? Interval { get; init; }

    /// <summary>Gets the cron schedule when supplied.</summary>
    public string? CronSchedule { get; init; }

    /// <summary>Gets the next scheduled invocation time, which may be absent or null.</summary>
    public DateTimeOffset? NextExecutionTime { get; init; }

    /// <summary>Gets the server's running flag; omitted/null remains unknown. False can be a provider fallback.</summary>
    public bool? Running { get; init; }

    /// <summary>Gets or sets additional provider fields; they may contain private operational details.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
