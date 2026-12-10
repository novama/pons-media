using Microsoft.Extensions.Options;
using Pons.Http;

namespace Pons.OpenSubtitles.Configuration;

/// <summary>Validates account, URI, header and timing constraints before the host starts.</summary>
internal sealed class OpenSubtitlesOptionsValidator : IValidateOptions<OpenSubtitlesOptions>
{
    public ValidateOptionsResult Validate(string? name, OpenSubtitlesOptions options)
    {
        var errors = new List<string>();
        if (options.BaseAddress is { } address && !HttpApiValidation.IsValidBaseAddress(address))
        {
            errors.Add("BaseAddress must be an absolute HTTP(S) URI without a query or fragment.");
        }

        if (!HttpApiValidation.IsValidTimeout(options.ResponseBodyTimeout))
        {
            errors.Add("ResponseBodyTimeout must be positive and no greater than 4294967294 milliseconds.");
        }

        if (!HttpApiValidation.IsValidRequestInterval(options.MinRequestInterval))
        {
            errors.Add("MinRequestInterval must be between zero and 4294967294 milliseconds.");
        }

        if (!string.IsNullOrEmpty(options.Username) || !string.IsNullOrEmpty(options.Password))
        {
            if (!options.HasAccount)
            {
                errors.Add("Username and Password must both be supplied, or both be empty for anonymous access.");
            }
        }

        if (!string.IsNullOrWhiteSpace(options.UserAgent))
        {
            try
            {
                using var request = new HttpRequestMessage();
                request.Headers.UserAgent.ParseAdd(options.UserAgent);
            }
            catch (FormatException)
            {
                errors.Add("UserAgent must be a valid HTTP User-Agent header.");
            }
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
