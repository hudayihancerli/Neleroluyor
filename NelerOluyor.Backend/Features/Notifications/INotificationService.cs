using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Notifications;

/// <summary>
/// Bildirim işlemleri için iş mantığı arayüzü.
/// </summary>
public interface INotificationService
{
    /// <summary>Kullanıcının bildirimlerini listeler.</summary>
    Task<List<NotificationDto>> GetNotificationsAsync(Guid userId);

    /// <summary>Belirtilen bildirimi okundu olarak işaretler.</summary>
    Task MarkAsReadAsync(Guid notificationId, Guid userId);
}
