using Microsoft.AspNetCore.Identity;
using YGKobim.Application.Abstractions.Security;

namespace YGKobim.Infrastructure.Security;

/// <summary>Uses ASP.NET Core Identity's hasher (PBKDF2); the rest of Identity is not used.</summary>
internal sealed class PasswordHasher : Application.Abstractions.Security.IPasswordHasher
{
    // Identity's hasher takes a user argument but its default implementation ignores it.
    private static readonly object NoUser = new();

    private readonly PasswordHasher<object> _inner = new();

    public string Hash(string password) => _inner.HashPassword(NoUser, password);

    public PasswordCheck Verify(string passwordHash, string password) =>
        _inner.VerifyHashedPassword(NoUser, passwordHash, password) switch
        {
            PasswordVerificationResult.Success => PasswordCheck.Success,
            PasswordVerificationResult.SuccessRehashNeeded => PasswordCheck.SuccessRehashNeeded,
            _ => PasswordCheck.Failed,
        };
}
