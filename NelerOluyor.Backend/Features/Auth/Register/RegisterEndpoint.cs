using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Shared.DTOs;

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
           .Produces<object>(StatusCodes.Status201Created)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .ProducesProblem(StatusCodes.Status409Conflict)
           .AddEndpointFilter<ValidationFilter<RegisterRequest>>()
           .AddEndpointFilter<RedisIdempotencyFilter>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] RegisterRequest req,
        [FromServices] IAuthService authService,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context,
        LinkGenerator linkGenerator)
    {
        await authService.RegisterAsync(req);

        var redirectUrl = linkGenerator.GetPathByName(context, "Login");
        return responseHelper.Created(new { Message = "Kayıt başarılı." }, "Kayıt başarılı", redirectUrl);
    }
}
