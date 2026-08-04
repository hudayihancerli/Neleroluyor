using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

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
        [FromServices] INotificationService notificationService,
        [FromServices] IResponseHelper res)
    {
        var userId = userClaims.GetUserId();
        var notifs = await notificationService.GetNotificationsAsync(userId);
        return res.Ok(notifs);
    }
}
