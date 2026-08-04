using Microsoft.EntityFrameworkCore;
using NelerOluyor.Models;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Notifications;

/// <summary>
/// Bildirim iş mantığı implementasyonu.
/// </summary>
public class NotificationService(AppDbContext db) : INotificationService
{
    public async Task<List<NotificationDto>> GetNotificationsAsync(Guid userId)
    {
        return await db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Type = n.Type,
                Message = n.Message,
                Url = n.Url,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();
    }

    public async Task MarkAsReadAsync(Guid notificationId, Guid userId)
    {
        var notif = await db.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notif != null)
        {
            notif.IsRead = true;
            await db.SaveChangesAsync();
        }
    }
}
