using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;

namespace NelerOluyor.Backend.Features.Auth.GenerateUsername;

public class GenerateUsernameEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/auth/generate-username", HandleAsync)
           .RequireRateLimiting("AuthLimit")
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("GenerateUsername")
           .WithSummary("Rastgele bir kullanıcı adı üretir")
           .Produces<object>(StatusCodes.Status200OK);
    }

    private IResult HandleAsync(
        [FromServices] IResponseHelper responseHelper)
    {
        var random = new Random();
        var username = $"user_{random.Next(10000, 99999)}";
        
        return responseHelper.Success(new { Username = username, Message = "Username generated." });
    }
}
