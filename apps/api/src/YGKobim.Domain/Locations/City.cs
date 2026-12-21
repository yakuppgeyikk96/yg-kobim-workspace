namespace YGKobim.Domain.Locations;

public sealed class City
{
    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;

    private City() { }
}
