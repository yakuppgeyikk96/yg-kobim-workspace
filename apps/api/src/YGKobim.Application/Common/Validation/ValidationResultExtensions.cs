using System.Text.Json;
using FluentValidation.Results;
using YGKobim.Application.Common.Results;

namespace YGKobim.Application.Common.Validation;

public static class ValidationResultExtensions
{
    /// <summary>Turns failed FluentValidation results into a validation <see cref="Error"/> with camelCase field names.</summary>
    public static Error ToError(this ValidationResult result)
    {
        var errors = result.Errors
            .GroupBy(failure => JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName))
            .ToDictionary(
                group => group.Key,
                group => group.Select(failure => failure.ErrorMessage).ToArray());

        return Error.Validation(errors);
    }
}
