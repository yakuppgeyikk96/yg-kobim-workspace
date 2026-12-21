namespace YGKobim.Domain.Locations;

public sealed class District
{
    public int Id { get; private set; }
    public int CityId { get; private set; }
    public City City { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;

    private District() { }
}
