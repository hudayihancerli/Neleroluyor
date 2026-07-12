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
        [FromServices] AppDbContext db, 
        [FromServices] IResponseHelper res)
    {
        Guid? userId = null;
        var nameId = userClaims?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(nameId, out var parsed)) userId = parsed;

        var query = db.Comments
            .Include(c => c.User)
            .Where(c => c.Url == url);
            
        if (sort == "popular")
            query = query.OrderByDescending(c => c.Upvotes - c.Downvotes);
        else
            query = query.OrderByDescending(c => c.CreatedAt);

        int pageNumber = page ?? 1;
        int size = pageSize ?? 10;
        
        var commentsRaw = await query
            .Skip((pageNumber - 1) * size)
            .Take(size)
            .Select(c => new
            {
                c.Id,
                c.Url,
                c.Content,
                Username = c.User.Username,
                c.CreatedAt,
                Reactions = db.Reactions.Where(r => r.CommentId == c.Id).ToList()
            })
            .ToListAsync();

        var comments = commentsRaw.Select(c => new CommentDto
        {
            Id = c.Id,
            Url = c.Url,
            Content = c.Content,
            Username = c.Username,
            CreatedAt = c.CreatedAt,
            Reactions = c.Reactions
                .GroupBy(r => r.Emoji)
                .Select(g => new ReactionDto
                {
                    Emoji = g.Key,
                    Count = g.Count(),
                    DidIReact = userId.HasValue && g.Any(r => r.UserId == userId.Value)
                })
                .OrderByDescending(r => r.Count)
                .ToList()
        }).ToList();
            
        return res.Ok(comments, "Yorumlar getirildi.");
    }
}
