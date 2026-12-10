namespace Pons.Bazarr.Serialization;

internal sealed record BazarrEnvelope<T>
{
    public T? Data { get; init; }
}
