using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>HistoryItem data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliHistoryItem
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

    /// <summary>Gets the history row identifier; active sessions may not have one.</summary>
    [JsonPropertyName("row_id")]
    public long? RowId { get; init; }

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

    /// <summary>Gets the playback decision.</summary>
    [JsonPropertyName("transcode_decision")]
    public string? TranscodeDecision { get; init; }

    /// <summary>Gets the event timestamp as Unix seconds.</summary>
    [JsonPropertyName("date")]
    public long? DateUnixSeconds { get; init; }

    /// <summary>Gets the playback start as Unix seconds.</summary>
    [JsonPropertyName("started")]
    public long? StartedUnixSeconds { get; init; }

    /// <summary>Gets the playback stop as Unix seconds; zero may indicate an active session.</summary>
    [JsonPropertyName("stopped")]
    public long? StoppedUnixSeconds { get; init; }

    /// <summary>Gets the played duration in seconds.</summary>
    [JsonPropertyName("play_duration")]
    public long? PlayDurationSeconds { get; init; }

    /// <summary>Gets the watched indicator from zero to one, including fractional progress values.</summary>
    [JsonPropertyName("watched_status")]
    public double? WatchedStatus { get; init; }

    /// <summary>Gets whether the user is archived.</summary>
    [JsonPropertyName("user_is_archived")]
    public bool? UserIsArchived { get; init; }

    /// <summary>Gets whether the library is archived.</summary>
    [JsonPropertyName("library_is_archived")]
    public bool? LibraryIsArchived { get; init; }
}
