using YGKobim.Domain.Users;

namespace YGKobim.Domain.Businesses;

public sealed class BusinessMember
{
    public Guid BusinessId { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;
    public BusinessRole Role { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private BusinessMember() { }

    internal static BusinessMember Create(
        Guid businessId,
        Guid userId,
        BusinessRole role,
        DateTimeOffset now)
    {
        return new BusinessMember
        {
            BusinessId = businessId,
            UserId = userId,
            Role = role,
            CreatedAt = now,
        };
    }
}
