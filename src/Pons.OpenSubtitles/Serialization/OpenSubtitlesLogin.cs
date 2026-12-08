namespace Pons.OpenSubtitles.Serialization;

/// <summary>The answer of <c>POST /login</c>.</summary>
internal sealed record OpenSubtitlesLogin
{
    private readonly string? _token;

    /// <summary>Gets the token for the <c>Authorization</c> header.</summary>
    public string Token
    {
        get => _token ?? "";
        init => _token = value;
    }

    /// <summary>Gets the host (or address) that later requests must use.</summary>
    public string? BaseUrl { get; init; }

    /// <summary>Gets the account.</summary>
    public OpenSubtitlesUser? User { get; init; }
}
