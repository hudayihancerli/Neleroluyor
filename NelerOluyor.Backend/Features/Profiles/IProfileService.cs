using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles;

/// <summary>
/// Kullanıcı profili işlemleri için iş mantığı arayüzü.
/// </summary>
public interface IProfileService
{
    /// <summary>Kullanıcı profilini getirir.</summary>
    Task<UserProfileDto> GetProfileAsync(Guid userId);

    /// <summary>Profil resmini günceller.</summary>
    Task UpdateAvatarAsync(Guid userId, string avatarUrl);

    /// <summary>Şifreyi günceller.</summary>
    Task UpdatePasswordAsync(Guid userId, string currentPassword, string newPassword);

    /// <summary>Kullanıcı adını günceller.</summary>
    Task UpdateUsernameAsync(Guid userId, string newUsername);

    /// <summary>Hesabı kalıcı olarak siler.</summary>
    Task DeleteAccountAsync(Guid userId);

    /// <summary>Kullanıcının kendi yorumlarını getirir.</summary>
    Task<List<CommentDto>> GetMyCommentsAsync(Guid userId);
}
