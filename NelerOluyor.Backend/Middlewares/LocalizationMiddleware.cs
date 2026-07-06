using NelerOluyor.Backend.Infrastructure;

namespace NelerOluyor.Backend.Middlewares;

public class LocalizationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, JsonLocalizer localizer)
    {
        var langHeader = context.Request.Headers.AcceptLanguage.ToString();
        var langCode = langHeader.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
        
        localizer.SetLanguage(langCode);
        
        await next(context);
    }
}

public static class LocalizationMiddlewareExtensions
{
    public static void UseJsonLocalization(this IApplicationBuilder builder)
    {
        builder.UseMiddleware<LocalizationMiddleware>();
    }
}
