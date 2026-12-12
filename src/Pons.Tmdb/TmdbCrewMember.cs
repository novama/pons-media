using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>A member of the crew.</summary>
public sealed record TmdbCrewMember
{
    private readonly string? _name;

    /// <summary>Gets the TMDB id of the person.</summary>
    public int Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name
    {
        get => _name ?? "";
        init => _name = value;
    }

    /// <summary>Gets the name in its original script.</summary>
    public string? OriginalName { get; init; }

    /// <summary>Gets the department the person is known for, such as <c>Acting</c>.</summary>
    public string? KnownForDepartment { get; init; }

    /// <summary>Gets the path of the profile picture, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? ProfilePath { get; init; }

    /// <summary>Gets the id of this credit.</summary>
    public string? CreditId { get; init; }

    /// <summary>Gets the department, such as <c>Directing</c> or <c>Writing</c>.</summary>
    public string? Department { get; init; }

    /// <summary>Gets the job, such as <c>Director</c> or <c>Screenplay</c>.</summary>
    public string? Job { get; init; }

    /// <summary>Gets the adult value.</summary>
    [JsonPropertyName("adult")]
    public bool? Adult { get; init; }

    /// <summary>Gets the gender value.</summary>
    [JsonPropertyName("gender")]
    public int? Gender { get; init; }

    /// <summary>Gets the popularity value.</summary>
    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
