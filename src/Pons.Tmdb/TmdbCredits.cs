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
}
