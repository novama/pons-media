namespace Pons.Seerr;

/// <summary>Explicit create request parameters for Seerr.</summary>
/// <remarks>Do not mutate supplied collections during a call. Omitted optional values retain server defaults.</remarks>
public sealed record SeerrCreateRequest
{
    /// <summary>Gets the media type (movie or tv for mutations).</summary>
    public required string MediaType { get; init; }

    /// <summary>Gets the TMDb identifier.</summary>
    public required int MediaId { get; init; }

    /// <summary>Gets the TvdbId parameter.</summary>
    public int? TvdbId { get; init; }

    /// <summary>Gets the TV season selection, including season zero for specials.</summary>
    public SeerrSeasonSelection? Seasons { get; init; }

    /// <summary>Gets the Is4k parameter.</summary>
    public bool? Is4k { get; init; }

    /// <summary>Gets the optional zero-based Seerr service ID.</summary>
    public int? ServerId { get; init; }

    /// <summary>Gets the ProfileId parameter.</summary>
    public int? ProfileId { get; init; }

    /// <summary>Gets the RootFolder parameter.</summary>
    public string? RootFolder { get; init; }

    /// <summary>Gets the LanguageProfileId parameter.</summary>
    public int? LanguageProfileId { get; init; }

    /// <summary>Gets the UserId parameter.</summary>
    public int? UserId { get; init; }

    /// <summary>Gets the IgnoreQuota parameter.</summary>
    public bool? IgnoreQuota { get; init; }
}
