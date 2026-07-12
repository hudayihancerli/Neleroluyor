using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Services;
using NelerOluyor.Models;
using Microsoft.EntityFrameworkCore;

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
        [FromServices] IResponseHelper responseHelper,
        [FromServices] IUsernameGeneratorService usernameGenerator,
        [FromServices] IJsonLocalizer localizer,
        [FromServices] AppDbContext db)
    {
        string username = string.Empty;
        bool isUnique = false;
        
        // 5 deneme limiti (Sonsuz döngüyü engellemek için)
        for (int i = 0; i < 5; i++)
        {
            var lang = localizer.CurrentLanguage.Split('-')[0]; // "tr-TR" gibi gelirse "tr" almak için
            username = usernameGenerator.GenerateUsername(lang);
            
            var exists = await db.Users.AnyAsync(u => u.Username == username);
            if (!exists)
            {
                isUnique = true;
                break;
            }
        }
        
        // Çok çok düşük bir ihtimal de olsa 5 defa üst üste çakışma olursa sonuna benzersiz bir ID ekle
        if (!isUnique)
        {
            username += Guid.NewGuid().ToString("N")[..4];
        }
        
        return responseHelper.Success(new { Username = username, Message = "Username generated." });
    }
}
