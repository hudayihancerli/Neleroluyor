using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Backend.Services;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Auth.Login;

public class LoginEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", HandleAsync)
           .RequireRateLimiting("AuthLimit")
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("Login")
           .WithSummary("Kullanıcı girişi yapar ve JWT döner")
           .Produces<AuthResponse>()
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .ProducesProblem(StatusCodes.Status401Unauthorized)
           .AddEndpointFilter<ValidationFilter<LoginRequest>>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] LoginRequest req,
        [FromServices] IAuthService authService,
        [FromServices] ICookieService cookieService,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context)
    {
        var result = await authService.LoginAsync(req);

        // BFF Security: HttpOnly, Secure Cookie
        cookieService.SetAuthCookies(context, result.AccessToken, result.RefreshToken);

        var authRes = new AuthResponse { Token = "Hidden for security. Check cookies.", Username = result.Username };
        return responseHelper.Success(authRes);
    }
}
