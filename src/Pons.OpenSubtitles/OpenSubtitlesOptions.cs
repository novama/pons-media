using System.ComponentModel.DataAnnotations;

namespace Pons.OpenSubtitles;

/// <summary>Settings of the OpenSubtitles client.</summary>
/// <remarks>The key and the password come from user secrets or the environment, never from a file in the repository.</remarks>
public sealed class OpenSubtitlesOptions
{
    /// <summary>Gets or sets the API key of the application, from the developer's profile on opensubtitles.com.</summary>
    [Required(AllowEmptyStrings = false)]
    public string ApiKey { get; set; } = "";

    /// <summary>
    ///     Gets or sets the user name of the account whose download quota is used. Without it, downloads count
    ///     against the small quota of the IP address.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>Gets or sets the password of the account; supply both account credentials or leave both empty.</summary>
    public string? Password { get; set; }

    /// <summary>Gets or sets the absolute HTTP(S) API base address; the login may move it (VIP accounts).</summary>
    [Required]
    public Uri BaseAddress { get; set; } = new("https://api.opensubtitles.com/api/v1/");

    /// <summary>Gets or sets the deadline for reading a response body, including a subtitle file.</summary>
    /// <remarks>Defaults to 30 seconds. Must be positive and at most 4294967294 milliseconds.</remarks>
    public TimeSpan ResponseBodyTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    ///     Gets or sets the <c>User-Agent</c> of the application using this client, which the API asks to be
    ///     <c>&lt;app name&gt; v&lt;version&gt;</c>, such as <c>MyApp v1.2.0</c>. Required.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string UserAgent { get; set; } = "";

    /// <summary>
    ///     Gets or sets the shortest time between two requests of this client. The API allows about 5 requests per
    ///     second per IP address.
    /// </summary>
    public TimeSpan MinRequestInterval { get; set; } = TimeSpan.FromMilliseconds(250);

    /// <summary>Gets whether a user name and a password are set.</summary>
    public bool HasAccount => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrEmpty(Password);
}
