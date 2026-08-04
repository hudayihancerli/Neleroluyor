using System.Security.Claims;

namespace NelerOluyor.Backend.Extensions;

/// <summary>
/// ClaimsPrincipal üzerinde sık kullanılan userId/username çıkarma işlemlerini
/// merkezi bir noktada toplar. 15+ endpoint'teki tekrarlanan parse kodunu ortadan kaldırır.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Kimlik doğrulanmış kullanıcının Guid Id'sini döner.
    /// Geçersiz veya eksik claim durumunda UnauthorizedAccessException fırlatır.
    /// </summary>
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var id)
            ? id
            : throw new UnauthorizedAccessException("Geçersiz kullanıcı kimliği.");
    }

    /// <summary>
    /// Kimlik doğrulanmış kullanıcının Guid Id'sini döner.
    /// Anonim kullanıcılarda null döner (ör. GetComments endpoint'i).
    /// </summary>
    public static Guid? TryGetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var id) ? id : null;
    }

    /// <summary>
    /// Kimlik doğrulanmış kullanıcının kullanıcı adını döner.
    /// Bulunamazsa "Anonim" döner.
    /// </summary>
    public static string GetUsername(this ClaimsPrincipal principal)
    {
        return principal.FindFirst(ClaimTypes.Name)?.Value ?? "Anonim";
    }
}
