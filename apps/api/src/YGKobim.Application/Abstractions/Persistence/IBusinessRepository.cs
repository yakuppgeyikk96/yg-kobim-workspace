using YGKobim.Domain.Businesses;

namespace YGKobim.Application.Abstractions.Persistence;

public interface IBusinessRepository
{
    void Add(Business business);
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken);
}
