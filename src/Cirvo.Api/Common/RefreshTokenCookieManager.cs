using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Api.Common;

internal sealed class HttpRefreshTokenCookieStore(
    IHttpContextAccessor httpContextAccessor,
    IHostEnvironment environment) : IRefreshTokenCookieStore
{
    public const string CookieName = "cirvo_refresh";
    private const string CookiePath = "/api/v1/auth";

    public string? Read()
    {
        var request = httpContextAccessor.HttpContext?.Request;
        return request is not null && request.Cookies.TryGetValue(CookieName, out var token) ? token : null;
    }

    public void Write(string token, DateTimeOffset expiresAt)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null)
        {
            return;
        }

        context.Response.Cookies.Append(CookieName, token, BuildOptions(context.Request, expiresAt));
    }

    public void Clear()
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null)
        {
            return;
        }

        context.Response.Cookies.Delete(CookieName, BuildOptions(context.Request, DateTimeOffset.UnixEpoch));
    }

    private CookieOptions BuildOptions(HttpRequest request, DateTimeOffset expiresAt) => new()
    {
        HttpOnly = true,
        Secure = environment.IsProduction() || request.IsHttps,
        SameSite = SameSiteMode.Strict,
        Path = CookiePath,
        Expires = expiresAt,
        IsEssential = true,
    };
}
