namespace YGKobim.Application.Abstractions.Security;

public interface ISessionTokenService
{
    /// <summary>Creates a new random token. Only the hash is stored; the token goes to the client.</summary>
    SessionToken Generate();

    string Hash(string token);
}

public sealed record SessionToken(string Token, string Hash);
