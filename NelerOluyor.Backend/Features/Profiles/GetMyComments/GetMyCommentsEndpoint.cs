using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles.GetMyComments;

public class GetMyCommentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapGet("/mycomments", async (ClaimsPrincipal userClaims, AppDbContext db, IResponseHelper res) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var commentsRaw = await db.Comments
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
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
                        DidIReact = g.Any(r => r.UserId == userId)
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList()
            }).ToList();
                
            return res.Ok(comments, "Yorumlarınız getirildi.");
        });
    }
}
