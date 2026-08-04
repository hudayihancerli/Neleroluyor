using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;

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

    private async Task<IResult> HandleAsync(
        [FromServices] IAuthService authService,
        [FromServices] IResponseHelper responseHelper,
        [FromServices] IJsonLocalizer localizer)
    {
        var username = await authService.GenerateUsernameAsync(localizer.CurrentLanguage);
        return responseHelper.Success(new { Username = username, Message = "Username generated." });
    }
}
