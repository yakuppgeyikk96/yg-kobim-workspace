namespace YGKobim.Application.Businesses;

public sealed record CreateBusinessCommand
{
    public required string Name { get; init; }
    public required int CategoryId { get; init; }
    public required string Phone { get; init; }
    public required CreateBusinessAddress Address { get; init; }
}
