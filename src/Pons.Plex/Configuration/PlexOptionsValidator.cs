using Microsoft.Extensions.Options;

namespace Pons.Plex.Configuration;

/// <summary>Validates URI and timeout constraints before the host starts.</summary>
internal sealed class PlexOptionsValidator : IValidateOptions<PlexOptions>
{
    public ValidateOptionsResult Validate(string? name, PlexOptions options)
    {
        var errors = new List<string>();
        if (options.BaseAddress is { } address && (!address.IsAbsoluteUri ||
            address.Scheme is not ("http" or "https") || address.Query.Length > 0 || address.Fragment.Length > 0))
        {
            errors.Add("BaseAddress must be an absolute HTTP(S) URI without a query or fragment.");
        }

        if (options.ResponseBodyTimeout <= TimeSpan.Zero ||
            options.ResponseBodyTimeout > TimeSpan.FromMilliseconds(uint.MaxValue - 1))
        {
            errors.Add("ResponseBodyTimeout must be positive and no greater than 4294967294 milliseconds.");
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
