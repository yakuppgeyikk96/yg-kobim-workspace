using Microsoft.EntityFrameworkCore;
using YGKobim.Application.Abstractions.Persistence;

namespace YGKobim.Infrastructure.Persistence.Repositories;

internal sealed class DistrictRepository(AppDbContext db) : IDistrictRepository
{
    public Task<bool> ExistsInCityAsync(int districtId, int cityId, CancellationToken cancellationToken) =>
        db.Districts.AnyAsync(d => d.Id == districtId && d.CityId == cityId, cancellationToken);
}
