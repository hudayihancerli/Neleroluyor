using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

namespace NelerOluyor.Backend.Features.Profiles.GetProfile;

public class GetProfileEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapGet("/", async (
            ClaimsPrincipal userClaims,
            [FromServices] IProfileService profileService,
            [FromServices] IResponseHelper res) =>
        {
            var userId = userClaims.GetUserId();
            var profile = await profileService.GetProfileAsync(userId);
            return res.Ok(profile);
        });
    }
}
