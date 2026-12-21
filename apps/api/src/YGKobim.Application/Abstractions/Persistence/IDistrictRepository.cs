namespace YGKobim.Application.Abstractions.Persistence;

public interface IDistrictRepository
{
    Task<bool> ExistsInCityAsync(int districtId, int cityId, CancellationToken cancellationToken);
}
