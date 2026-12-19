using YGKobim.Domain.Users;

namespace YGKobim.Application.Abstractions.Persistence;

public interface IUserSessionRepository
{
    Task<UserSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<UserSession?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserSession>> GetNotRevokedByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    void Add(UserSession session);
}
