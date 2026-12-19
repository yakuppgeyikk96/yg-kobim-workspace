using FluentValidation;
using YGKobim.Domain.Users;

namespace YGKobim.Application.Auth;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty()
            .MaximumLength(UserConstraints.EmailMaxLength)
            .EmailAddress();

        RuleFor(c => c.Password)
            .NotEmpty()
            .MinimumLength(PasswordRules.MinLength)
            .MaximumLength(PasswordRules.MaxLength);

        RuleFor(c => c.FirstName)
            .NotEmpty()
            .MaximumLength(UserConstraints.NameMaxLength);

        RuleFor(c => c.LastName)
            .NotEmpty()
            .MaximumLength(UserConstraints.NameMaxLength);
    }
}
