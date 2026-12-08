namespace Pons.OpenSubtitles.Http;

/// <summary>What requests need from the session, read in one piece.</summary>
/// <param name="Token">The token for the <c>Authorization</c> header; <see langword="null" /> when not logged in.</param>
/// <param name="BaseAddress">The address requests go to: the one the login returned, else the configured one.</param>
/// <param name="User">The account that logged in.</param>
internal sealed record SessionState(string? Token, Uri BaseAddress, OpenSubtitlesUser? User);
