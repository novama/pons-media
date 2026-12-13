using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A Job response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrJob
{
    /// <summary>Gets the JobId value reported by Bazarr.</summary>
    [JsonPropertyName("job_id")]
    public int JobId { get; init; }

    /// <summary>Gets the JobName value reported by Bazarr.</summary>
    [JsonPropertyName("job_name")]
    public string? JobName { get; init; }

    /// <summary>Gets the Status value reported by Bazarr.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the LastRunTime value reported by Bazarr.</summary>
    [JsonPropertyName("last_run_time")]
    public string? LastRunTime { get; init; }

    /// <summary>Gets the compatibility boolean value; use ProgressState to distinguish unknown from false.</summary>
    [JsonIgnore]
    public bool IsProgress
    {
        get => ProgressState.GetValueOrDefault();
        init => ProgressState = value;
    }

    /// <summary>Gets the explicit provider value; omitted/null values remain unknown.</summary>
    [JsonPropertyName("is_progress")]
    public bool? ProgressState { get; init; }

    /// <summary>Gets whether the provider supplied a non-null IsProgress value.</summary>
    [JsonIgnore]
    public bool HasProgressValue => ProgressState.HasValue;

    /// <summary>Gets the IsSignalr value reported by Bazarr.</summary>
    [JsonPropertyName("is_signalr")]
    public bool IsSignalr { get; init; }

    /// <summary>Gets the ProgressValue value reported by Bazarr.</summary>
    [JsonPropertyName("progress_value")]
    public int ProgressValue { get; init; }

    /// <summary>Gets the ProgressMax value reported by Bazarr.</summary>
    [JsonPropertyName("progress_max")]
    public int ProgressMax { get; init; }

    /// <summary>Gets the ProgressMessage value reported by Bazarr.</summary>
    [JsonPropertyName("progress_message")]
    public string? ProgressMessage { get; init; }
}
