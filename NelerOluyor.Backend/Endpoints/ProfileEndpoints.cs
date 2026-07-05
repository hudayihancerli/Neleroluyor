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

public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        var profileGroup = app.MapGroup("/api/profile").RequireAuthorization();

        profileGroup.MapGet("/", async (ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user == null) return ResponseHelper.Error("Kullanıcı bulunamadı", 404);
            
            var dto = new UserProfileDto
            {
                Username = user.Username,
                Email = user.Email,
                AvatarUrl = user.Detail?.AvatarUrl,
                ReceiveNewsletter = user.Detail?.ReceiveNewsletter ?? false,
                ReceiveNotifications = user.Detail?.ReceiveNotifications ?? false
            };
            return ResponseHelper.Ok(dto);
        });

        profileGroup.MapGet("/mycomments", async (ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var commentsRaw = await db.Comments
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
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
                        DidIReact = g.Any(r => r.UserId == userId)
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList()
            }).ToList();
                
            return ResponseHelper.Ok(comments, "Yorumlarınız getirildi.");
        });

        profileGroup.MapPut("/username", async (UpdateUsernameRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (string.IsNullOrWhiteSpace(req.NewUsername)) return ResponseHelper.Error("Geçersiz kullanıcı adı", 400);
            
            if (await db.Users.AnyAsync(u => u.Username == req.NewUsername && u.Id != userId))
                return ResponseHelper.Error(loc["UsernameTaken"] ?? "Bu kullanıcı adı zaten alınmış.", 400);
                
            var user = await db.Users.FindAsync(userId);
            if (user == null) return ResponseHelper.Error("User not found", 404);
            
            user.Username = req.NewUsername;
            await db.SaveChangesAsync();
            return ResponseHelper.Ok<object>(null, "Kullanıcı adı güncellendi.");
        });

        profileGroup.MapPut("/password", async (UpdatePasswordRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await db.Users.FindAsync(userId);
            if (user == null) return ResponseHelper.Error("User not found", 404);
            
            if (!BCrypt.Net.BCrypt.Verify(req.CurrentPassword, user.PasswordHash))
                return ResponseHelper.Error("Mevcut şifre hatalı.", 400);
                
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            await db.SaveChangesAsync();
            return ResponseHelper.Ok<object>(null, "Şifre güncellendi.");
        });

        profileGroup.MapPut("/avatar", async (UpdateAvatarRequest req, ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var detail = await db.UserDetails.FirstOrDefaultAsync(d => d.UserId == userId);
            if (detail == null)
            {
                detail = new UserDetail { Id = Guid.NewGuid(), UserId = userId };
                db.UserDetails.Add(detail);
            }
            
            detail.AvatarUrl = req.AvatarUrl;
            await db.SaveChangesAsync();
            return ResponseHelper.Ok<object>(null, "Profil resmi güncellendi.");
        });

        profileGroup.MapDelete("/", async (ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await db.Users.FindAsync(userId);
            if (user != null)
            {
                db.Users.Remove(user);
                await db.SaveChangesAsync();
            }
            return ResponseHelper.Ok<object>(null, "Hesap başarıyla silindi.");
        });
    }
}
