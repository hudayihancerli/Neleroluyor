using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Backend.Hubs;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Comments.CreateComment;

public class CreateCommentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/comments", HandleAsync)
           .RequireAuthorization()
           .RequireRateLimiting("CommentLimit") // 5 dakikada max 20 yorum
           .WithTags("Comments")
           .WithName("CreateComment")
           .WithSummary("Yeni bir yorum ekler")
           .AddEndpointFilter<ValidationFilter<CreateCommentRequest>>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] CreateCommentRequest req,
        ClaimsPrincipal userClaims,
        [FromServices] ICommentService commentService,
        [FromServices] IResponseHelper res,
        [FromServices] IHubContext<CommentHub> hubContext)
    {
        var userId = userClaims.GetUserId();
        var username = userClaims.GetUsername();

        var result = await commentService.CreateCommentAsync(req, userId, username);

        // ── SignalR Broadcast ──────────────────────────────────────────────
        // 1. Aynı URL odasındaki herkese yeni yorumu gönder
        await hubContext.Clients
            .Group(CommentHub.GetGroupName(result.Url))
            .SendAsync("NewComment", result.Comment);

        // 2. Mention bildirimleri için etkilenen kullanıcılara push
        foreach (var notif in result.Notifications)
        {
            await hubContext.Clients
                .Group(CommentHub.GetUserGroupName(notif.Id.ToString()))
                .SendAsync("NewNotification", notif);
        }

        return res.Created<object>(null, "Yorum eklendi.");
    }
}
