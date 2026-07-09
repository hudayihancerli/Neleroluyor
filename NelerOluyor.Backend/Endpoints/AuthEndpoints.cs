using System;
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Endpoints;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Shared.Models;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Backend.Services;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Endpoints;

public class AuthEndpoints : EndpointBase
{
    public override string RoutePrefix => "/api/auth";
    public override string[] Tags => new[] { "Authentication" };

    public override void Configure(RouteGroupBuilder group)
    {
        // Madde 1: Rate Limiting
        group.RequireRateLimiting("AuthLimit");
        
        // Kimlik doğrulama gerektirmeyen (Açık) endpointler
        group.AllowAnonymous();

        group.MapGet("/generate-username", (HttpContext context, LinkGenerator linkGenerator) => 
        {
            var random = new Random();
            var username = $"user_{random.Next(10000, 99999)}";
            
            var resource = new HypermediaWrapper<object>(new { Username = username, Message = "Username generated." });
            resource.Links.Add(new LinkResource("self", linkGenerator.GetPathByName(context, "GenerateUsername")!, "GET"));
            resource.Links.Add(new LinkResource("register", linkGenerator.GetPathByName(context, "Register")!, "POST"));
            
            return Results.Ok(resource);
        })
        .WithName("GenerateUsername")
        .WithSummary("Rastgele bir kullanıcı adı üretir")
        .Produces<HypermediaWrapper<object>>(StatusCodes.Status200OK);

        group.MapPost("/forgot-password", async (ForgotPasswordRequest req, AppDbContext db, IEmailService emailService, HttpContext context, LinkGenerator linkGenerator) =>
        {
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null)
            {
                return Results.Ok(new { Message = "Kod gönderildi." });
            }
            
            var code = new Random().Next(100000, 999999).ToString();
            if (user.Detail != null)
            {
                user.Detail.ResetCode = code;
                user.Detail.ResetCodeExpires = DateTime.UtcNow.AddHours(2);
                await db.SaveChangesAsync();
            }
            
            await emailService.SendPasswordResetEmailAsync(user.Email, user.Username, code);
            
            var resource = new HypermediaWrapper<object>(new { Message = "Kod gönderildi." });
            resource.Links.Add(new LinkResource("reset_password", linkGenerator.GetPathByName(context, "ResetPassword")!, "POST"));
            
            return Results.Ok(resource);
        })
        .WithName("ForgotPassword")
        .WithSummary("Şifre sıfırlama e-postası gönderir")
        .Produces<HypermediaWrapper<object>>(StatusCodes.Status200OK)
        .AddEndpointFilter<RedisIdempotencyFilter>();

        group.MapPost("/reset-password", async (VerifyResetCodeRequest req, AppDbContext db, IJsonLocalizer loc, HttpContext context, LinkGenerator linkGenerator) =>
        {
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null || user.Detail?.ResetCode != req.Code || user.Detail?.ResetCodeExpires < DateTime.UtcNow)
            {
                throw new AppException(loc["InvalidCode"], HttpStatusCode.BadRequest);
            }
            
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            if (user.Detail != null)
            {
                user.Detail.ResetCode = null;
                user.Detail.ResetCodeExpires = null;
            }
            await db.SaveChangesAsync();
            
            var resource = new HypermediaWrapper<object>(new { Message = "Şifre güncellendi." });
            resource.Links.Add(new LinkResource("login", linkGenerator.GetPathByName(context, "Login")!, "POST"));
            
            return Results.Ok(resource);
        })
        .WithName("ResetPassword")
        .WithSummary("Sıfırlama kodu ile yeni şifre belirler")
        .Produces<HypermediaWrapper<object>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .AddEndpointFilter<RedisIdempotencyFilter>();

        group.MapPost("/register", async (RegisterRequest req, AppDbContext db, IJsonLocalizer loc, HttpContext context, LinkGenerator linkGenerator) =>
        {
            if (await db.Users.AnyAsync(u => u.Username == req.Username))
            {
                throw new ConflictException(loc["UsernameTaken"]);
            }
                
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = req.Username,
                Email = req.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                CreatedAt = DateTime.UtcNow,
                Detail = new UserDetail 
                {
                    Id = Guid.NewGuid(),
                    AvatarUrl = req.Username.Substring(0, 1).ToUpper()
                }
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            
            var resource = new HypermediaWrapper<object>(new { Message = "Kayıt başarılı." });
            resource.Links.Add(new LinkResource("login", linkGenerator.GetPathByName(context, "Login")!, "POST"));
            
            return Results.Created($"/api/users/{user.Id}", resource);
        })
        .WithName("Register")
        .WithSummary("Sisteme yeni bir kullanıcı kaydeder")
        .Produces<HypermediaWrapper<object>>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .AddEndpointFilter<ValidationFilter<RegisterRequest>>()
        .AddEndpointFilter<RedisIdempotencyFilter>();

        group.MapPost("/login", async (LoginRequest req, AppDbContext db, IJsonLocalizer loc, HttpContext context, LinkGenerator linkGenerator, ITokenService tokenService) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.UsernameOrEmail || u.Email == req.UsernameOrEmail);
            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            {
                var isEmail = req.UsernameOrEmail.Contains('@');
                var errorMsg = isEmail ? loc["InvalidEmailOrPassword"] : loc["InvalidUsernameOrPassword"];
                throw new AppException(errorMsg, HttpStatusCode.Unauthorized);
            }
                
            var tokenString = tokenService.GenerateToken(user);
            var refreshTokenString = tokenService.GenerateRefreshToken();
            
            user.RefreshToken = refreshTokenString;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await db.SaveChangesAsync();
            
            // BFF Security: HttpOnly, Secure Cookie (Token'ı payload'da dönme!)
            context.Response.Cookies.Append("X-Access-Token", tokenString, new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // HTTPS ortamında çalışırken
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddMinutes(15) // Kısa ömürlü
            });
            
            context.Response.Cookies.Append("X-Refresh-Token", refreshTokenString, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(7) // Uzun ömürlü
            });

            var authRes = new AuthResponse { Token = "Hidden for security. Check cookies.", Username = user.Username };
            
            var resource = new HypermediaWrapper<AuthResponse>(authRes);
            resource.Links.Add(new LinkResource("self", linkGenerator.GetPathByName(context, "Login")!, "POST"));
            
            return Results.Ok(resource);
        })
        .WithName("Login")
        .WithSummary("Kullanıcı girişi yapar ve JWT döner")
        .Produces<HypermediaWrapper<AuthResponse>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .AddEndpointFilter<ValidationFilter<LoginRequest>>();

        group.MapPost("/refresh", async (HttpContext context, AppDbContext db, ITokenService tokenService) =>
        {
            var oldRefreshToken = context.Request.Cookies["X-Refresh-Token"];
            if (string.IsNullOrEmpty(oldRefreshToken))
            {
                return Results.Unauthorized();
            }

            // DB'den Refresh Token eşleşmesi ve süre kontrolü
            var user = await db.Users.FirstOrDefaultAsync(u => u.RefreshToken == oldRefreshToken);
            if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
            {
                return Results.Unauthorized();
            }

            // Yeni Token'ları üret
            var newAccessToken = tokenService.GenerateToken(user);
            var newRefreshToken = tokenService.GenerateRefreshToken();

            // DB'yi güncelle
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await db.SaveChangesAsync();

            // Yeni Cookie'leri ayarla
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

            return Results.Ok(new { Message = "Tokens refreshed successfully." });
        })
        .WithName("RefreshToken")
        .WithSummary("Refresh token kullanarak yeni bir Access Token alır")
        .Produces<object>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
