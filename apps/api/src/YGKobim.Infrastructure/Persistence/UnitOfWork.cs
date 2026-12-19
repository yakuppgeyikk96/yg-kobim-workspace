using Microsoft.EntityFrameworkCore;
using Npgsql;
using YGKobim.Application.Abstractions.Persistence;

namespace YGKobim.Infrastructure.Persistence;

internal sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
        })
        {
            throw new DuplicateKeyException(ex);
        }
    }
}
