using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Services;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app, IConfiguration configuration)
    {
        var authGroup = app.MapGroup("/api/auth");
        
        var tokenSection = configuration.GetSection("Token");
        var jwtKey = tokenSection["SecurityKey"] ?? "VerySecretAndLongKeyNelerOluyor123456789";
        var jwtIssuer = tokenSection["Issuer"] ?? "NelerOluyor";

        authGroup.MapGet("/generate-username", () => 
        {
            var random = new Random();
            return ResponseHelper.Ok($"user_{random.Next(10000, 99999)}", "Username generated.");
        });

        authGroup.MapPost("/forgot-password", async (ForgotPasswordRequest req, AppDbContext db, IEmailService emailService, JsonLocalizer loc) =>
        {
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null)
            {
                // Güvenlik gereği her halükarda başarılı dön.
                return ResponseHelper.Ok<object>(null, "Kod gönderildi.");
            }
            
            // Rastgele 6 haneli kod
            var code = new Random().Next(100000, 999999).ToString();
            if (user.Detail != null)
            {
                user.Detail.ResetCode = code;
                user.Detail.ResetCodeExpires = DateTime.UtcNow.AddHours(2);
                await db.SaveChangesAsync();
            }
            
            // Mail gönder
            await emailService.SendPasswordResetEmailAsync(user.Email, user.Username, code);
            
            return ResponseHelper.Ok<object>(null, "Kod gönderildi.");
        });

        authGroup.MapPost("/reset-password", async (VerifyResetCodeRequest req, AppDbContext db, JsonLocalizer loc) =>
        {
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null || user.Detail?.ResetCode != req.Code || user.Detail?.ResetCodeExpires < DateTime.UtcNow)
            {
                return ResponseHelper.Error(loc["InvalidCode"] ?? "Geçersiz veya süresi dolmuş kod.", 400);
            }
            
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            if (user.Detail != null)
            {
                user.Detail.ResetCode = null;
                user.Detail.ResetCodeExpires = null;
            }
            await db.SaveChangesAsync();
            
            return ResponseHelper.Ok<object>(null, "Şifre güncellendi.");
        });

        authGroup.MapPost("/register", async (RegisterRequest req, AppDbContext db, JsonLocalizer loc) =>
        {
            if (await db.Users.AnyAsync(u => u.Username == req.Username))
                return ResponseHelper.Error(loc["UsernameTaken"], 400);
                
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
            
            return ResponseHelper.Ok<object>(null, "Kayıt başarılı.");
        });

        authGroup.MapPost("/login", async (LoginRequest req, AppDbContext db, JsonLocalizer loc) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.UsernameOrEmail || u.Email == req.UsernameOrEmail);
            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            {
                var isEmail = req.UsernameOrEmail.Contains('@');
                var errorMsg = isEmail ? loc["InvalidEmailOrPassword"] : loc["InvalidUsernameOrPassword"];
                return ResponseHelper.Error(errorMsg, 401);
            }
                
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            };
            
            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtIssuer,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), SecurityAlgorithms.HmacSha256)
            );
            
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            var authRes = new AuthResponse { Token = tokenString, Username = user.Username };
            
            return ResponseHelper.Ok(authRes, "Giriş başarılı.");
        });
    }
}
