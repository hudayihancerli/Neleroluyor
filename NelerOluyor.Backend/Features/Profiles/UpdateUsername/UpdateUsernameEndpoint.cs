using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles.UpdateUsername;

public class UpdateUsernameEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapPut("/username", async (
            UpdateUsernameRequest req,
            ClaimsPrincipal userClaims,
            [FromServices] IProfileService profileService,
            [FromServices] IResponseHelper res) =>
        {
            var userId = userClaims.GetUserId();
            await profileService.UpdateUsernameAsync(userId, req.NewUsername);
            return res.Ok<object>(null, "Kullanıcı adı güncellendi.");
        });
    }
}
