using NelerOluyor.Backend.Infrastructure;

namespace NelerOluyor.Backend.Middlewares;

public class LocalizationMiddleware(RequestDelegate next)
{
    private static readonly string[] SupportedLanguages = ["tr", "en", "de", "es", "fa", "otk", "ru", "zh"];

    public async Task InvokeAsync(HttpContext context, IJsonLocalizer localizer)
    {
        var langHeader = context.Request.Headers.AcceptLanguage.ToString();
        var langCode = "tr";
        
        if (!string.IsNullOrEmpty(langHeader))
        {
            var requestedLang = langHeader.Split(',')
                .Select(l => l.Trim().Split(';')[0].Split('-')[0].ToLowerInvariant())
                .FirstOrDefault(l => SupportedLanguages.Contains(l));

            if (!string.IsNullOrEmpty(requestedLang))
            {
                langCode = requestedLang;
            }
        }
        
        localizer.SetLanguage(langCode);
        
        await next(context);
    }
}
