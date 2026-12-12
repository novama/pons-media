using System.ComponentModel.DataAnnotations;

namespace Pons.Radarr;

/// <summary>Connection settings for a Radarr server.</summary>
/// <remarks>Configure before use. The client captures these settings at construction.</remarks>
public sealed class RadarrOptions
{
    /// <summary>The default configuration section name.</summary>
    public const string SectionName = "Radarr";

    /// <summary>Gets or sets the server root including any reverse-proxy prefix, without /api.</summary>
    [Required]
    public Uri? BaseAddress { get; set; }

    /// <summary>Gets or sets the API key. Supply through user secrets or environment configuration.</summary>
    [Required(AllowEmptyStrings = false)]
    public string ApiKey { get; set; } = "";

    /// <summary>Gets or sets the body deadline, separately from the HTTP pipeline timeout.</summary>
    public TimeSpan ResponseBodyTimeout { get; set; } = TimeSpan.FromSeconds(30);
}
