using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The cast and crew of a movie or series.</summary>
public sealed record TmdbCredits
{
    private readonly IReadOnlyList<TmdbCastMember>? _cast;
    private readonly IReadOnlyList<TmdbCrewMember>? _crew;

    /// <summary>Gets the cast, in billing order.</summary>
    public IReadOnlyList<TmdbCastMember> Cast
    {
        get => _cast ?? [];
        init => _cast = value;
    }

    /// <summary>Gets the crew.</summary>
    public IReadOnlyList<TmdbCrewMember> Crew
    {
        get => _crew ?? [];
        init => _crew = value;
    }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the guest stars value.</summary>
    [JsonPropertyName("guest_stars")]
    public IReadOnlyList<TmdbCreditsGuestStar> GuestStars { get => field ?? []; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
