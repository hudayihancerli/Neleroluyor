using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Comments;

/// <summary>
/// Comment ve Notification entity'lerinden DTO'lara dönüşüm uzantı metotları.
/// 3 farklı endpoint'te (GetComments, GetMyComments, CreateComment) tekrarlanan
/// mapping kodunu DRY prensibine uygun olarak tek bir yerde toplar.
/// </summary>
public static class CommentMappingExtensions
{
    /// <summary>
    /// Comment entity'sini CommentDto'ya dönüştürür.
    /// Reaction gruplandırma ve reply'ların özyinelemeli (recursive) dönüşümünü içerir.
    /// </summary>
    /// <param name="comment">Dönüştürülecek Comment entity'si (User, Reactions, Replies eager-loaded olmalı)</param>
    /// <param name="currentUserId">İsteği yapan kullanıcının Id'si (DidIReact hesabı için)</param>
    public static CommentDto ToDto(this Comment comment, Guid? currentUserId = null)
    {
        return new CommentDto
        {
            Id = comment.Id,
            Url = comment.Url,
            Content = comment.Content,
            Username = comment.User?.Username ?? "Anonim",
            AvatarUrl = comment.User?.Detail?.AvatarUrl,
            CreatedAt = comment.CreatedAt,
            ParentCommentId = comment.ParentCommentId,
            Reactions = comment.Reactions
                .GroupBy(r => r.Emoji)
                .Select(g => new ReactionDto
                {
                    Emoji = g.Key,
                    Count = g.Count(),
                    DidIReact = currentUserId.HasValue && g.Any(r => r.UserId == currentUserId.Value)
                })
                .OrderByDescending(r => r.Count)
                .ToList(),
            Replies = comment.Replies?
                .OrderBy(r => r.CreatedAt)
                .Select(reply => reply.ToDto(currentUserId))
                .ToList() ?? []
        };
    }

    /// <summary>
    /// Notification entity'sini NotificationDto'ya dönüştürür.
    /// </summary>
    public static NotificationDto ToDto(this Notification notification)
    {
        return new NotificationDto
        {
            Id = notification.Id,
            Type = notification.Type,
            Message = notification.Message,
            Url = notification.Url,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };
    }
}
