using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Hubs;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Comments.VoteComment;

public class VoteCommentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/comments/{id:guid}/vote", HandleAsync)
           .RequireAuthorization()
           .WithTags("Comments")
           .WithName("VoteComment")
           .WithSummary("Bir yoruma oy (reaction) verir");
    }

    private async Task<IResult> HandleAsync(
        Guid id,
        [FromBody] VoteRequest req,
        ClaimsPrincipal userClaims,
        [FromServices] ICommentService commentService,
        [FromServices] IResponseHelper res,
        [FromServices] IHubContext<CommentHub> hubContext)
    {
        var userId = userClaims.GetUserId();

        var result = await commentService.VoteCommentAsync(id, req.Emoji, userId);

        // ── SignalR Broadcast ──────────────────────────────────────────────
        await hubContext.Clients
            .Group(CommentHub.GetGroupName(result.Url))
            .SendAsync("ReactionUpdated", new
            {
                CommentId = result.CommentId,
                Reactions = result.Reactions
            });

        return res.Ok<object>(null, "Oy kaydedildi.");
    }
}
