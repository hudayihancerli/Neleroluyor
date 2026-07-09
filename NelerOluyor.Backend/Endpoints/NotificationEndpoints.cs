using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;
using NelerOluyor.Shared.DTOs;
using NelerOluyor.Backend.Infrastructure.Interfaces;

namespace NelerOluyor.Backend.Endpoints;

public class NotificationEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var notificationsGroup = app.MapGroup("/api/notifications").RequireAuthorization();

        notificationsGroup.MapGet("/", async (ClaimsPrincipal userClaims, AppDbContext db, IResponseHelper res) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var notifs = await db.Notifications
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
                
            return res.Ok(notifs);
        });

        notificationsGroup.MapPut("/{id:guid}/read", async (Guid id, ClaimsPrincipal userClaims, AppDbContext db, IResponseHelper res) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var notif = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
            if (notif != null)
            {
                notif.IsRead = true;
                await db.SaveChangesAsync();
            }
            return res.Ok<object>(null);
        });
    }
}
