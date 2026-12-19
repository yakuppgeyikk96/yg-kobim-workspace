using YGKobim.Application.Abstractions.Persistence;
using YGKobim.Application.Common.Results;

namespace YGKobim.Application.Users;

public sealed class UserService(IUserRepository users)
{
    public async Task<Result<UserResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null ? UserErrors.NotFound : UserResponse.From(user);
    }
}
