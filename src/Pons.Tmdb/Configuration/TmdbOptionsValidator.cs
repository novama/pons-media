using Microsoft.Extensions.Options;
using Pons.Http;

namespace Pons.Tmdb.Configuration;

/// <summary>Validates URI and timeout constraints before the host starts.</summary>
internal sealed class TmdbOptionsValidator : IValidateOptions<TmdbOptions>
{
    public ValidateOptionsResult Validate(string? name, TmdbOptions options)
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

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
