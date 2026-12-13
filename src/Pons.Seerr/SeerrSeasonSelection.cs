using System.Text.Json.Serialization;
using Pons.Seerr.Serialization;

namespace Pons.Seerr;

/// <summary>A TV request's explicit season numbers or the server's "all" selection.</summary>
/// <remarks>Instances are immutable and support concurrent reads. Season zero denotes specials.</remarks>
[JsonConverter(typeof(SeerrSeasonSelectionConverter))]
public sealed class SeerrSeasonSelection
{
    private SeerrSeasonSelection(IReadOnlyList<int>? seasons) => Seasons = seasons ?? [];

    /// <summary>Gets a selection of all seasons according to server rules.</summary>
    public static SeerrSeasonSelection All { get; } = new(null);

    /// <summary>Gets whether this selection represents all seasons.</summary>
    public bool IsAll => Seasons.Count == 0;

    /// <summary>Gets immutable explicit season numbers; empty for All.</summary>
    public IReadOnlyList<int> Seasons { get; }

    /// <summary>Creates an immutable snapshot of distinct nonnegative season numbers.</summary>
    /// <param name="seasons">At least one season, including zero for specials if desired.</param>
    /// <returns>The explicit selection.</returns>
    public static SeerrSeasonSelection FromSeasons(IReadOnlyList<int> seasons)
    {
        ArgumentNullException.ThrowIfNull(seasons);
        var copy = seasons.ToArray();
        if (copy.Length == 0 || copy.Any(n => n < 0) || copy.Distinct().Count() != copy.Length)
        {
            throw new ArgumentException("Supply distinct nonnegative season numbers.", nameof(seasons));
        }
        return new SeerrSeasonSelection(Array.AsReadOnly(copy));
    }
}
