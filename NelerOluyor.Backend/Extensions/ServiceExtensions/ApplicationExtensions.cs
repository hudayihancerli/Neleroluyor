using FluentValidation;
using Microsoft.FeatureManagement;
using NelerOluyor.Backend.BackgroundWorkers;
using NelerOluyor.Backend.Features.Auth;
using NelerOluyor.Backend.Features.Comments;
using NelerOluyor.Backend.Features.Notifications;
using NelerOluyor.Backend.Features.Profiles;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Implementations;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares;
using NelerOluyor.Backend.Services;
using NelerOluyor.Backend.Services.Implementations;
using NelerOluyor.Backend.Settings;

namespace NelerOluyor.Backend.Extensions.ServiceExtensions;

/// <summary>
/// Uygulama katmanı servis kayıtları: feature servisler, background worker'lar,
/// yardımcı servisler, feature flag yönetimi ve hata işleme.
/// </summary>
public static class ApplicationExtensions
{
    /// <summary>
    /// Tüm uygulama servislerini DI konteynerine kaydeder.
    /// </summary>
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration config)
    {
        // ── Feature Services (Vertical Slice) ────────────────────────────────────
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<INotificationService, NotificationService>();

        // ── Infrastructure Services ───────────────────────────────────────────────
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICookieService, CookieService>();
        services.AddScoped<IUsernameGeneratorService, UsernameGeneratorService>();

        // Email
        services.Configure<SmtpSettings>(config.GetSection(SmtpSettings.Name));
        services.AddScoped<IEmailService, EmailService>();

        // ── Singleton Services ────────────────────────────────────────────────────
        // IResponseHelper: thread-safe, durum taşımaz → singleton uygundur.
        services.AddSingleton<IResponseHelper, ResponseHelper>();

        // IBannedIpCache: FrozenSet tabanlı O(1) lookup → singleton (in-process cache).
        services.AddSingleton<IBannedIpCache, InMemoryBannedIpCache>();

        // ── Outbox Pattern / Background Workers ───────────────────────────────────
        // IEventDispatcher: Scoped (DbContext'e erişir).
        services.AddScoped<IEventDispatcher, SignalREventDispatcher>();
        // OutboxProcessorBackgroundWorker: IServiceScopeFactory kullanarak scope açar.
        services.AddHostedService<OutboxProcessorBackgroundWorker>();

        // ── HTTP Resilience (Polly) ───────────────────────────────────────────────
        services.AddHttpClient("ExternalService")
            .AddStandardResilienceHandler();

        // ── Feature Flags ─────────────────────────────────────────────────────────
        services.AddFeatureManagement();

        // ── Exception Handling & Problem Details ──────────────────────────────────
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        return services;
    }
}
