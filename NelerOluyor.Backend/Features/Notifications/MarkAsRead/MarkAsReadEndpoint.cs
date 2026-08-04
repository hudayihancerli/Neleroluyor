using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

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
        [FromServices] INotificationService notificationService,
        [FromServices] IResponseHelper res)
    {
        var userId = userClaims.GetUserId();
        await notificationService.MarkAsReadAsync(id, userId);
        return res.Ok<object>(null);
    }
}
