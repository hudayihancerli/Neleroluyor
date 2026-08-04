namespace NelerOluyor.Backend.Services.Implementations;

/// <summary>
/// Auth cookie'lerinin yönetimini merkezileştirir.
/// BFF (Backend-For-Frontend) güvenlik modelinde token'lar HttpOnly cookie ile taşınır.
/// </summary>
public class CookieService : ICookieService
{
    private const int AccessTokenExpiryMinutes = 15;
    private const int RefreshTokenExpiryDays = 7;

    public void SetAuthCookies(HttpContext context, string accessToken, string refreshToken)
    {
        context.Response.Cookies.Append("X-Access-Token", accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddMinutes(AccessTokenExpiryMinutes)
        });

        context.Response.Cookies.Append("X-Refresh-Token", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays)
        });
    }

    public void ClearAuthCookies(HttpContext context)
    {
        context.Response.Cookies.Delete("X-Access-Token");
        context.Response.Cookies.Delete("X-Refresh-Token");
    }
}
