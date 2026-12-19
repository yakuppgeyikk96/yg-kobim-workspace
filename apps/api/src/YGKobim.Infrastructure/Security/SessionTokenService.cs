using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using YGKobim.Application.Abstractions.Security;

namespace YGKobim.Infrastructure.Security;

internal sealed class SessionTokenService : ISessionTokenService
{
    private const int TokenSizeInBytes = 32;

    public SessionToken Generate()
    {
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenSizeInBytes));
        return new SessionToken(token, Hash(token));
    }

    // A fast hash is enough here: the token is 256 random bits, so it cannot be guessed.
    public string Hash(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
