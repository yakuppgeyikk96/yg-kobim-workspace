using YGKobim.Domain.Users;

namespace YGKobim.Application.Users;

public sealed record UserResponse(Guid Id, string Email, string FirstName, string LastName)
{
    public static UserResponse From(User user) =>
        new(user.Id, user.Email, user.FirstName, user.LastName);
}
