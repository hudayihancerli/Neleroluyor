using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;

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
        [FromServices] AppDbContext db, 
        [FromServices] IResponseHelper res)
    {
        var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var comment = await db.Comments.FindAsync(id);
        if (comment == null) return res.Error("Yorum bulunamadı", 404);
        if (comment.UserId != userId) return res.Error("Yetkisiz işlem", 403);
        
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        return res.Ok<object>(null, "Yorum silindi.");
    }
}
