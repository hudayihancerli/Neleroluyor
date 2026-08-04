using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles.UpdatePassword;

public class UpdatePasswordEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapPut("/password", async (
            UpdatePasswordRequest req,
            ClaimsPrincipal userClaims,
            [FromServices] IProfileService profileService,
            [FromServices] IResponseHelper res) =>
        {
            var userId = userClaims.GetUserId();
            await profileService.UpdatePasswordAsync(userId, req.CurrentPassword, req.NewPassword);
            return res.Ok<object>(null, "Şifre güncellendi.");
        });
    }
}
