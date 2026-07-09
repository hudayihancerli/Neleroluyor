using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Services;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace NelerOluyor.Backend.Endpoints;

public class AuthEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var configuration = app.ServiceProvider.GetRequiredService<IConfiguration>();
        var authGroup = app.MapGroup("/api/auth");
        
        var tokenSection = configuration.GetSection("Token");
        var jwtKey = tokenSection["SecurityKey"] ?? "VerySecretAndLongKeyNelerOluyor123456789";
        var jwtIssuer = tokenSection["Issuer"] ?? "NelerOluyor";

        authGroup.MapGet("/generate-username", (IResponseHelper res) => 
        {
            var random = new Random();
            return res.Ok($"user_{random.Next(10000, 99999)}", "Username generated.");
        });

        authGroup.MapPost("/forgot-password", async (ForgotPasswordRequest req, AppDbContext db, IEmailService emailService, IJsonLocalizer loc, IResponseHelper res) =>
        {
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null)
            {
                // Güvenlik gereği her halükarda başarılı dön.
                return res.Ok<object>(null, "Kod gönderildi.");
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
            
            return res.Ok<object>(null, "Kod gönderildi.");
        });

        authGroup.MapPost("/reset-password", async (VerifyResetCodeRequest req, AppDbContext db, IJsonLocalizer loc, IResponseHelper res) =>
        {
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null || user.Detail?.ResetCode != req.Code || user.Detail?.ResetCodeExpires < DateTime.UtcNow)
            {
                return res.Error(loc["InvalidCode"]);
            }
            
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            if (user.Detail != null)
            {
                user.Detail.ResetCode = null;
                user.Detail.ResetCodeExpires = null;
            }
            await db.SaveChangesAsync();
            
            return res.Ok<object>(null, "Şifre güncellendi.");
        });

        authGroup.MapPost("/register", async (RegisterRequest req, AppDbContext db, IJsonLocalizer loc, IResponseHelper res) =>
        {
            if (await db.Users.AnyAsync(u => u.Username == req.Username))
                return res.Error(loc["UsernameTaken"]);
                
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
            
            return res.Ok<object>(null, "Kayıt başarılı.");
        });

        authGroup.MapPost("/login", async (LoginRequest req, AppDbContext db, IJsonLocalizer loc, IResponseHelper res) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.UsernameOrEmail || u.Email == req.UsernameOrEmail);
            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            {
                var isEmail = req.UsernameOrEmail.Contains('@');
                var errorMsg = isEmail ? loc["InvalidEmailOrPassword"] : loc["InvalidUsernameOrPassword"];
                return res.Error(errorMsg, 401);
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
            
            return res.Ok(authRes, "Giriş başarılı.");
        });
    }
}
