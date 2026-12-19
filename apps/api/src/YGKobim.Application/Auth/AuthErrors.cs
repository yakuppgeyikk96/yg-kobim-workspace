using YGKobim.Application.Common.Results;

namespace YGKobim.Application.Auth;

public static class AuthErrors
{
    public static readonly Error EmailAlreadyExists =
        Error.Conflict("auth.email_already_exists", "An account with this email already exists.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("auth.invalid_credentials", "Email or password is incorrect.");
}
