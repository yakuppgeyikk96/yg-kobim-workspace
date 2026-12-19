using YGKobim.Application.Auth;

namespace YGKobim.Api.Auth;

public static class SessionCookie
{
    public const string Name = "ygk_session";

    public static void Append(HttpResponse response, AuthSession session) =>
        response.Cookies.Append(Name, session.Token, CreateOptions(session.ExpiresAt));

    public static void Delete(HttpResponse response) =>
        response.Cookies.Delete(Name, CreateOptions(expires: null));

    private static CookieOptions CreateOptions(DateTimeOffset? expires) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Lax,
        Path = "/",
        IsEssential = true,
        Expires = expires,
    };
}
