namespace Pons.Plex;

internal static class PlexRequestOptions
{
    // Legacy section scans use GET but still submit work. HTTP method alone cannot establish retry safety.
    internal static readonly HttpRequestOptionsKey<bool> MutatesState = new("Pons.Plex.MutatesState");
}
