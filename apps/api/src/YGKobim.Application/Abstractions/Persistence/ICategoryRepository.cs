namespace YGKobim.Application.Abstractions.Persistence;

public interface ICategoryRepository
{
    Task<bool> SubcategoryExistsAsync(int id, CancellationToken cancellationToken);
}
