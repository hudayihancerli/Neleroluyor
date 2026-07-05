using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using NelerOluyor.Backend.Infrastructure;
using System;
using System.Threading.Tasks;

namespace NelerOluyor.Backend.Middlewares;

public class LocalizationMiddleware
{
    private readonly RequestDelegate _next;

    public LocalizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, JsonLocalizer localizer)
    {
        var langHeader = context.Request.Headers.AcceptLanguage.ToString();
        var langCode = langHeader.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
        
        localizer.SetLanguage(langCode);
        
        await _next(context);
    }
}

public static class LocalizationMiddlewareExtensions
{
    public static IApplicationBuilder UseJsonLocalization(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<LocalizationMiddleware>();
    }
}
