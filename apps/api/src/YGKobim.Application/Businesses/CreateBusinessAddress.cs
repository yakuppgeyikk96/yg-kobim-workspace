namespace YGKobim.Application.Businesses;

public sealed record CreateBusinessAddress
{
    public required int CityId { get; init; }
    public required int DistrictId { get; init; }
    public required string Neighborhood { get; init; }
    public required string AddressLine { get; init; }
    public string? PostalCode { get; init; }
    public required double Latitude { get; init; }
    public required double Longitude { get; init; }
}
