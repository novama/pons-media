using System.ComponentModel.DataAnnotations;

namespace Pons.Tmdb;

/// <summary>Settings of the TMDB client.</summary>
public sealed class TmdbOptions
{
    /// <summary>
    ///     Gets or sets the API Read Access Token, sent as a Bearer token. It comes from user secrets or the
    ///     environment, never from a file in the repository.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string AccessToken { get; set; } = "";

    /// <summary>Gets or sets the absolute HTTP(S) base address of the API, without a query or fragment.</summary>
    [Required]
    public Uri BaseAddress { get; set; } = new("https://api.themoviedb.org/3/");

    /// <summary>Gets or sets the deadline for reading a response body, separately from the HTTP pipeline timeout.</summary>
    /// <remarks>Defaults to 30 seconds. Must be positive and at most 4294967294 milliseconds.</remarks>
    public TimeSpan ResponseBodyTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    ///     Gets or sets the language of titles, such as <c>en-US</c> or <c>es-MX</c>. Empty uses the API default
    ///     (<c>en-US</c>).
    /// </summary>
    public string? Language { get; set; }
}
