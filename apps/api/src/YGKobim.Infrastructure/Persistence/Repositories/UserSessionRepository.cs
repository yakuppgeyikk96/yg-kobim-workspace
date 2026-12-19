using Microsoft.EntityFrameworkCore;
using YGKobim.Application.Abstractions.Persistence;
using YGKobim.Domain.Users;

namespace YGKobim.Infrastructure.Persistence.Repositories;

internal sealed class UserSessionRepository(AppDbContext db) : IUserSessionRepository
{
    public Task<UserSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.UserSessions.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<UserSession?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        db.UserSessions.FirstOrDefaultAsync(s => s.TokenHash == tokenHash, cancellationToken);

    public async Task<IReadOnlyList<UserSession>> GetNotRevokedByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        await db.UserSessions
            .Where(s => s.UserId == userId && s.RevokedAt == null)
            .ToListAsync(cancellationToken);

    public void Add(UserSession session) => db.UserSessions.Add(session);
}
