using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>A provider command snapshot, distinct from download-queue activity.</summary>
/// <remarks>Snapshots are not leases. Concurrent server work and command retention affect later reads.</remarks>
public sealed record RadarrCommand
{
    /// <summary>Gets the provider command identifier; missing identifiers remain unknown.</summary>
    public int? Id { get; init; }

    /// <summary>Gets the machine command name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the display command name.</summary>
    public string? CommandName { get; init; }

    /// <summary>Gets the provider state verbatim; missing or unknown is not idle or complete.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the provider result independently of the command state.</summary>
    public string? Result { get; init; }

    /// <summary>Gets the provider progress message, which may contain private paths.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the queued timestamp when supplied.</summary>
    public DateTimeOffset? Queued { get; init; }

    /// <summary>Gets the start timestamp when supplied.</summary>
    public DateTimeOffset? Started { get; init; }

    /// <summary>Gets the end timestamp when supplied.</summary>
    public DateTimeOffset? Ended { get; init; }

    /// <summary>Gets the server-formatted duration.</summary>
    public string? Duration { get; init; }

    /// <summary>Gets the command payload, which may contain private provider data.</summary>
    public JsonElement? Body { get; init; }

    /// <summary>Gets or sets additional provider fields; do not log snapshots indiscriminately.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
