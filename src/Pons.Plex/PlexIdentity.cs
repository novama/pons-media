namespace Pons.Plex;

/// <summary>The identity of a Plex Media Server, from <c>GET /identity</c>.</summary>
public sealed record PlexIdentity
{
    private readonly string? _machineIdentifier;

    /// <summary>Gets the unique id of the server.</summary>
    public string MachineIdentifier
    {
        get => _machineIdentifier ?? "";
        init => _machineIdentifier = value;
    }

    /// <summary>Gets the version of Plex Media Server, such as <c>1.40.2.8395-c67dce28e</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets a value indicating whether the server is claimed by a Plex account.</summary>
    public bool Claimed { get; init; }
}
