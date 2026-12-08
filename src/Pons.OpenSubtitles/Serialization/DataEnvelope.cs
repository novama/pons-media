namespace Pons.OpenSubtitles.Serialization;

/// <summary>An answer whose content is in <c>data</c>.</summary>
/// <typeparam name="T">The content.</typeparam>
/// <param name="Data">The content.</param>
internal sealed record DataEnvelope<T>(T? Data);
