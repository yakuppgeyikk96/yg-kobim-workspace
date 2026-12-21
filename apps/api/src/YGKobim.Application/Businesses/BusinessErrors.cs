using YGKobim.Application.Common.Results;

namespace YGKobim.Application.Businesses;

public static class BusinessErrors
{
    public static readonly Error InvalidCategory =
        Error.Validation(new Dictionary<string, string[]>
        {
            ["categoryId"] = ["Select a valid category."],
        });

    public static readonly Error InvalidDistrict =
        Error.Validation(new Dictionary<string, string[]>
        {
            ["address.districtId"] = ["Select a valid district for the selected city."],
        });

    public static readonly Error SlugConflict =
    Error.Conflict("business.slug_conflict", "The business could not be created. Please try again.");
}
