using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using NelerOluyor.Backend.Hubs;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.Constants;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Infrastructure.Implementations;

/// <summary>
/// Outbox mesajlarını SignalR üzerinden ilgili gruba/kullanıcıya yayınlar.
/// 
/// Desteklenen EventType'lar:
///   - "NewComment"       → İlgili URL grubuna yeni yorum broadcast'i
///   - "ReactionUpdated"  → İlgili URL grubuna reaction güncellemesi
///   - "NewNotification"  → İlgili kullanıcıya kişisel bildirim
/// </summary>
public class SignalREventDispatcher(
    IHubContext<CommentHub> commentHub,
    ILogger<SignalREventDispatcher> logger) : IEventDispatcher
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Dispatching event {EventType} (Id: {MessageId})",
            message.EventType, message.Id);

        switch (message.EventType)
        {
            case EventTypes.NewComment:
                await HandleNewCommentAsync(message, cancellationToken);
                break;

            case EventTypes.ReactionUpdated:
                await HandleReactionUpdatedAsync(message, cancellationToken);
                break;

            case EventTypes.NewNotification:
                await HandleNewNotificationAsync(message, cancellationToken);
                break;

            default:
                logger.LogWarning(
                    "Unknown EventType '{EventType}' for OutboxMessage {MessageId}. Skipping.",
                    message.EventType, message.Id);
                break;
        }
    }

    private async Task HandleNewCommentAsync(OutboxMessage message, CancellationToken ct)
    {
        var payload = Deserialize<NewCommentPayload>(message.Payload);
        if (payload is null) return;

        await commentHub.Clients
            .Group(CommentHub.GetGroupName(payload.Url))
            .SendAsync("NewComment", payload.Comment, ct);

        logger.LogInformation("Broadcasted NewComment to room '{Url}'", payload.Url);
    }

    private async Task HandleReactionUpdatedAsync(OutboxMessage message, CancellationToken ct)
    {
        var payload = Deserialize<ReactionUpdatedPayload>(message.Payload);
        if (payload is null) return;

        await commentHub.Clients
            .Group(CommentHub.GetGroupName(payload.Url))
            .SendAsync("ReactionUpdated", new
            {
                payload.CommentId,
                payload.Reactions
            }, ct);

        logger.LogInformation("Broadcasted ReactionUpdated to room '{Url}'", payload.Url);
    }

    private async Task HandleNewNotificationAsync(OutboxMessage message, CancellationToken ct)
    {
        var payload = Deserialize<NewNotificationPayload>(message.Payload);
        if (payload is null) return;

        await commentHub.Clients
            .Group(CommentHub.GetUserGroupName(payload.UserId.ToString()))
            .SendAsync("NewNotification", payload.Notification, ct);

        logger.LogInformation("Pushed NewNotification to user '{UserId}'", payload.UserId);
    }

    private T? Deserialize<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Failed to deserialize payload: {Json}", json);
            return default;
        }
    }

    // ── Payload modelleri ──────────────────────────────────────────────────

    private record NewCommentPayload(string Url, CommentDto Comment);

    private record ReactionUpdatedPayload(string Url, Guid CommentId, List<ReactionDto> Reactions);

    private record NewNotificationPayload(Guid UserId, NotificationDto Notification);
}
