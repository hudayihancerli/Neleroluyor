using NelerOluyor.Backend.Infrastructure.Interfaces;
using System.Net;

namespace NelerOluyor.Backend.Middlewares;

public class IpRestrictionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IBannedIpCache bannedIpCache)
    {
        var remoteIp = context.Connection.RemoteIpAddress?.ToString();

        if (remoteIp != null)
        {
            // [PERFORMANS FIX] Artık her istekte DB sorgusu yapılmıyor.
            // Bellekteki FrozenSet'ten O(1) okuma yapılır.
            var isBanned = await bannedIpCache.IsBannedAsync(remoteIp);
            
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
