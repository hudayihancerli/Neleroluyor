using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

namespace NelerOluyor.Backend.Features.Comments.Discover;

public class DiscoverEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/comments/discover", HandleAsync)
           .WithTags("Comments")
           .WithName("DiscoverComments")
           .WithSummary("Keşfet için en popüler yorumları getirir");
    }

    private async Task<IResult> HandleAsync(
        [FromServices] ICommentService commentService,
        [FromServices] IResponseHelper res)
    {
        var topUrls = await commentService.GetDiscoverAsync();
        return res.Ok(topUrls, "Keşfet verileri getirildi.");
    }
}
