using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A scheduler task snapshot, separate from progress jobs.</summary>
/// <remarks>Unknown running state is not idle. Display times have no inferred timezone or execution lease.</remarks>
public sealed record BazarrScheduledTask
{
    /// <summary>Gets the scheduler's textual task identifier.</summary>
    [JsonPropertyName("job_id")]
    public string? JobId { get; init; }

    /// <summary>Gets whether the task is running; omitted/null values remain unknown.</summary>
    [JsonPropertyName("job_running")]
    public bool? IsRunning { get; init; }

    /// <summary>Gets the task name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the server-formatted interval.</summary>
    public string? Interval { get; init; }

    /// <summary>Gets the server-formatted next-run description.</summary>
    [JsonPropertyName("next_run_in")]
    public string? NextRunIn { get; init; }

    /// <summary>Gets the server-formatted next-run time.</summary>
    [JsonPropertyName("next_run_time")]
    public string? NextRunTime { get; init; }
}
