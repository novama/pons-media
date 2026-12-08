using System.Text.Json.Serialization;
using Pons.Plex.Serialization;

namespace Pons.Plex;

/// <summary>The setup of a Plex Media Server, from <c>GET /</c>.</summary>
public sealed record PlexServerInfo
{
    private readonly string? _machineIdentifier;

    /// <summary>Gets the name of the server.</summary>
    public string? FriendlyName { get; init; }

    /// <summary>Gets the unique id of the server.</summary>
    public string MachineIdentifier
    {
        get => _machineIdentifier ?? "";
        init => _machineIdentifier = value;
    }

    /// <summary>Gets the version of Plex Media Server.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the operating system, such as <c>Linux</c> or <c>Windows</c>.</summary>
    public string? Platform { get; init; }

    /// <summary>Gets the version of the operating system.</summary>
    public string? PlatformVersion { get; init; }

    /// <summary>Gets the country of the server, such as <c>usa</c>.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets a value indicating whether the server has several users.</summary>
    public bool Multiuser { get; init; }

    /// <summary>Gets a value indicating whether the server is signed in to Plex.</summary>
    public bool MyPlex { get; init; }

    /// <summary>Gets the sign-in state with Plex, such as <c>ok</c>.</summary>
    public string? MyPlexSigninState { get; init; }

    /// <summary>Gets a value indicating whether the owner has Plex Pass.</summary>
    public bool MyPlexSubscription { get; init; }

    /// <summary>Gets the number of video transcodes running.</summary>
    public int TranscoderActiveVideoSessions { get; init; }

    /// <summary>Gets when the server was last updated.</summary>
    [JsonConverter(typeof(UnixTimeConverter))]
    public DateTimeOffset? UpdatedAt { get; init; }
}
