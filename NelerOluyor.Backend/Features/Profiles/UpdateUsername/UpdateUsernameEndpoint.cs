using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Profiles.UpdateUsername;

public class UpdateUsernameEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profile").RequireAuthorization();

        group.MapPut("/username", async (UpdateUsernameRequest req, ClaimsPrincipal userClaims, AppDbContext db, IJsonLocalizer loc, IResponseHelper res) =>
        {
            var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (string.IsNullOrWhiteSpace(req.NewUsername)) return res.Error("Geçersiz kullanıcı adı", 400);
            
            if (await db.Users.AnyAsync(u => u.Username == req.NewUsername && u.Id != userId))
                return res.Error(loc["UsernameTaken"] ?? "Bu kullanıcı adı zaten alınmış.", 400);
                
            var user = await db.Users.FindAsync(userId);
            if (user == null) return res.Error("User not found", 404);
            
            user.Username = req.NewUsername;
            await db.SaveChangesAsync();
            return res.Ok<object>(null, "Kullanıcı adı güncellendi.");
        });
    }
}
