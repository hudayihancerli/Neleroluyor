using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Shared.DTOs;
using NelerOluyor.Shared.Models;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;

namespace NelerOluyor.Backend.Features.Auth.Register;

public class RegisterEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/register", HandleAsync)
           .RequireRateLimiting("AuthLimit")
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("Register")
           .WithSummary("Sisteme yeni bir kullanıcı kaydeder")
           .Produces<HypermediaWrapper<object>>(StatusCodes.Status201Created)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .ProducesProblem(StatusCodes.Status409Conflict)
           .AddEndpointFilter<ValidationFilter<RegisterRequest>>()
           .AddEndpointFilter<RedisIdempotencyFilter>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] RegisterRequest req,
        [FromServices] AppDbContext db,
        [FromServices] IJsonLocalizer loc,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context,
        LinkGenerator linkGenerator)
    {
        if (await db.Users.AnyAsync(u => u.Username == req.Username))
        {
            throw new ConflictException(loc["UsernameTaken"]);
        }
            
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = req.Username,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            CreatedAt = DateTime.UtcNow,
            Detail = new UserDetail 
            {
                Id = Guid.NewGuid(),
                AvatarUrl = req.Username.Substring(0, 1).ToUpper()
            }
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        
        var resource = new HypermediaWrapper<object>(new { Message = "Kayıt başarılı." });
        resource.Links.Add(new LinkResource("login", linkGenerator.GetPathByName(context, "Login")!, "POST"));
        
        return Microsoft.AspNetCore.Http.Results.Created($"/api/users/{user.Id}", resource);
    }
}
