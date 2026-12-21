namespace Pons.Omdb.Serialization;

internal sealed record OmdbErrorResponse
{
    public string? Response { get; init; }
    public string? Error { get; init; }
}
