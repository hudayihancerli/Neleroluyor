using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Services;
using NelerOluyor.Shared.DTOs;
using NelerOluyor.Shared.Models;
using NelerOluyor.Models;
using NelerOluyor.Backend.Middlewares.Filters;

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
           .Produces<HypermediaWrapper<object>>(StatusCodes.Status200OK)
           .AddEndpointFilter<RedisIdempotencyFilter>();
    }

    private async Task<IResult> HandleAsync(
        [FromBody] ForgotPasswordRequest req,
        [FromServices] AppDbContext db,
        [FromServices] IEmailService emailService,
        [FromServices] IResponseHelper responseHelper,
        HttpContext context,
        LinkGenerator linkGenerator)
    {
        var user = await db.Users
            .Include(u => u.Detail)
            .FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null)
        {
            return responseHelper.Success(new
            {
                Message = "Kod gönderildi."
            });
        }
        
        var code = new Random().Next(100000, 999999).ToString();
        if (user.Detail != null)
        {
            user.Detail.ResetCode = code;
            user.Detail.ResetCodeExpires = DateTime.UtcNow.AddHours(2);
            await db.SaveChangesAsync();
        }
        
        await emailService.SendPasswordResetEmailAsync(user.Email, user.Username, code);
        
        var resource = new HypermediaWrapper<object>(new { Message = "Kod gönderildi." });
        resource.Links.Add(new LinkResource("reset_password", linkGenerator.GetPathByName(context, "ResetPassword")!, "POST"));
        
        return responseHelper.Success(resource);
    }
}
