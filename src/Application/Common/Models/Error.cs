namespace CleanArchitecture.Application.Common.Models;

public sealed record Error(string Code, string Message);

public static class ErrorCodes
{
    public const string Validation = "Validation.Error";
    public const string Unauthorized = "Auth.Unauthorized";
    public const string NotFoundSuffix = ".NotFound";
}

public static class Errors
{
    public static Error NotFound(string entity, Guid id) =>
        new($"{entity}{ErrorCodes.NotFoundSuffix}", $"{entity} '{id}' was not found.");

    public static Error Validation(string message) =>
        new(ErrorCodes.Validation, message);

    public static Error Unauthorized(string message) =>
        new(ErrorCodes.Unauthorized, message);
}
