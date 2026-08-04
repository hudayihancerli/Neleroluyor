using System.Net;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Backend.Services;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Auth;

/// <summary>
/// Kimlik doğrulama iş mantığı implementasyonu.
/// Tüm auth operasyonları (login, register, token refresh, şifre sıfırlama) bu sınıfta yönetilir.
/// </summary>
public class AuthService(
    AppDbContext db,
    ITokenService tokenService,
    IEmailService emailService,
    IUsernameGeneratorService usernameGenerator,
    IJsonLocalizer localizer) : IAuthService
{
    private const int RefreshTokenExpiryDays = 7;

    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            var isEmail = request.UsernameOrEmail.Contains('@');
            var errorMsg = isEmail
                ? localizer.GetString("InvalidEmailOrPassword")
                : localizer.GetString("InvalidUsernameOrPassword");
            throw new AppException(errorMsg, HttpStatusCode.Unauthorized);
        }

        var accessToken = tokenService.GenerateToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);
        await db.SaveChangesAsync();

        return new LoginResult(accessToken, refreshToken, user.Username);
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        if (await db.Users.AnyAsync(u => u.Username == request.Username))
        {
            throw new ConflictException(localizer["UsernameTaken"]);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow,
            Detail = new UserDetail
            {
                Id = Guid.NewGuid(),
                AvatarUrl = request.Username[..1].ToUpper()
            }
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    public async Task<RefreshTokenResult> RefreshTokenAsync(string oldRefreshToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.RefreshToken == oldRefreshToken);
        if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
        {
            throw new AppException("Geçersiz veya süresi dolmuş refresh token", HttpStatusCode.Unauthorized);
        }

        var newAccessToken = tokenService.GenerateToken(user);
        var newRefreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);
        await db.SaveChangesAsync();

        return new RefreshTokenResult(newAccessToken, newRefreshToken);
    }

    public async Task ForgotPasswordAsync(string email)
    {
        var user = await db.Users
            .Include(u => u.Detail)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null) return; // Güvenlik: kullanıcı var/yok bilgisini sızdırma

        // System.Random yerine kriptografik olarak güvenli RNG kullan
        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

        if (user.Detail != null)
        {
            user.Detail.ResetCode = code;
            user.Detail.ResetCodeExpires = DateTime.UtcNow.AddHours(2);
            await db.SaveChangesAsync();
        }

        await emailService.SendPasswordResetEmailAsync(user.Email, user.Username, code);
    }

    public async Task ResetPasswordAsync(VerifyResetCodeRequest request)
    {
        var user = await db.Users
            .Include(u => u.Detail)
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || user.Detail?.ResetCode != request.Code || user.Detail?.ResetCodeExpires < DateTime.UtcNow)
        {
            throw new AppException(localizer["InvalidCode"], HttpStatusCode.BadRequest);
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        if (user.Detail != null)
        {
            user.Detail.ResetCode = null;
            user.Detail.ResetCodeExpires = null;
        }
        await db.SaveChangesAsync();
    }

    public async Task<string> GenerateUsernameAsync(string languageCode)
    {
        string username = string.Empty;
        bool isUnique = false;

        for (int i = 0; i < 5; i++)
        {
            var lang = languageCode.Split('-')[0];
            username = usernameGenerator.GenerateUsername(lang);

            var exists = await db.Users.AnyAsync(u => u.Username == username);
            if (!exists)
            {
                isUnique = true;
                break;
            }
        }

        if (!isUnique)
        {
            username += Guid.NewGuid().ToString("N")[..4];
        }

        return username;
    }
}
