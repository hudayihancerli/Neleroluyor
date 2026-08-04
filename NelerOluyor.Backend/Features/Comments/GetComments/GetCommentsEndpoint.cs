using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

namespace NelerOluyor.Backend.Features.Comments.GetComments;

public class GetCommentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/comments", HandleAsync)
           .WithTags("Comments")
           .WithName("GetComments")
           .WithSummary("Yorumları getirir");
    }

    private async Task<IResult> HandleAsync(
        string url,
        string? sort,
        int? page,
        int? pageSize,
        ClaimsPrincipal? userClaims,
        [FromServices] ICommentService commentService,
        [FromServices] IResponseHelper res)
    {
        var userId = userClaims?.TryGetUserId();
        int pageNumber = page ?? 1;
        int size = pageSize ?? 10;

        var comments = await commentService.GetCommentsAsync(url, sort, pageNumber, size, userId);
        return res.Ok(comments, "Yorumlar getirildi.");
    }
}
