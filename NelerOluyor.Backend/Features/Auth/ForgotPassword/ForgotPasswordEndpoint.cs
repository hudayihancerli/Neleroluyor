using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Auth.ForgotPassword;

public class ForgotPasswordEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/forgot-password", HandleAsync)
           .RequireRateLimiting("AuthLimit")
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("ForgotPassword")
           .WithSummary("Şifre sıfırlama e-postası gönderir")
           .Produces<object>()
           .AddEndpointFilter<RedisIdempotencyFilter>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] ForgotPasswordRequest req,
        [FromServices] IAuthService authService,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context,
        LinkGenerator linkGenerator)
    {
        await authService.ForgotPasswordAsync(req.Email);

        var redirectUrl = linkGenerator.GetPathByName(context, "ResetPassword");
        return responseHelper.Success(new { Message = "Kod gönderildi." }, "Kod gönderildi", 200, redirectUrl);
    }
}
