namespace YGKobim.Application.Auth;

public sealed record RegisterCommand(string? Email, string? Password, string? FirstName, string? LastName);
