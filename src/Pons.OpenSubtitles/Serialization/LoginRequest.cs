namespace Pons.OpenSubtitles.Serialization;

/// <summary>The body of <c>POST /login</c>.</summary>
internal sealed record LoginRequest(string Username, string Password);
