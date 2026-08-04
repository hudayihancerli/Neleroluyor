using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

namespace NelerOluyor.Backend.Features.Profiles.GetMyComments;

public class GetMyCommentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapGet("/mycomments", async (
            ClaimsPrincipal userClaims,
            [FromServices] IProfileService profileService,
            [FromServices] IResponseHelper res) =>
        {
            var userId = userClaims.GetUserId();
            var comments = await profileService.GetMyCommentsAsync(userId);
            return res.Ok(comments, "Yorumlarınız getirildi.");
        });
    }
}
