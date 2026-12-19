namespace YGKobim.Application.Auth;

public static class PasswordRules
{
    public const int MinLength = 8;

    /// <summary>Caps the work a single login can cost the password hasher.</summary>
    public const int MaxLength = 128;
}
