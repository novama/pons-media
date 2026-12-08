using System.Text.Json.Serialization;

namespace Pons.Plex;

/// <summary>The results of a search for one kind of item, such as movies or shows.</summary>
public sealed record PlexHub
{
    private readonly IReadOnlyList<PlexMetadata>? _items;

    /// <summary>Gets the id of the hub, such as <c>movie</c> or <c>show</c>.</summary>
    public string? HubIdentifier { get; init; }

    /// <summary>Gets the title, such as <c>Movies</c>.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the kind of the items.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the number of items in this hub.</summary>
    public int Size { get; init; }

    /// <summary>Gets a value indicating whether the server has more items than these.</summary>
    public bool More { get; init; }

    /// <summary>Gets the items found.</summary>
    [JsonPropertyName("Metadata")]
    public IReadOnlyList<PlexMetadata> Items
    {
        get => _items ?? [];
        init => _items = value;
    }

    // Hubs of tags (actors, collections) and, on some servers, of shows use "Directory" rather than "Metadata".
    [JsonInclude]
    [JsonPropertyName("Directory")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal IReadOnlyList<PlexMetadata>? Directories
    {
        get => null;
        init
        {
            if (value is not null)
            {
                Items = value;
            }
        }
    }
}
