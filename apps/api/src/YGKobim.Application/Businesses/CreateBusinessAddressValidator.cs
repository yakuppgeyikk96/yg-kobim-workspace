using FluentValidation;
using YGKobim.Domain.Businesses;

namespace YGKobim.Application.Businesses;

public sealed class CreateBusinessAddressValidator : AbstractValidator<CreateBusinessAddress>
{
    public CreateBusinessAddressValidator()
    {
        RuleFor(a => a.CityId)
            .GreaterThan(0);

        RuleFor(a => a.DistrictId)
            .GreaterThan(0);

        RuleFor(a => a.Neighborhood)
            .NotEmpty()
            .MaximumLength(BusinessAddressConstraints.NeighborhoodMaxLength);

        RuleFor(a => a.AddressLine)
            .NotEmpty()
            .MaximumLength(BusinessAddressConstraints.AddressLineMaxLength);

        RuleFor(a => a.PostalCode)
            .MaximumLength(BusinessAddressConstraints.PostalCodeMaxLength);

        RuleFor(a => a.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(a => a.Longitude)
            .InclusiveBetween(-180, 180);
    }
}
