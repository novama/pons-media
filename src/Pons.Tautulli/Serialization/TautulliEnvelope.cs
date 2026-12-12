using System.Text.Json;

namespace Pons.Tautulli.Serialization;

internal sealed record TautulliEnvelope
{
    public TautulliResponse? Response { get; init; }
}

internal sealed record TautulliResponse
{
    public string? Result { get; init; }

    // Read the result before interpreting data: failures may have a different payload shape.
    public JsonElement Data { get; init; }
}
