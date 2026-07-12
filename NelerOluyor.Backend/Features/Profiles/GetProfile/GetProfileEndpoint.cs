using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles.GetProfile;

public class GetProfileEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal userClaims, AppDbContext db, IResponseHelper res) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user == null) return res.Error("Kullanıcı bulunamadı", 404);
            
            var dto = new UserProfileDto
            {
                Username = user.Username,
                Email = user.Email,
                AvatarUrl = user.Detail?.AvatarUrl,
                ReceiveNewsletter = user.Detail?.ReceiveNewsletter ?? false,
                ReceiveNotifications = user.Detail?.ReceiveNotifications ?? false
            };
            return res.Ok(dto);
        });
    }
}
