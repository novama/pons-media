using Pons.Http;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrCollectionDetails>> CoreGetCollectionsAsync(int? tmdbId = null,
        CancellationToken cancellationToken = default)
    {
        if (tmdbId is { } value)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(tmdbId));
        }
        return RequiredAsync(HttpApiUri.WithQuery("collection", [new("tmdbId", tmdbId is { } id ? Number(id) : null)]),
            Metadata<IReadOnlyList<RadarrCollectionDetails>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<RadarrCollectionDetails?> CoreGetCollectionAsync(int id, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return GetAsync($"collection/{Number(id)}", Metadata<RadarrCollectionDetails>(), true, cancellationToken);
    }
}
