using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;

namespace NelerOluyor.Backend.Features.Notifications.MarkAsRead;

public class MarkAsReadEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/notifications/{id:guid}/read", HandleAsync)
           .RequireAuthorization()
           .WithTags("Notifications")
           .WithName("MarkNotificationAsRead")
           .WithSummary("Belirtilen bildirimi okundu olarak işaretler");
    }

    private async Task<IResult> HandleAsync(
        Guid id, 
        ClaimsPrincipal userClaims, 
        [FromServices] AppDbContext db, 
        [FromServices] IResponseHelper res)
    {
        var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var notif = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        if (notif != null)
        {
            notif.IsRead = true;
            await db.SaveChangesAsync();
        }
        return res.Ok<object>(null);
    }
}
