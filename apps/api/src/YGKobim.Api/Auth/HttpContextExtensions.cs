using YGKobim.Application.Auth;

namespace YGKobim.Api.Auth;

public static class HttpContextExtensions
{
    public static ClientInfo GetClientInfo(this HttpContext context)
    {
        var userAgent = context.Request.Headers.UserAgent.ToString();
        return new ClientInfo(
            string.IsNullOrEmpty(userAgent) ? null : userAgent,
            context.Connection.RemoteIpAddress?.ToString());
    }
}
