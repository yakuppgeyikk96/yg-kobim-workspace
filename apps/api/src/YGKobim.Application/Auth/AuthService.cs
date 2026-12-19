using FluentValidation;
using YGKobim.Application.Abstractions.Persistence;
using YGKobim.Application.Abstractions.Security;
using YGKobim.Application.Common.Results;
using YGKobim.Application.Common.Validation;
using YGKobim.Application.Users;
using YGKobim.Domain.Users;

namespace YGKobim.Application.Auth;

public sealed class AuthService(
    IUserRepository users,
    IUserSessionRepository sessions,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ISessionTokenService tokenService,
    IValidator<RegisterCommand> registerValidator,
    IValidator<LoginCommand> loginValidator,
    TimeProvider timeProvider,
    SessionSettings settings)
{
    private const int MaxUserAgentLength = 512;

    public async Task<Result<AuthSession>> RegisterAsync(
        RegisterCommand command,
        ClientInfo client,
        CancellationToken cancellationToken)
    {
        var validation = await registerValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return validation.ToError();
        }

        var normalizedEmail = User.NormalizeEmail(command.Email!);
        if (await users.ExistsByNormalizedEmailAsync(normalizedEmail, cancellationToken))
        {
            return AuthErrors.EmailAlreadyExists;
        }

        var now = timeProvider.GetUtcNow();
        var user = User.Create(
            command.Email!,
            passwordHasher.Hash(command.Password!),
            command.FirstName!,
            command.LastName!,
            now);
        users.Add(user);

        var session = StartSession(user, client, now);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateKeyException)
        {
            // Another request registered the same email between our check and this save.
            return AuthErrors.EmailAlreadyExists;
        }

        return session;
    }

    public async Task<Result<AuthSession>> LoginAsync(
        LoginCommand command,
        ClientInfo client,
        CancellationToken cancellationToken)
    {
        var validation = await loginValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return validation.ToError();
        }

        var user = await users.GetByNormalizedEmailAsync(
            User.NormalizeEmail(command.Email!),
            cancellationToken);

        if (user is null)
        {
            // Hash anyway so an unknown email takes as long as a wrong password.
            passwordHasher.Hash(command.Password!);
            return AuthErrors.InvalidCredentials;
        }

        var check = passwordHasher.Verify(user.PasswordHash, command.Password!);
        if (check == PasswordCheck.Failed)
        {
            return AuthErrors.InvalidCredentials;
        }

        var now = timeProvider.GetUtcNow();
        if (check == PasswordCheck.SuccessRehashNeeded)
        {
            user.UpdatePasswordHash(passwordHasher.Hash(command.Password!), now);
        }

        var session = StartSession(user, client, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return session;
    }

    /// <summary>Returns the session behind a token, or null when the token is unknown, revoked or expired.</summary>
    public async Task<SessionPrincipal?> ValidateSessionAsync(
        string token,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(token))
        {
            return null;
        }

        var session = await sessions.GetByTokenHashAsync(tokenService.Hash(token), cancellationToken);
        var now = timeProvider.GetUtcNow();

        if (session is null || !session.IsActive(now, settings.IdleTimeout))
        {
            return null;
        }

        if (now - session.LastSeenAt >= settings.TouchInterval)
        {
            session.Touch(now);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new SessionPrincipal(session.Id, session.UserId);
    }

    public async Task LogoutAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(sessionId, cancellationToken);
        if (session is null)
        {
            return;
        }

        session.Revoke(timeProvider.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task LogoutAllAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        foreach (var session in await sessions.GetNotRevokedByUserIdAsync(userId, cancellationToken))
        {
            session.Revoke(now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private AuthSession StartSession(User user, ClientInfo client, DateTimeOffset now)
    {
        var token = tokenService.Generate();
        var session = UserSession.Create(
            user.Id,
            token.Hash,
            now,
            settings.AbsoluteLifetime,
            Truncate(client.UserAgent, MaxUserAgentLength),
            client.IpAddress);
        sessions.Add(session);

        return new AuthSession(UserResponse.From(user), token.Token, session.ExpiresAt);
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}
