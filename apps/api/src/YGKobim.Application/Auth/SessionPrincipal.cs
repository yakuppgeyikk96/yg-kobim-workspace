namespace YGKobim.Application.Auth;

/// <summary>The result of a valid session token: which session and which user it belongs to.</summary>
public sealed record SessionPrincipal(Guid SessionId, Guid UserId);
