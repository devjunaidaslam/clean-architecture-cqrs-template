using CleanArchitecture.Application.Common.Models;

namespace CleanArchitecture.Api.Infrastructure;

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return Results.NoContent();
        }

        return ToProblemResult(result.Error!);
    }

    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return ToProblemResult(result.Error!);
    }

    public static IResult ToCreatedResult<T>(this Result<T> result, string location)
    {
        if (result.IsSuccess)
        {
            return Results.Created(location, result.Value);
        }

        return ToProblemResult(result.Error!);
    }

    private static IResult ToProblemResult(Error error)
    {
        var statusCode = error.Code switch
        {
            var code when code.EndsWith(ErrorCodes.NotFoundSuffix, StringComparison.Ordinal) =>
                StatusCodes.Status404NotFound,
            ErrorCodes.Validation => StatusCodes.Status400BadRequest,
            ErrorCodes.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status400BadRequest
        };

        return Results.Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: error.Message,
            extensions: new Dictionary<string, object?> { ["errorCode"] = error.Code });
    }
}
