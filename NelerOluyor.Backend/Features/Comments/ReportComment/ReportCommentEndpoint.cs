using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Models;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Comments.ReportComment;

public class ReportCommentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/comments/{id:guid}/report", HandleAsync)
           .RequireAuthorization()
           .WithTags("Comments")
           .WithName("ReportComment")
           .WithSummary("Bir yorumu raporlar");
    }

    private async Task<IResult> HandleAsync(
        Guid id, 
        [FromBody] ReportRequest req, 
        ClaimsPrincipal userClaims, 
        [FromServices] AppDbContext db, 
        [FromServices] IResponseHelper res)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment == null) return res.Error("Yorum bulunamadı", 404);
        
        return res.Ok<object>(null, "Raporunuz alındı.");
    }
}
