using Microsoft.EntityFrameworkCore;
using NelerOluyor.Models;
using System.Net;

namespace NelerOluyor.Backend.Middlewares;

public class IpRestrictionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        var remoteIp = context.Connection.RemoteIpAddress?.ToString();

        if (remoteIp != null)
        {
            // TODO: [PERFORMANS - 100k TPS KURALI] 
            // Her HTTP isteğinde veritabanına sorgu atmak çok ciddi darboğaz (bottleneck) yaratır!
            // Şimdilik DB'den okuyoruz ancak bu liste yakında Redis (IDistributedCache) veya 
            // bellekte (In-Memory FrozenSet) tutulacak şekilde refactor edilmelidir.
            var isBanned = await db.BannedIps.AnyAsync(b => b.IpAddress == remoteIp);
            
            if (isBanned)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                await context.Response.WriteAsJsonAsync(new { Message = "Erişim reddedildi. IP adresiniz engellenmiş." });
                return;
            }
        }

        await next(context);
    }
}
