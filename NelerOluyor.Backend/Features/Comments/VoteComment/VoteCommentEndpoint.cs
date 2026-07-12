using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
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
        [FromServices] AppDbContext db, 
        [FromServices] IResponseHelper res)
    {
        var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var comment = await db.Comments.FindAsync(id);
        if (comment == null) return res.Error("Yorum bulunamadı", 404);
        
        var existing = await db.Reactions.FirstOrDefaultAsync(r => r.CommentId == id && r.UserId == userId);
        if (existing != null)
        {
            if (existing.Emoji == req.Emoji)
            {
                db.Reactions.Remove(existing);
            }
            else
            {
                existing.Emoji = req.Emoji;
            }
        }
        else
        {
            db.Reactions.Add(new Reaction
            {
                Id = Guid.NewGuid(),
                CommentId = id,
                UserId = userId,
                Emoji = req.Emoji
            });
        }
        
        await db.SaveChangesAsync();
        return res.Ok<object>(null, "Oy kaydedildi.");
    }
}
