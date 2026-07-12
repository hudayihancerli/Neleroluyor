using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Services;
using NelerOluyor.Models;
using System;

namespace NelerOluyor.Backend.Features.Auth.RefreshToken;

public class RefreshTokenEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/refresh", HandleAsync)
           .RequireRateLimiting("AuthLimit")
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("RefreshToken")
           .WithSummary("Refresh token kullanarak yeni bir Access Token alır")
           .Produces<object>(StatusCodes.Status200OK)
           .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private async Task<IResult> HandleAsync(
        HttpContext context, 
        [FromServices] AppDbContext db, 
        [FromServices] ITokenService tokenService,
        [FromServices] IResponseHelper responseHelper)
    {
        var oldRefreshToken = context.Request.Cookies["X-Refresh-Token"];
        if (string.IsNullOrEmpty(oldRefreshToken))
        {
            return responseHelper.Unauthorized("Refresh token not found");
        }

        var user = await db.Users.FirstOrDefaultAsync(u => u.RefreshToken == oldRefreshToken);
        if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
        {
            return responseHelper.Unauthorized("Invalid or expired refresh token");
        }

        var newAccessToken = tokenService.GenerateToken(user);
        var newRefreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await db.SaveChangesAsync();

        context.Response.Cookies.Append("X-Access-Token", newAccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddMinutes(15)
        });

        context.Response.Cookies.Append("X-Refresh-Token", newRefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        return responseHelper.Success(new { Message = "Tokens refreshed successfully." });
    }
}
