namespace Pons.Http;

/// <summary>Validates the address and timing constraints common to HTTP API clients.</summary>
public static class HttpApiValidation
{
    /// <summary>Gets whether an address is absolute HTTP(S), with no query or fragment.</summary>
    public static bool IsValidBaseAddress(Uri? address) => address is { IsAbsoluteUri: true } &&
        address.Scheme is "http" or "https" && address.Query.Length == 0 && address.Fragment.Length == 0;

    /// <summary>Gets whether a positive timeout fits the timer range.</summary>
    public static bool IsValidTimeout(TimeSpan timeout) =>
        timeout > TimeSpan.Zero && timeout <= TimeSpan.FromMilliseconds(uint.MaxValue - 1);

    /// <summary>Gets whether a nonnegative request interval fits the timer range.</summary>
    public static bool IsValidRequestInterval(TimeSpan interval) =>
        interval >= TimeSpan.Zero && interval <= TimeSpan.FromMilliseconds(uint.MaxValue - 1);
}
