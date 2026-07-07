using CleanArchitecture.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Api.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
    {
        var auth = group.MapGroup("/auth")
            .WithTags("Auth");

        auth.MapPost("/register", Register);
        auth.MapPost("/login", Login);

        return group;
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (result.Succeeded is false)
        {
            var detail = string.Join(' ', result.Errors.Select(e => e.Description));
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["identity"] = [detail]
            });
        }

        return Results.Created($"/api/auth/users/{user.Id}", new { user.Id, user.Email });
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        TokenService tokenService,
        CancellationToken cancellationToken)
    {
        var result = await tokenService.CreateTokenAsync(request.Email, request.Password, cancellationToken);

        if (result.IsFailure)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: result.Error!.Code,
                detail: result.Error.Message);
        }

        return Results.Ok(new { accessToken = result.Value });
    }

    private sealed record RegisterRequest(string Email, string Password);

    private sealed record LoginRequest(string Email, string Password);
}
