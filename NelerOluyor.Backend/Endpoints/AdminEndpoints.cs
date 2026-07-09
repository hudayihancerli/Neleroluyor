using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Endpoints;
using NelerOluyor.Models;
using NelerOluyor.Shared.Models;
using System.Linq;

namespace NelerOluyor.Backend.Endpoints;

public class AdminEndpoints : EndpointBase
{
    public override string RoutePrefix => "/api/admin";
    public override string[] Tags => new[] { "Admin Operations" };

    public override void Configure(RouteGroupBuilder group)
    {
        // Tüm Admin grubunu "Admin" rolüne zorla
        group.RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapGet("/users", async (AppDbContext db) =>
        {
            var users = await db.Users
                .Select(u => new { u.Id, u.Username, u.Email, u.Role, u.CreatedAt })
                .ToListAsync();

            var resource = new HypermediaWrapper<object>(users);
            
            return Results.Ok(resource);
        })
        .WithName("GetUsersAsAdmin")
        .WithSummary("Sistemdeki tüm kullanıcıları listeler (Sadece Admin)");
    }
}
