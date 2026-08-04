using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

namespace NelerOluyor.Backend.Features.Comments.DeleteComment;

public class DeleteCommentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/comments/{id:guid}", HandleAsync)
           .RequireAuthorization()
           .WithTags("Comments")
           .WithName("DeleteComment")
           .WithSummary("Kullanıcının kendi yorumunu siler");
    }

    private async Task<IResult> HandleAsync(
        Guid id,
        ClaimsPrincipal userClaims,
        [FromServices] ICommentService commentService,
        [FromServices] IResponseHelper res)
    {
        var userId = userClaims.GetUserId();
        await commentService.DeleteCommentAsync(id, userId);
        return res.Ok<object>(null, "Yorum silindi.");
    }
}
