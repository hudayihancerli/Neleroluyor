using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.Constants;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Comments;

/// <summary>
/// Yorum iş mantığı implementasyonu.
/// Tüm veri erişimi ve domain kuralları bu katmanda yönetilir.
/// Endpoint'ler yalnızca HTTP concern'lerini (request/response) yönetir.
/// </summary>
public class CommentService(AppDbContext db) : ICommentService
{
    public async Task<CreateCommentResult> CreateCommentAsync(
        CreateCommentRequest request, Guid userId, string username)
    {
        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Url = request.Url,
            Content = request.Content,
            UserId = userId,
            ParentCommentId = request.ParentCommentId,
            CreatedAt = DateTime.UtcNow
        };

        db.Comments.Add(comment);

        // Mention (@kullanıcı) tespiti ve bildirim oluşturma
        var mentionedUsernames = Regex.Matches(request.Content, @"@([a-zA-Z0-9_.]+)")
            .Select(m => m.Groups[1].Value)
            .Distinct()
            .ToList();

        List<NotificationDto> notificationDtos = [];

        if (mentionedUsernames.Count != 0)
        {
            var mentionedUsers = await db.Users
                .Where(u => mentionedUsernames.Contains(u.Username))
                .ToListAsync();

            foreach (var u in mentionedUsers)
            {
                if (u.Id == userId) continue;

                var notif = new Notification
                {
                    Id = Guid.NewGuid(),
                    UserId = u.Id,
                    Type = NotificationTypes.Mention,
                    Message = $"{username} sizi bir yorumda etiketledi.",
                    Url = request.Url
                };
                db.Notifications.Add(notif);
                notificationDtos.Add(notif.ToDto());
            }
        }

        await db.SaveChangesAsync();

        var commentDto = new CommentDto
        {
            Id = comment.Id,
            Url = comment.Url,
            Content = comment.Content,
            Username = username,
            CreatedAt = comment.CreatedAt,
            ParentCommentId = comment.ParentCommentId,
            Reactions = []
        };

        return new CreateCommentResult(commentDto, request.Url, notificationDtos);
    }

    public async Task<List<CommentDto>> GetCommentsAsync(
        string url, string? sort, int page, int pageSize, Guid? currentUserId)
    {
        var query = db.Comments
            .Include(c => c.User)
                .ThenInclude(u => u.Detail)
            .Include(c => c.Reactions)
            .Include(c => c.Replies)
                .ThenInclude(r => r.User)
                    .ThenInclude(u => u.Detail)
            .Include(c => c.Replies)
                .ThenInclude(r => r.Reactions)
            .Where(c => c.Url == url && c.ParentCommentId == null);

        query = sort == "popular"
            ? query.OrderByDescending(c => c.Reactions.Count)
            : query.OrderByDescending(c => c.CreatedAt);

        var commentsRaw = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return commentsRaw.Select(c => c.ToDto(currentUserId)).ToList();
    }

    public async Task<VoteCommentResult> VoteCommentAsync(Guid commentId, string emoji, Guid userId)
    {
        var comment = await db.Comments.FindAsync(commentId)
            ?? throw new NotFoundException("Comment", commentId);

        var existing = await db.Reactions
            .FirstOrDefaultAsync(r => r.CommentId == commentId && r.UserId == userId);

        if (existing != null)
        {
            if (existing.Emoji == emoji)
            {
                // Aynı emoji tekrar seçildiyse reaction kaldırılır (toggle)
                db.Reactions.Remove(existing);
            }
            else
            {
                // Farklı emoji seçildiyse reaction güncellenir
                existing.Emoji = emoji;
            }
        }
        else
        {
            db.Reactions.Add(new Reaction
            {
                Id = Guid.NewGuid(),
                CommentId = commentId,
                UserId = userId,
                Emoji = emoji
            });
        }

        await db.SaveChangesAsync();

        var updatedReactions = await db.Reactions
            .Where(r => r.CommentId == commentId)
            .GroupBy(r => r.Emoji)
            .Select(g => new ReactionDto
            {
                Emoji = g.Key,
                Count = g.Count(),
                DidIReact = g.Any(r => r.UserId == userId)
            })
            .OrderByDescending(r => r.Count)
            .ToListAsync();

        return new VoteCommentResult(commentId, comment.Url, updatedReactions);
    }

    public async Task DeleteCommentAsync(Guid commentId, Guid userId)
    {
        var comment = await db.Comments.FindAsync(commentId)
            ?? throw new NotFoundException("Comment", commentId);

        if (comment.UserId != userId)
            throw new AppException("Yetkisiz işlem", System.Net.HttpStatusCode.Forbidden);

        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
    }

    public async Task<List<DiscoverDto>> GetDiscoverAsync()
    {
        return await db.Comments
            .GroupBy(c => c.Url)
            .Select(g => new DiscoverDto
            {
                Url = g.Key,
                CommentCount = g.Count(),
                TotalUpvotes = db.Reactions.Count(r => g.Select(c => c.Id).Contains(r.CommentId))
            })
            .OrderByDescending(x => x.TotalUpvotes + x.CommentCount)
            .Take(10)
            .ToListAsync();
    }

    public async Task ReportCommentAsync(Guid commentId, string reason, Guid userId)
    {
        var exists = await db.Comments.AnyAsync(c => c.Id == commentId);
        if (!exists)
            throw new NotFoundException("Comment", commentId);

        // TODO: Report entity oluşturulup DB'ye kaydedilecek
        // Şu an sadece doğrulama yapılıyor
    }
}
