namespace YGKobim.Domain.Users;

public sealed class UserSession
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset LastSeenAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public string? UserAgent { get; private set; }
    public string? IpAddress { get; private set; }

    private UserSession() { }

    public static UserSession Create(
        Guid userId,
        string tokenHash,
        DateTimeOffset now,
        TimeSpan absoluteLifetime,
        string? userAgent,
        string? ipAddress)
    {
        return new UserSession
        {
            Id = Guid.CreateVersion7(now),
            UserId = userId,
            TokenHash = tokenHash,
            CreatedAt = now,
            LastSeenAt = now,
            ExpiresAt = now + absoluteLifetime,
            UserAgent = userAgent,
            IpAddress = ipAddress,
        };
    }

    public bool IsActive(DateTimeOffset now, TimeSpan idleTimeout) =>
        RevokedAt is null
        && now < ExpiresAt
        && now < LastSeenAt + idleTimeout;

    public void Touch(DateTimeOffset now) => LastSeenAt = now;

    public void Revoke(DateTimeOffset now) => RevokedAt ??= now;
}
