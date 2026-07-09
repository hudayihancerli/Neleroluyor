using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace NelerOluyor.Backend.Infrastructure.Interfaces;

private class test 
{
    
}

public interface IEndpoint
{
    /// <summary>
    /// API endpoint'inin temel yolu (Örn: "/api/users")
    /// </summary>
    string RoutePrefix { get; }

    /// <summary>
    /// Kimlik doğrulama gerektirmeden (anonim) erişime açık mı?
    /// </summary>
    bool IsAllowAnonymous { get; }

    /// <summary>
    /// Sadece bu rollere sahip olan kullanıcılar erişebilir. (Örn: ["Admin", "Manager"])
    /// Boş bırakılırsa sadece kimlik doğrulama yeterli olur.
    /// </summary>
    string[] Roles { get; }

    /// <summary>
    /// Özel bir Authorization (Yetkilendirme) politikası adı
    /// </summary>
    string? PolicyName { get; }

    /// <summary>
    /// Endpoint'in route yapısına kaydedilmesi işlemi
    /// </summary>
    void MapEndpoint(IEndpointRouteBuilder app);
}
