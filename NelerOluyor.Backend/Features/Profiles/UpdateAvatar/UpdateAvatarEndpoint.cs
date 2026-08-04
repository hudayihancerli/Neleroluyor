using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles.UpdateAvatar;

public class UpdateAvatarEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapPut("/avatar", async (
            UpdateAvatarRequest req,
            ClaimsPrincipal userClaims,
            [FromServices] IProfileService profileService,
            [FromServices] IResponseHelper res) =>
        {
            var userId = userClaims.GetUserId();
            await profileService.UpdateAvatarAsync(userId, req.AvatarUrl);
            return res.Ok<object>(null, "Profil resmi güncellendi.");
        });
    }
}
