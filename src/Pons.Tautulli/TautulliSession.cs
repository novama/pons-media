using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>Session data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliSession
{
    /// <summary>Gets the Plex media identifier.</summary>
    [JsonPropertyName("rating_key")]
    public string? RatingKey { get; init; }

    /// <summary>Gets the media title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the full media title.</summary>
    [JsonPropertyName("full_title")]
    public string? FullTitle { get; init; }

    /// <summary>Gets the series or artist title.</summary>
    [JsonPropertyName("grandparent_title")]
    public string? GrandparentTitle { get; init; }

    /// <summary>Gets the server-defined media type.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets the session key.</summary>
    [JsonPropertyName("session_key")]
    public string? SessionKey { get; init; }

    /// <summary>Gets the session identifier.</summary>
    [JsonPropertyName("session_id")]
    public string? SessionId { get; init; }

    /// <summary>Gets the Plex user identifier.</summary>
    [JsonPropertyName("user_id")]
    public string? UserId { get; init; }

    /// <summary>Gets the username.</summary>
    [JsonPropertyName("user")]
    public string? User { get; init; }

    /// <summary>Gets the display name.</summary>
    [JsonPropertyName("friendly_name")]
    public string? FriendlyName { get; init; }

    /// <summary>Gets the playback device.</summary>
    [JsonPropertyName("player")]
    public string? Player { get; init; }

    /// <summary>Gets the client platform.</summary>
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    /// <summary>Gets the playback state.</summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>Gets the server-defined playback decision.</summary>
    [JsonPropertyName("transcode_decision")]
    public string? TranscodeDecision { get; init; }

    /// <summary>Gets the session bandwidth reported by the server.</summary>
    [JsonPropertyName("bandwidth")]
    public long? Bandwidth { get; init; }

    /// <summary>Gets the media duration in milliseconds.</summary>
    [JsonPropertyName("duration")]
    public long? DurationMilliseconds { get; init; }

    /// <summary>Gets the playback offset in milliseconds.</summary>
    [JsonPropertyName("view_offset")]
    public long? ViewOffsetMilliseconds { get; init; }
}
