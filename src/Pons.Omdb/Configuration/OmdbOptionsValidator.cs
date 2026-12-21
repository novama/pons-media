using Microsoft.Extensions.Options;
using Pons.Http;

namespace Pons.Omdb.Configuration;

internal sealed class OmdbOptionsValidator : IValidateOptions<OmdbOptions>
{
    public ValidateOptionsResult Validate(string? name, OmdbOptions options)
    {
        var errors = new List<string>();
        if (!HttpApiValidation.IsValidBaseAddress(options.BaseAddress) ||
            options.BaseAddress!.Scheme != Uri.UriSchemeHttps || options.BaseAddress.UserInfo.Length != 0)
        {
            errors.Add("BaseAddress must be an absolute HTTPS URI without user information, a query or fragment.");
        }
        if (string.IsNullOrWhiteSpace(options.ApiKey) || options.ApiKey.Any(char.IsControl))
        {
            errors.Add("ApiKey must be nonblank and contain no control characters.");
        }
        if (!HttpApiValidation.IsValidTimeout(options.ResponseBodyTimeout))
        {
            errors.Add("ResponseBodyTimeout must be positive and within the timer range.");
        }
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
