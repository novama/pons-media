using System.ComponentModel.DataAnnotations;

namespace Pons.Omdb;

/// <summary>Connection settings for OMDb, captured when a client is constructed.</summary>
public sealed class OmdbOptions
{
    /// <summary>The default application configuration section.</summary>
    public const string SectionName = "Omdb";

    /// <summary>Gets or sets the required API key. Supply through secrets or application configuration.</summary>
    [Required(AllowEmptyStrings = false)]
    public string ApiKey { get; set; } = "";

    /// <summary>Gets or sets the HTTPS service root, preserving an optional proxy prefix.</summary>
    [Required]
    public Uri BaseAddress { get; set; } = new("https://www.omdbapi.com/");

    /// <summary>Gets or sets the positive response-body deadline; defaults to 30 seconds.</summary>
    public TimeSpan ResponseBodyTimeout { get; set; } = TimeSpan.FromSeconds(30);
}
