namespace Pons.Http;

/// <summary>Immutable local metadata describing a provider client and its reference baseline.</summary>
/// <remarks>This is not a connected-server version, a health check, or proof of full live API coverage.</remarks>
public sealed record ApiClientAbout
{
    /// <summary>Gets the provider's display name.</summary>
    public required string ProviderName { get; init; }

    /// <summary>Gets the NuGet package identifier.</summary>
    public required string PackageId { get; init; }

    /// <summary>Gets the installed package version, without assembly build metadata.</summary>
    public required string PackageVersion { get; init; }

    /// <summary>Gets the targeted API identifier/version, distinct from the specification version.</summary>
    public required string ApiVersion { get; init; }

    /// <summary>Gets the API's base path, when one is established.</summary>
    public string? ApiBasePath { get; init; }

    /// <summary>Gets the reference documentation/specification version, or null when not established.</summary>
    public string? DocumentationVersion { get; init; }

    /// <summary>Gets the pinned provider application release, or null for an unpinned reference.</summary>
    public string? PinnedProviderRelease { get; init; }

    /// <summary>Gets the last actual reference review date; it is not a full live-test date.</summary>
    public required DateOnly LastReferenceReview { get; init; }

    /// <summary>Gets a concise description of the supported scope, without claiming full API coverage.</summary>
    public required string CoverageSummary { get; init; }

    /// <summary>Gets the curated capability-group identifiers; this is not an endpoint inventory.</summary>
    /// <remarks>The input is copied. Identifiers describe library support, not server permissions or readiness.</remarks>
    public required IReadOnlyList<string> Capabilities
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            field = Array.AsReadOnly(value.ToArray());
        }
    }

    /// <summary>Gets the official references used for this baseline. Input collections are copied.</summary>
    public required IReadOnlyList<ApiReference> OfficialReferences
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            field = Array.AsReadOnly(value.ToArray());
        }
    }

    /// <summary>Gets the repository API notes address; repository documentation may advance after installation.</summary>
    public required Uri ApiNotes { get; init; }
}
