using FluentValidation;
using YGKobim.Domain.Businesses;

namespace YGKobim.Application.Businesses;

public sealed class CreateBusinessCommandValidator : AbstractValidator<CreateBusinessCommand>
{
    // E.164: "+", country code and number, digits only. Example: +902161234567
    private const string PhonePattern = @"^\+[1-9][0-9]{7,14}\z";

    public CreateBusinessCommandValidator()
    {
        RuleFor(b => b.Name)
            .NotEmpty()
            .MaximumLength(BusinessConstraints.NameMaxLength);

        RuleFor(b => b.CategoryId)
            .GreaterThan(0);

        RuleFor(b => b.Phone)
            .NotEmpty()
            .MaximumLength(BusinessConstraints.PhoneMaxLength)
            .Matches(PhonePattern)
            .WithMessage("Phone must be in international format, e.g. +902161234567.");

        RuleFor(b => b.Address)
            .NotNull()
            .SetValidator(new CreateBusinessAddressValidator());
    }
}
