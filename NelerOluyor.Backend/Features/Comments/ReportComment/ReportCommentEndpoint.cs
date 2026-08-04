using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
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
        [FromServices] ICommentService commentService,
        [FromServices] IResponseHelper res)
    {
        var userId = userClaims.GetUserId();
        await commentService.ReportCommentAsync(id, req.Reason, userId);
        return res.Ok<object>(null, "Raporunuz alındı.");
    }
}
