namespace NelerOluyor.Backend.Services;

/// <summary>
/// Auth cookie'lerinin yönetimini merkezileştirir.
/// Login ve RefreshToken endpoint'lerindeki tekrarlanan cookie kodunu ortadan kaldırır (DRY).
/// </summary>
public interface ICookieService
{
    /// <summary>
    /// Access ve Refresh token cookie'lerini HTTP yanıtına ekler.
    /// HttpOnly, Secure, SameSite=Strict ayarları uygulanır.
    /// </summary>
    void SetAuthCookies(HttpContext context, string accessToken, string refreshToken);

    /// <summary>
    /// Auth cookie'lerini temizler (logout senaryosu).
    /// </summary>
    void ClearAuthCookies(HttpContext context);
}
