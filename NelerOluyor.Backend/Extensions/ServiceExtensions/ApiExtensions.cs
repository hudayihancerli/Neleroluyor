using System.Reflection;
using FluentValidation;
using Microsoft.AspNetCore.SignalR;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Hubs;
using NelerOluyor.Backend.Middlewares.Filters;

namespace NelerOluyor.Backend.Extensions.ServiceExtensions;

/// <summary>
/// API katmanı servis kayıtları: OpenAPI/Swagger, FluentValidation,
/// IEndpoint discovery, OutputCache ve SignalR.
/// </summary>
public static class ApiExtensions
{
    /// <summary>
    /// Swagger, FluentValidation, endpoint discovery, OutputCache ve SignalR
    /// servislerini DI konteynerine kaydeder.
    /// </summary>
    public static IServiceCollection AddApi(
        this IServiceCollection services,
        Assembly assembly,
        IConfiguration config)
    {
        // ── OpenAPI / Swagger ─────────────────────────────────────────────────────
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        // ── FluentValidation ──────────────────────────────────────────────────────
        // Assembly'deki tüm IValidator<T> implementasyonlarını otomatik kaydeder.
        services.AddValidatorsFromAssembly(assembly);

        // ── Endpoint Discovery (Vertical Slice / IEndpoint pattern) ───────────────
        services.AddEndpoints(assembly);

        // ── Output Cache ──────────────────────────────────────────────────────────
        // ResponseCaching yerine OutputCache: tag-based invalidation,
        // auth sonrası user-aware cache, .NET 10 native.
        services.AddOutputCache(options =>
        {
            // Yorum listesi: 60 saniye, "comments" tag'iyle invalidation yapılabilir.
            options.AddPolicy("CommentsCache", policy => policy
                .Tag("comments")
                .Expire(TimeSpan.FromSeconds(60)));

            // Profil: kullanıcıya göre vary, 5 dakika.
            options.AddPolicy("ProfileCache", policy => policy
                .Tag("profiles")
                .VaryByValue(ctx =>
                    new KeyValuePair<string, string>(
                        "userId",
                        ctx.User.FindFirst("sub")?.Value ?? "anon"))
                .Expire(TimeSpan.FromMinutes(5)));
        });

        // ── SignalR ───────────────────────────────────────────────────────────────
        // ThrottlingHubFilter: bağlantı başına saniyede 10 mesaj sınırı.
        // .AddMessagePackProtocol() → Microsoft.AspNetCore.SignalR.Protocols.MessagePack paketi gerekir.
        services.AddSignalR(options =>
        {
            options.AddFilter<ThrottlingHubFilter>();
        });

        return services;
    }
}
