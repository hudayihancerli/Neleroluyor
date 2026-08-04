using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Auth;

/// <summary>
/// Kimlik doğrulama işlemleri için iş mantığı arayüzü.
/// </summary>
public interface IAuthService
{
    /// <summary>Kullanıcı girişi. Başarılıysa User, token ve refresh token döner.</summary>
    Task<LoginResult> LoginAsync(LoginRequest request);

    /// <summary>Yeni kullanıcı kaydı.</summary>
    Task RegisterAsync(RegisterRequest request);

    /// <summary>Refresh token ile yeni token çifti üretir.</summary>
    Task<RefreshTokenResult> RefreshTokenAsync(string oldRefreshToken);

    /// <summary>Şifre sıfırlama kodu gönderir.</summary>
    Task ForgotPasswordAsync(string email);

    /// <summary>Sıfırlama kodu ile yeni şifre belirler.</summary>
    Task ResetPasswordAsync(VerifyResetCodeRequest request);

    /// <summary>Rastgele benzersiz bir kullanıcı adı üretir.</summary>
    Task<string> GenerateUsernameAsync(string languageCode);
}

/// <summary>Login operasyonunun sonuç modeli.</summary>
public record LoginResult(string AccessToken, string RefreshToken, string Username);

/// <summary>RefreshToken operasyonunun sonuç modeli.</summary>
public record RefreshTokenResult(string AccessToken, string RefreshToken);
