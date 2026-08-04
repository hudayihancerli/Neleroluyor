using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Services;

namespace NelerOluyor.Backend.Features.Auth.RefreshToken;

public class RefreshTokenEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/refresh", HandleAsync)
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("RefreshToken")
           .WithSummary("Refresh token ile yeni token çifti üretir")
           .Produces<object>()
           .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private async Task<IResult> HandleAsync(
        HttpContext context,
        [FromServices] IAuthService authService,
        [FromServices] ICookieService cookieService,
        [FromServices] IResponseHelper responseHelper)
    {
        var oldRefreshToken = context.Request.Cookies["X-Refresh-Token"];
        if (string.IsNullOrEmpty(oldRefreshToken))
        {
            return responseHelper.Unauthorized("Refresh token not found");
        }

        var result = await authService.RefreshTokenAsync(oldRefreshToken);

        cookieService.SetAuthCookies(context, result.AccessToken, result.RefreshToken);

        return responseHelper.Success(new { Message = "Tokens refreshed successfully." });
    }
}
