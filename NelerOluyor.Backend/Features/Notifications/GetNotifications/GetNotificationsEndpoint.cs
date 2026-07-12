using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Notifications.GetNotifications;

public class GetNotificationsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/notifications", HandleAsync)
           .RequireAuthorization()
           .WithTags("Notifications")
           .WithName("GetNotifications")
           .WithSummary("Kullanıcının bildirimlerini listeler");
    }

    private async Task<IResult> HandleAsync(
        ClaimsPrincipal userClaims, 
        [FromServices] AppDbContext db, 
        [FromServices] IResponseHelper res)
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
    }
}
