using YGKobim.Domain.Businesses;

namespace YGKobim.Application.Businesses;

public sealed record CreateBusinessResponse(Guid Id, string Name, string Slug, string Status)
{
    public static CreateBusinessResponse From(Business business) =>
        new(business.Id, business.Name, business.Slug, business.Status.ToString());
}
