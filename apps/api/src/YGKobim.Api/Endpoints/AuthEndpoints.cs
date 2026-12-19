using System.Security.Claims;
using YGKobim.Api.Auth;
using YGKobim.Api.Common;
using YGKobim.Api.RateLimiting;
using YGKobim.Application.Auth;
using YGKobim.Application.Users;

namespace YGKobim.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", RegisterAsync).RequireRateLimiting(RateLimitPolicies.Auth);
        group.MapPost("/login", LoginAsync).RequireRateLimiting(RateLimitPolicies.Auth);
        group.MapPost("/logout", LogoutAsync).RequireAuthorization();
        group.MapPost("/logout-all", LogoutAllAsync).RequireAuthorization();
        group.MapGet("/me", GetMeAsync).RequireAuthorization();

        return app;
    }

    private static async Task<IResult> RegisterAsync(
        RegisterCommand command,
        AuthService authService,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(command, http.GetClientInfo(), cancellationToken);
        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        SessionCookie.Append(http.Response, result.Value);
        return TypedResults.Created("/api/auth/me", result.Value.User);
    }

    private static async Task<IResult> LoginAsync(
        LoginCommand command,
        AuthService authService,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(command, http.GetClientInfo(), cancellationToken);
        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        SessionCookie.Append(http.Response, result.Value);
        return TypedResults.Ok(result.Value.User);
    }

    private static async Task<IResult> LogoutAsync(
        ClaimsPrincipal user,
        AuthService authService,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        await authService.LogoutAsync(user.GetSessionId(), cancellationToken);
        SessionCookie.Delete(http.Response);
        return TypedResults.NoContent();
    }

    private static async Task<IResult> LogoutAllAsync(
        ClaimsPrincipal user,
        AuthService authService,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        await authService.LogoutAllAsync(user.GetUserId(), cancellationToken);
        SessionCookie.Delete(http.Response);
        return TypedResults.NoContent();
    }

    private static async Task<IResult> GetMeAsync(
        ClaimsPrincipal user,
        UserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetAsync(user.GetUserId(), cancellationToken);
        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.Error.ToProblem();
    }
}
