using Microsoft.EntityFrameworkCore;
using YGKobim.Application.Abstractions.Persistence;
using YGKobim.Domain.Businesses;
using YGKobim.Infrastructure.Persistence;

namespace YGKobim.Infrastructure.Persistence.Repositories;

internal sealed class BusinessRepository(AppDbContext db) : IBusinessRepository
{
    public void Add(Business business) => db.Businesses.Add(business);

    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken)
    {
        return db.Businesses.AnyAsync(b => b.Slug == slug, cancellationToken);
    }
}
