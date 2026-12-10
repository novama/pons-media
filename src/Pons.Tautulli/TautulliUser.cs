using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>User data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliUser
{
    /// <summary>Gets the Plex user identifier.</summary>
    [JsonPropertyName("user_id")]
    public string? UserId { get; init; }

    /// <summary>Gets the username.</summary>
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    /// <summary>Gets the account email when provided.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>Gets the avatar address.</summary>
    [JsonPropertyName("thumb")]
    public string? Thumb { get; init; }

    /// <summary>Gets whether the user is active.</summary>
    [JsonPropertyName("is_active")]
    public bool? IsActive { get; init; }

    /// <summary>Gets whether the user is an administrator.</summary>
    [JsonPropertyName("is_admin")]
    public bool? IsAdmin { get; init; }

    /// <summary>Gets whether the user is archived.</summary>
    [JsonPropertyName("is_archived")]
    public bool? IsArchived { get; init; }

    /// <summary>Gets whether this is a Plex Home user.</summary>
    [JsonPropertyName("is_home_user")]
    public bool? IsHomeUser { get; init; }

    /// <summary>Gets the shared Plex library identifiers.</summary>
    [JsonPropertyName("shared_libraries")]
    public IReadOnlyList<string> SharedLibraries { get => field ?? []; init; } = [];
}
