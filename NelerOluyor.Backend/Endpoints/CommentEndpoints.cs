using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Endpoints;

public static class CommentEndpoints
{
    public static void MapCommentEndpoints(this IEndpointRouteBuilder app)
    {
        var commentsGroup = app.MapGroup("/api/comments");

        commentsGroup.MapGet("/", async (string url, string? sort, int? page, int? pageSize, ClaimsPrincipal? userClaims, AppDbContext db, JsonLocalizer loc) =>
        {
            Guid? userId = null;
            var nameId = userClaims?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(nameId, out var parsed)) userId = parsed;

            var query = db.Comments
                .Include(c => c.User)
                .Where(c => c.Url == url);
                
            if (sort == "popular")
                query = query.OrderByDescending(c => c.Upvotes - c.Downvotes);
            else
                query = query.OrderByDescending(c => c.CreatedAt);

            int pageNumber = page ?? 1;
            int size = pageSize ?? 10;
            
            var commentsRaw = await query
                .Skip((pageNumber - 1) * size)
                .Take(size)
                .Select(c => new
                {
                    c.Id,
                    c.Url,
                    c.Content,
                    Username = c.User.Username,
                    c.CreatedAt,
                    Reactions = db.Reactions.Where(r => r.CommentId == c.Id).ToList()
                })
                .ToListAsync();

            var comments = commentsRaw.Select(c => new CommentDto
            {
                Id = c.Id,
                Url = c.Url,
                Content = c.Content,
                Username = c.Username,
                CreatedAt = c.CreatedAt,
                Reactions = c.Reactions
                    .GroupBy(r => r.Emoji)
                    .Select(g => new ReactionDto
                    {
                        Emoji = g.Key,
                        Count = g.Count(),
                        DidIReact = userId.HasValue && g.Any(r => r.UserId == userId.Value)
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList()
            }).ToList();
                
            return ResponseHelper.Ok(comments, "Yorumlar getirildi.");
        });

        commentsGroup.MapGet("/discover", async (AppDbContext db) =>
        {
            var topUrls = await db.Comments
                .GroupBy(c => c.Url)
                .Select(g => new DiscoverDto
                {
                    Url = g.Key,
                    CommentCount = g.Count(),
                    TotalUpvotes = g.Sum(c => c.Upvotes)
                })
                .OrderByDescending(x => x.TotalUpvotes + x.CommentCount)
                .Take(10)
                .ToListAsync();
                
            return ResponseHelper.Ok(topUrls, "Keşfet verileri getirildi.");
        });

        commentsGroup.MapPost("/", [Authorize] async (CreateCommentRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
        {
            var userIdStr = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdStr, out var userId)) 
                return ResponseHelper.Error(loc["UserNotFound"] ?? "Unauthorized", 401);
            
            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                Url = req.Url,
                Content = req.Content,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };
            
            db.Comments.Add(comment);

            var mentionedUsernames = System.Text.RegularExpressions.Regex.Matches(req.Content, @"@([a-zA-Z0-9_.]+)")
                .Select(m => m.Groups[1].Value)
                .Distinct()
                .ToList();
                
            if (mentionedUsernames.Any())
            {
                var mentionedUsers = await db.Users.Where(u => mentionedUsernames.Contains(u.Username)).ToListAsync();
                var currentUsername = userClaims.FindFirst(ClaimTypes.Name)?.Value ?? "Birisi";
                
                foreach (var u in mentionedUsers)
                {
                    if (u.Id != userId)
                    {
                        db.Notifications.Add(new Notification
                        {
                            Id = Guid.NewGuid(),
                            UserId = u.Id,
                            Type = "Mention",
                            Message = $"{currentUsername} sizi bir yorumda etiketledi.",
                            Url = req.Url
                        });
                    }
                }
            }

            await db.SaveChangesAsync();
            return ResponseHelper.Ok<object>(null, "Yorum eklendi.", 201);
        });

        commentsGroup.MapPost("/{id:guid}/vote", [Authorize] async (Guid id, VoteRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var comment = await db.Comments.FindAsync(id);
            if (comment == null) return ResponseHelper.Error("Yorum bulunamadı", 404);
            
            var existing = await db.Reactions.FirstOrDefaultAsync(r => r.CommentId == id && r.UserId == userId);
            if (existing != null)
            {
                if (existing.Emoji == req.Emoji)
                {
                    db.Reactions.Remove(existing);
                }
                else
                {
                    existing.Emoji = req.Emoji;
                }
            }
            else
            {
                db.Reactions.Add(new Reaction
                {
                    Id = Guid.NewGuid(),
                    CommentId = id,
                    UserId = userId,
                    Emoji = req.Emoji
                });
            }
            
            await db.SaveChangesAsync();
            return ResponseHelper.Ok<object>(null, "Oy kaydedildi.");
        });

        commentsGroup.MapPost("/{id:guid}/report", [Authorize] async (Guid id, ReportRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
        {
            var comment = await db.Comments.FindAsync(id);
            if (comment == null) return ResponseHelper.Error("Yorum bulunamadı", 404);
            
            return ResponseHelper.Ok<object>(null, "Raporunuz alındı.");
        });

        commentsGroup.MapDelete("/{id:guid}", [Authorize] async (Guid id, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var comment = await db.Comments.FindAsync(id);
            if (comment == null) return ResponseHelper.Error("Yorum bulunamadı", 404);
            if (comment.UserId != userId) return ResponseHelper.Error("Yetkisiz işlem", 403);
            
            db.Comments.Remove(comment);
            await db.SaveChangesAsync();
            return ResponseHelper.Ok<object>(null, "Yorum silindi.");
        });
    }
}
