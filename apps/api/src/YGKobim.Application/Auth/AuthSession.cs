using YGKobim.Application.Users;

namespace YGKobim.Application.Auth;

/// <summary>A newly started session: the raw token goes into the cookie and is never stored.</summary>
public sealed record AuthSession(UserResponse User, string Token, DateTimeOffset ExpiresAt);
