using YGKobim.Application.Common.Results;

namespace YGKobim.Application.Users;

public static class UserErrors
{
    public static readonly Error NotFound =
        Error.NotFound("users.not_found", "User was not found.");
}
