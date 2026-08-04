using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Features.Comments;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles;

/// <summary>
/// Kullanıcı profili iş mantığı implementasyonu.
/// </summary>
public class ProfileService(AppDbContext db, IJsonLocalizer localizer) : IProfileService
{
    public async Task<UserProfileDto> GetProfileAsync(Guid userId)
    {
        var user = await db.Users
            .Include(u => u.Detail)
            .FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException("User", userId);

        return new UserProfileDto
        {
            Username = user.Username,
            Email = user.Email,
            AvatarUrl = user.Detail?.AvatarUrl,
            ReceiveNewsletter = user.Detail?.ReceiveNewsletter ?? false,
            ReceiveNotifications = user.Detail?.ReceiveNotifications ?? false
        };
    }

    public async Task UpdateAvatarAsync(Guid userId, string avatarUrl)
    {
        var detail = await db.UserDetails.FirstOrDefaultAsync(d => d.UserId == userId);
        if (detail == null)
        {
            detail = new UserDetail { Id = Guid.NewGuid(), UserId = userId };
            db.UserDetails.Add(detail);
        }

        detail.AvatarUrl = avatarUrl;
        await db.SaveChangesAsync();
    }

    public async Task UpdatePasswordAsync(Guid userId, string currentPassword, string newPassword)
    {
        var user = await db.Users.FindAsync(userId)
            ?? throw new NotFoundException("User", userId);

        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            throw new AppException("Mevcut şifre hatalı.", System.Net.HttpStatusCode.BadRequest);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await db.SaveChangesAsync();
    }

    public async Task UpdateUsernameAsync(Guid userId, string newUsername)
    {
        if (string.IsNullOrWhiteSpace(newUsername))
            throw new AppException("Geçersiz kullanıcı adı", System.Net.HttpStatusCode.BadRequest);

        if (await db.Users.AnyAsync(u => u.Username == newUsername && u.Id != userId))
            throw new ConflictException(localizer["UsernameTaken"] ?? "Bu kullanıcı adı zaten alınmış.");

        var user = await db.Users.FindAsync(userId)
            ?? throw new NotFoundException("User", userId);

        user.Username = newUsername;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAccountAsync(Guid userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user != null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync();
        }
    }

    public async Task<List<CommentDto>> GetMyCommentsAsync(Guid userId)
    {
        var commentsRaw = await db.Comments
            .Include(c => c.User)
                .ThenInclude(u => u.Detail)
            .Include(c => c.Reactions)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return commentsRaw.Select(c => c.ToDto(userId)).ToList();
    }
}
