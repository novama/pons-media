using Microsoft.Extensions.Options;
using Pons.Http;

namespace Pons.Seerr.Configuration;

internal sealed class SeerrOptionsValidator : IValidateOptions<SeerrOptions>
{
    public ValidateOptionsResult Validate(string? name, SeerrOptions options)
    {
        var errors = new List<string>();
        if (!HttpApiValidation.IsValidBaseAddress(options.BaseAddress) || options.BaseAddress!.UserInfo.Length != 0)
        {
            errors.Add("BaseAddress must be an absolute HTTP or HTTPS address without credentials, a query or fragment.");
        }
        if (string.IsNullOrWhiteSpace(options.ApiKey) || options.ApiKey.Any(char.IsControl))
        {
            errors.Add("ApiKey must contain a nonblank HTTP header value without control characters.");
        }
        if (!HttpApiValidation.IsValidTimeout(options.ResponseBodyTimeout))
        {
            errors.Add("ResponseBodyTimeout must be positive and within the timer range.");
        }
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
