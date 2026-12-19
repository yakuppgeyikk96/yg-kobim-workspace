namespace YGKobim.Application.Auth;

public sealed class SessionSettings
{
    /// <summary>A session that is not used for this long ends.</summary>
    public TimeSpan IdleTimeout { get; init; } = TimeSpan.FromDays(30);

    /// <summary>No session lives longer than this, however often it is used.</summary>
    public TimeSpan AbsoluteLifetime { get; init; } = TimeSpan.FromDays(90);

    /// <summary>LastSeenAt is written at most this often, to avoid a database write on every request.</summary>
    public TimeSpan TouchInterval { get; init; } = TimeSpan.FromMinutes(5);
}
