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

namespace NelerOluyor.Backend.Features.Comments.CreateComment;

public class CreateCommentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/comments", HandleAsync)
           .RequireAuthorization()
           .WithTags("Comments")
           .WithName("CreateComment")
           .WithSummary("Yeni bir yorum ekler");
    }

    private async Task<IResult> HandleAsync(
        [FromBody] CreateCommentRequest req,
        ClaimsPrincipal userClaims, 
        [FromServices] AppDbContext db, 
        [FromServices] IJsonLocalizer loc, 
        [FromServices] IResponseHelper res)
    {
        var userIdStr = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId)) 
            return res.Error(loc["UserNotFound"] ?? "Unauthorized", 401);
        
        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Url = req.Url,
            Content = req.Content,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };
        
        db.Comments.Add(comment);

        var mentionedUsernames = System.Text.RegularExpressions.Regex.Matches(req.Content, @"@([a-zA-Z0-9_.]+)")
            .Select(m => m.Groups[1].Value)
            .Distinct()
            .ToList();
            
        if (mentionedUsernames.Any())
        {
            var mentionedUsers = await db.Users.Where(u => mentionedUsernames.Contains(u.Username)).ToListAsync();
            var currentUsername = userClaims.FindFirst(ClaimTypes.Name)?.Value ?? "Birisi";
            
            foreach (var u in mentionedUsers)
            {
                if (u.Id != userId)
                {
                    db.Notifications.Add(new Notification
                    {
                        Id = Guid.NewGuid(),
                        UserId = u.Id,
                        Type = "Mention",
                        Message = $"{currentUsername} sizi bir yorumda etiketledi.",
                        Url = req.Url
                    });
                }
            }
        }

        await db.SaveChangesAsync();
        return res.Created<object>(null, "Yorum eklendi.");
    }
}
