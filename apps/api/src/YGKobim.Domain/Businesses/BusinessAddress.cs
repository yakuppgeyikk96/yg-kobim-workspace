using YGKobim.Domain.Locations;

namespace YGKobim.Domain.Businesses;

public sealed class BusinessAddress
{
    public int CityId { get; private set; }
    public City City { get; private set; } = null!;
    public int DistrictId { get; private set; }
    public District District { get; private set; } = null!;
    public string Neighborhood { get; private set; } = null!;
    public string AddressLine { get; private set; } = null!;
    public string? PostalCode { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    private BusinessAddress() { }

    public static BusinessAddress Create(
        int cityId,
        int districtId,
        string neighborhood,
        string addressLine,
        string? postalCode,
        double latitude,
        double longitude)
    {
        return new BusinessAddress
        {
            CityId = cityId,
            DistrictId = districtId,
            Neighborhood = neighborhood.Trim(),
            AddressLine = addressLine.Trim(),
            PostalCode = string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim(),
            Latitude = latitude,
            Longitude = longitude,
        };
    }
}
