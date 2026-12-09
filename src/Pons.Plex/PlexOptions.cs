using System.ComponentModel.DataAnnotations;

namespace Pons.Plex;

/// <summary>Settings of the Plex Media Server client.</summary>
/// <remarks>The token comes from user secrets or the environment, never from a file in the repository.</remarks>
public sealed class PlexOptions
{
    /// <summary>
    ///     Gets or sets the address of the server, such as <c>http://192.168.1.10:32400/</c> or its
    ///     <c>https://….plex.direct:32400/</c> address.
    /// </summary>
    [Required]
    public Uri? BaseAddress { get; set; }

    /// <summary>Gets or sets the deadline for reading a response body, separately from the HTTP pipeline timeout.</summary>
    /// <remarks>Defaults to 30 seconds. Must be positive and at most 4294967294 milliseconds.</remarks>
    public TimeSpan ResponseBodyTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    ///     Gets or sets the Plex token (<c>X-Plex-Token</c>) of an account with access to the server, or of the server
    ///     owner for calls that change the server, such as a library refresh.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string Token { get; set; } = "";

    /// <summary>
    ///     Gets or sets the unique id of this installation of the application (<c>X-Plex-Client-Identifier</c>), such
    ///     as a GUID generated once and kept. Required.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string ClientIdentifier { get; set; } = "";

    /// <summary>Gets or sets the name of the application (<c>X-Plex-Product</c>), such as <c>MyApp</c>. Required.</summary>
    [Required(AllowEmptyStrings = false)]
    public string Product { get; set; } = "";

    /// <summary>Gets or sets the version of the application (<c>X-Plex-Version</c>), such as <c>1.2.0</c>.</summary>
    public string? Version { get; set; }
}
