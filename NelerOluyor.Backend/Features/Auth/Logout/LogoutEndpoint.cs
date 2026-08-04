using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Services;

namespace NelerOluyor.Backend.Features.Auth.Logout;

public class LogoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/logout", HandleAsync)
           .RequireAuthorization()
           .WithTags("Authentication")
           .WithName("Logout")
           .WithSummary("Kullanıcı çıkışını yapar ve Auth cookie'lerini temizler")
           .Produces<object>();
    }

    private IResult HandleAsync(
        HttpContext context,
        [FromServices] ICookieService cookieService,
        [FromServices] IResponseHelper responseHelper)
    {
        cookieService.ClearAuthCookies(context);
        return responseHelper.Success(new { Message = "Çıkış başarılı." });
    }
}
