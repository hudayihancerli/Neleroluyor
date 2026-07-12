using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;
using NelerOluyor.Shared.DTOs;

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
        [FromServices] AppDbContext db, 
        [FromServices] IResponseHelper res)
    {
        var topUrls = await db.Comments
            .GroupBy(c => c.Url)
            .Select(g => new DiscoverDto
            {
                Url = g.Key,
                CommentCount = g.Count(),
                TotalUpvotes = g.Sum(c => c.Upvotes)
            })
            .OrderByDescending(x => x.TotalUpvotes + x.CommentCount)
            .Take(10)
            .ToListAsync();
            
        return res.Ok(topUrls, "Keşfet verileri getirildi.");
    }
}
