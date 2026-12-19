using FluentValidation;

namespace YGKobim.Application.Auth;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(c => c.Email).NotEmpty();

        RuleFor(c => c.Password)
            .NotEmpty()
            .MaximumLength(PasswordRules.MaxLength);
    }
}
