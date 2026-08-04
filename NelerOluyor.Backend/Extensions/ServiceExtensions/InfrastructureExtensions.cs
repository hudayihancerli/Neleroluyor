using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Implementations;
using NelerOluyor.Backend.Infrastructure;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using NelerOluyor.Models;

namespace NelerOluyor.Backend.Extensions.ServiceExtensions;

/// <summary>
/// Veritabanı, dağıtık önbellek ve gözlemlenebilirlik (OpenTelemetry) servis kayıtları.
/// </summary>
public static class InfrastructureExtensions
{
    /// <summary>
    /// EF Core (PostgreSQL), JSON localization store, dağıtık önbellek ve
    /// OpenTelemetry izleme servislerini DI konteynerine kaydeder.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        // ── Veritabanı ───────────────────────────────────────────────────────────
        var connectionString = config.GetConnectionString("DefaultConnection")
            ?? "Host=127.0.0.1;Port=5432;Database=neleroluyor;Username=postgres;Password=464646";

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // ── Lokalizasyon Store ────────────────────────────────────────────────────
        // TranslationStore startup'ta FrozenDictionary'e derlenir → O(1) okuma.
        services.AddSingleton<ITranslationStore, TranslationStore>();
        services.AddScoped<IJsonLocalizer, JsonLocalizer>();

        // ── Dağıtık Önbellek ─────────────────────────────────────────────────────
        // IDistributedCache: OutputCache + idempotency key store için kullanılır.
        // Prod'da Redis ile swap edilebilir.
        services.AddDistributedMemoryCache();

        // ── OpenTelemetry ─────────────────────────────────────────────────────────
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService("NelerOluyor.Backend"))
            .WithTracing(t => t
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddEntityFrameworkCoreInstrumentation()
                .AddOtlpExporter()); // Jaeger/Zipkin uyumlu

        return services;
    }
}
