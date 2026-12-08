namespace Pons.Tmdb.Serialization;

/// <summary>The body of an error response.</summary>
/// <param name="StatusCode">The TMDB status code, such as 34 for "not found".</param>
/// <param name="StatusMessage">The message.</param>
internal sealed record TmdbError(int StatusCode, string? StatusMessage);
