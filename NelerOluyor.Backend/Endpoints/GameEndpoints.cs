using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.FeatureManagement;
using NelerOluyor.Backend.Infrastructure.Endpoints;
using NelerOluyor.Shared.Models;

namespace NelerOluyor.Backend.Endpoints;

public class GameEndpoints : EndpointBase
{
    public override string RoutePrefix => "/api/game";
    public override string[] Tags => new[] { "Gamification" };

    public override void Configure(RouteGroupBuilder group)
    {
        group.MapGet("/status", async (IFeatureManager featureManager) => 
        {
            // "NewGameModule" flag'i açık mı diye kontrol ediyoruz
            if (await featureManager.IsEnabledAsync("NewGameModule"))
            {
                return Results.Ok(new { 
                    Message = "Yeni oyunlaştırılmış dil öğrenme modülü aktif!",
                    Features = new[] { "Liderlik Tablosu", "Günlük Seriler", "Rozetler" }
                });
            }
            
            // Eğer bayrak (flag) kapalıysa, henüz bu özelliği açmadığımızı bildiriyoruz
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        })
        .WithName("GetGameStatus")
        .WithSummary("Yeni oyun modülünün durumunu getirir (Feature Flag kontrolü içerir)")
        .Produces<object>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }
}
