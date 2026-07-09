using NelerOluyor.Backend.Middlewares;

namespace NelerOluyor.Backend.Extensions;

public static class LocalizationMiddlewareExtensions
{
    public static void UseJsonLocalization(this IApplicationBuilder builder)
    {
        builder.UseMiddleware<LocalizationMiddleware>();
    }
}
