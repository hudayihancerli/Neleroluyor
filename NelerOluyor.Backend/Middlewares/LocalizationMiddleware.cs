using NelerOluyor.Backend.Infrastructure;
using System.Collections.Frozen;

namespace NelerOluyor.Backend.Middlewares;

public class LocalizationMiddleware(RequestDelegate next)
{
    private static readonly FrozenSet<string> SupportedLanguages = new[]
    {
        "tr", "tr-tr",
        "en", "en-us", "en-gb",
        "de", "de-de",
        "es", "es-es",
        "fa", "fa-ir",
        "otk",
        "ru", "ru-ru",
        "zh", "zh-cn", "zh-tw"
    }.ToFrozenSet();

    public async Task InvokeAsync(HttpContext context, IJsonLocalizer localizer)
    {
        var langCode = "tr";

        var acceptLanguage = context.Request.GetTypedHeaders().AcceptLanguage;

        if (acceptLanguage.Count <= 0)
        {
            localizer.SetLanguage(langCode);
            await next(context);
            return;
        }

        double maxQuality = -1;
        foreach (var lang in acceptLanguage)
        {
            var segment = lang.Value;
            if (!segment.HasValue) continue;
            var q = lang.Quality ?? 1.0;
            var candidate = segment.Value!.ToLowerInvariant();
            if (!(q > maxQuality) || !SupportedLanguages.Contains(candidate)) continue;
            maxQuality = q;
            langCode = candidate;
        }

        localizer.SetLanguage(langCode);
        await next(context);
    }
}