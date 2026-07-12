using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;

namespace NelerOluyor.Backend.Features.Game.GetStatus;

public class GetStatusEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/game/status", HandleAsync)
           .WithTags("Gamification")
           .WithName("GetGameStatus")
           .WithSummary("Yeni oyun modülünün durumunu getirir (Feature Flag kontrolü içerir)")
           .Produces<object>(StatusCodes.Status200OK)
           .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }

    private async Task<IResult> HandleAsync([FromServices] IFeatureManager featureManager, [FromServices] IResponseHelper responseHelper)
    {
        if (await featureManager.IsEnabledAsync("NewGameModule"))
        {
            return responseHelper.Success(new { 
                Message = "Yeni oyunlaştırılmış dil öğrenme modülü aktif!",
                Features = new[] { "Liderlik Tablosu", "Günlük Seriler", "Rozetler" }
            });
        }
        
        return responseHelper.ServiceUnavailable("Yeni oyun modülü şu anda aktif değil.");
    }
}
