using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>Where the images are and in what sizes.</summary>
public sealed record TmdbImageConfiguration
{
    private readonly IReadOnlyList<string>? _posterSizes;
    private readonly IReadOnlyList<string>? _backdropSizes;
    private readonly IReadOnlyList<string>? _logoSizes;
    private readonly IReadOnlyList<string>? _stillSizes;
    private readonly IReadOnlyList<string>? _profileSizes;

    /// <summary>Gets the HTTPS address the image paths are relative to, such as <c>https://image.tmdb.org/t/p/</c>.</summary>
    public Uri? SecureBaseUrl { get; init; }

    /// <summary>Gets the poster sizes, such as <c>w500</c> and <c>original</c>.</summary>
    public IReadOnlyList<string> PosterSizes
    {
        get => _posterSizes ?? [];
        init => _posterSizes = value;
    }

    /// <summary>Gets the backdrop sizes.</summary>
    public IReadOnlyList<string> BackdropSizes
    {
        get => _backdropSizes ?? [];
        init => _backdropSizes = value;
    }

    /// <summary>Gets the logo sizes.</summary>
    public IReadOnlyList<string> LogoSizes
    {
        get => _logoSizes ?? [];
        init => _logoSizes = value;
    }

    /// <summary>Gets the episode still sizes.</summary>
    public IReadOnlyList<string> StillSizes
    {
        get => _stillSizes ?? [];
        init => _stillSizes = value;
    }

    /// <summary>Gets the profile picture sizes.</summary>
    public IReadOnlyList<string> ProfileSizes
    {
        get => _profileSizes ?? [];
        init => _profileSizes = value;
    }

    /// <summary>Builds the address of an image.</summary>
    /// <param name="filePath">The image path, such as <see cref="TmdbMovie.PosterPath" />.</param>
    /// <param name="size">One of the sizes of this configuration, such as <c>w500</c>; <c>original</c> by default.</param>
    /// <returns>The address of the image.</returns>
    /// <exception cref="InvalidOperationException">The configuration has no <see cref="SecureBaseUrl" />.</exception>
    public Uri ImageUrl(string filePath, string size = "original")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(size);
        var baseUrl = SecureBaseUrl ?? throw new InvalidOperationException("The TMDB configuration has no secure_base_url.");
        var root = baseUrl.AbsoluteUri.EndsWith('/') ? baseUrl : new Uri(baseUrl.AbsoluteUri + "/");
        return new Uri(root, size.Trim('/') + "/" + filePath.TrimStart('/'));
    }

    /// <summary>Gets the base url value.</summary>
    [JsonPropertyName("base_url")]
    public string? BaseUrl { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
