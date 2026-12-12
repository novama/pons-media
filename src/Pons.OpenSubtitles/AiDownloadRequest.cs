namespace Pons.OpenSubtitles;

/// <summary>Starts an AI media-download job using provider-defined multipart fields.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiDownloadRequest
{
    /// <summary>Gets the form fields. The official reference does not specify their names; consult the provider before submitting.</summary>
    public IReadOnlyDictionary<string, string> Fields { get; init; } = new Dictionary<string, string>();

    /// <summary>Gets an optional file upload.</summary>
    public AiFile? File { get; init; }

}
