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
using System.Net;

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
           .Produces<HypermediaWrapper<object>>(StatusCodes.Status200OK)
           .ProducesProblem(StatusCodes.Status400BadRequest)
           .AddEndpointFilter<RedisIdempotencyFilter>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] VerifyResetCodeRequest req,
        [FromServices] AppDbContext db,
        [FromServices] IJsonLocalizer loc,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context,
        LinkGenerator linkGenerator)
    {
        var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null || user.Detail?.ResetCode != req.Code || user.Detail?.ResetCodeExpires < DateTime.UtcNow)
        {
            throw new AppException(loc["InvalidCode"], HttpStatusCode.BadRequest);
        }
        
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        if (user.Detail != null)
        {
            user.Detail.ResetCode = null;
            user.Detail.ResetCodeExpires = null;
        }
        await db.SaveChangesAsync();
        
        var resource = new HypermediaWrapper<object>(new { Message = "Şifre güncellendi." });
        resource.Links.Add(new LinkResource("login", linkGenerator.GetPathByName(context, "Login")!, "POST"));
        
        return responseHelper.Success(resource);
    }
}
