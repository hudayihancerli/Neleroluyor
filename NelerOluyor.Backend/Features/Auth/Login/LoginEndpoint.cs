using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Backend.Services;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Shared.DTOs;
using NelerOluyor.Shared.Models;
using NelerOluyor.Models;
using System.Net;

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
           .Produces<HypermediaWrapper<AuthResponse>>(StatusCodes.Status200OK)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .ProducesProblem(StatusCodes.Status401Unauthorized)
           .AddEndpointFilter<ValidationFilter<LoginRequest>>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] LoginRequest req,
        [FromServices] AppDbContext db,
        [FromServices] IJsonLocalizer loc,
        [FromServices] ITokenService tokenService,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context,
        LinkGenerator linkGenerator)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.UsernameOrEmail || u.Email == req.UsernameOrEmail);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            var isEmail = req.UsernameOrEmail.Contains('@');
            var errorMsg = isEmail ? loc.GetString("InvalidEmailOrPassword") : loc.GetString("InvalidUsernameOrPassword");
            throw new AppException(errorMsg, HttpStatusCode.Unauthorized);
        }
            
        var tokenString = tokenService.GenerateToken(user);
        var refreshTokenString = tokenService.GenerateRefreshToken();
        
        user.RefreshToken = refreshTokenString;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await db.SaveChangesAsync();
        
        // BFF Security: HttpOnly, Secure Cookie
        context.Response.Cookies.Append("X-Access-Token", tokenString, new CookieOptions
        {
            HttpOnly = true,
            Secure = true, // HTTPS ortamında
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddMinutes(15)
        });
        
        context.Response.Cookies.Append("X-Refresh-Token", refreshTokenString, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        var authRes = new AuthResponse { Token = "Hidden for security. Check cookies.", Username = user.Username };
        var resource = new HypermediaWrapper<AuthResponse>(authRes);
        resource.Links.Add(new LinkResource("self", linkGenerator.GetPathByName(context, "Login")!, "POST"));
        
        return responseHelper.Success(resource);
    }
}
