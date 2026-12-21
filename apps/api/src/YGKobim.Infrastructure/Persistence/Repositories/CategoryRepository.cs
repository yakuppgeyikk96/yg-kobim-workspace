using Microsoft.EntityFrameworkCore;
using YGKobim.Application.Abstractions.Persistence;

namespace YGKobim.Infrastructure.Persistence.Repositories;

internal sealed class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public Task<bool> SubcategoryExistsAsync(int id, CancellationToken cancellationToken) =>
        db.Categories.AnyAsync(c => c.Id == id && c.ParentId != null, cancellationToken);
}
