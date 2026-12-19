namespace YGKobim.Api.RateLimiting;

public static class RateLimitPolicies
{
    /// <summary>For login and register: limits password guessing per IP until account lockout exists.</summary>
    public const string Auth = "auth";
}
