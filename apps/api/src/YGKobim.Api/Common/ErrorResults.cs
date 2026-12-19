using YGKobim.Application.Common.Results;

namespace YGKobim.Api.Common;

public static class ErrorResults
{
    /// <summary>Turns an application <see cref="Error"/> into a ProblemDetails response.</summary>
    public static IResult ToProblem(this Error error)
    {
        var extensions = new Dictionary<string, object?> { ["code"] = error.Code };

        if (error.Type == ErrorType.Validation)
        {
            return TypedResults.ValidationProblem(
                error.ValidationErrors,
                title: error.Message,
                extensions: extensions);
        }

        return TypedResults.Problem(
            title: error.Message,
            statusCode: ToStatusCode(error.Type),
            extensions: extensions);
    }

    private static int ToStatusCode(ErrorType type) => type switch
    {
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status400BadRequest,
    };
}
