namespace YGKobim.Application.Auth;

/// <summary>Who the request came from; stored on the session for the "my devices" list.</summary>
public sealed record ClientInfo(string? UserAgent, string? IpAddress);
