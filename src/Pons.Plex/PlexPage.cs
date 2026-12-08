namespace Pons.Plex;

/// <summary>A page of items.</summary>
/// <typeparam name="T">The kind of item.</typeparam>
public sealed record PlexPage<T>
{
    private readonly IReadOnlyList<T>? _items;

    /// <summary>Gets the index of the first item of this page, from 0.</summary>
    public int Offset { get; init; }

    /// <summary>Gets the number of items on every page.</summary>
    public int TotalSize { get; init; }

    /// <summary>Gets the items of this page.</summary>
    public IReadOnlyList<T> Items
    {
        get => _items ?? [];
        init => _items = value;
    }
}
