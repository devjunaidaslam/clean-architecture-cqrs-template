namespace CleanArchitecture.Application.Common.Models;

public sealed record Error(string Code, string Message);

public static class Errors
{
    public static Error NotFound(string entity, Guid id) =>
        new($"{entity}.NotFound", $"{entity} '{id}' was not found.");

    public static Error Validation(string message) =>
        new("Validation.Error", message);

    public static Error Unauthorized(string message) =>
        new("Auth.Unauthorized", message);
}
