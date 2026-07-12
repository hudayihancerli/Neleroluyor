using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles.UpdateAvatar;

public class UpdateAvatarEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapPut("/avatar", async (UpdateAvatarRequest req, ClaimsPrincipal userClaims, AppDbContext db, IResponseHelper res) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var detail = await db.UserDetails.FirstOrDefaultAsync(d => d.UserId == userId);
            if (detail == null)
            {
                detail = new UserDetail { Id = Guid.NewGuid(), UserId = userId };
                db.UserDetails.Add(detail);
            }
            
            detail.AvatarUrl = req.AvatarUrl;
            await db.SaveChangesAsync();
            return res.Ok<object>(null, "Profil resmi güncellendi.");
        });
    }
}
