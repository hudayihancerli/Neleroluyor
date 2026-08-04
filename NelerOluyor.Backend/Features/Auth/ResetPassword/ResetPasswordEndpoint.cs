using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Auth.ResetPassword;

public class ResetPasswordEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/reset-password", HandleAsync)
           .RequireRateLimiting("AuthLimit")
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("ResetPassword")
           .WithSummary("Sıfırlama kodu ile yeni şifre belirler")
           .Produces<object>(StatusCodes.Status200OK)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .AddEndpointFilter<RedisIdempotencyFilter>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] VerifyResetCodeRequest req,
        [FromServices] IAuthService authService,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context,
        LinkGenerator linkGenerator)
    {
        await authService.ResetPasswordAsync(req);

        var redirectUrl = linkGenerator.GetPathByName(context, "Login");
        return responseHelper.Success(new { Message = "Şifre güncellendi." }, "Şifre güncellendi", 200, redirectUrl);
    }
}
