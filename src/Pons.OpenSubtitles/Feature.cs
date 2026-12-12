namespace Pons.OpenSubtitles;

/// <summary>A movie, series or episode from <c>GET /features</c>.</summary>
public sealed record Feature
{
    /// <summary>Gets the resource type returned by the provider.</summary>
    public string? Type { get; init; }

    private readonly string? _id;
    private readonly FeatureAttributes? _attributes;

    /// <summary>Gets the feature id.</summary>
    public string Id
    {
        get => _id ?? "";
        init => _id = value;
    }

    /// <summary>Gets what is known about it.</summary>
    public FeatureAttributes Attributes
    {
        get => _attributes ?? new FeatureAttributes();
        init => _attributes = value;
    }
}
