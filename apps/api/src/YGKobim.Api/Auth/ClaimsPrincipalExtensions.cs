using System.Security.Claims;

namespace YGKobim.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal) =>
        GetGuidClaim(principal, ClaimTypes.NameIdentifier);

    public static Guid GetSessionId(this ClaimsPrincipal principal) =>
        GetGuidClaim(principal, SessionAuthenticationDefaults.SessionIdClaim);

    private static Guid GetGuidClaim(ClaimsPrincipal principal, string type) =>
        Guid.Parse(principal.FindFirstValue(type)
            ?? throw new InvalidOperationException($"Claim '{type}' is missing; is the endpoint authorized?"));
}
