using NelerOluyor.Backend.Extensions.ServiceExtensions;
using NelerOluyor.Backend.Hubs;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares;
using NelerOluyor.Backend.Settings;

namespace NelerOluyor.Backend.Extensions.PipelineExtensions;

/// <summary>
/// Uygulamanın tüm middleware pipeline'ını doğru sırayla yapılandırır.
/// Sıralama güvenlik, performans ve doğruluk açısından kritiktir — değiştirme.
/// </summary>
public static class AppPipelineExtensions
{
    /// <summary>
    /// NelerOluyor middleware zincirini yapılandırır ve endpoint'leri haritalar.
    /// </summary>
    public static WebApplication UseNelerOluyorPipeline(this WebApplication app)
    {
        var pipelineSettings = app.Configuration
            .GetSection(PipelineSettings.Name)
            .Get<PipelineSettings>() ?? new PipelineSettings();

        // ── [1] EXCEPTION HANDLER ─────────────────────────────────────────────────
        // Tüm pipeline'ı sarar. EN BAŞTA olmalı; sonraki middleware'lerin
        // fırlattığı tüm exception'ları yakalar.
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            SuppressDiagnosticsCallback = ctx => ctx.Exception is AppException
        });

        // ── [2] TRANSPORT SECURITY ────────────────────────────────────────────────
        // Production'da aktif; Development'ta PipelineSettings ile kapatılır.
        if (!app.Environment.IsDevelopment() && pipelineSettings.EnableHsts)
            app.UseHsts();

        if (!app.Environment.IsDevelopment() && pipelineSettings.EnableHttpsRedirection)
            app.UseHttpsRedirection();

        // ── [3] DEVELOPMENT TOOLS ────────────────────────────────────────────────
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // ── [4] RESPONSE COMPRESSION ─────────────────────────────────────────────
        // StaticFiles'dan önce: sıkıştırılmış dosyalar daha hızlı iletilir.
        // Nginx/Caddy varsa PipelineSettings.EnableResponseCompression=false yap.
        if (pipelineSettings.EnableResponseCompression)
            app.UseResponseCompression();

        // ── [5] STATIC FILES ─────────────────────────────────────────────────────
        // Auth pipeline'a girmeden erken çıkış → gereksiz middleware yükü yok.
        app.UseStaticFiles();

        // ── [6] ROUTING ──────────────────────────────────────────────────────────
        // Explicit tanım: CORS ve RateLimiter, route bilgisine ihtiyaç duyar.
        app.UseRouting();

        // ── [7] SECURITY MIDDLEWARE'LER ───────────────────────────────────────────
        // IpRestriction: FrozenSet ile O(1) lookup, auth'dan önce devreye girer.
        app.UseMiddleware<IpRestrictionMiddleware>();

        // OriginValidation: SameSite=Lax tamamlayıcı CSRF koruması.
        // Mutation isteklerinde (POST/PUT/PATCH/DELETE) Origin/Referer doğrular.
        app.UseMiddleware<OriginValidationMiddleware>();

        // CORS preflight (OPTIONS) auth'dan önce dönmeli.
        app.UseCors();

        // RateLimiter: auth'dan önce → DoS koruması kimlik bilgisine bağlı değil.
        app.UseRateLimiter();

        // ── [8] LOCALIZATION ──────────────────────────────────────────────────────
        // Accept-Language header'ını parse eder; IJsonLocalizer'a bildirir.
        var supportedCultures = new[] { "tr", "en", "de", "ru", "zh", "es", "fa", "otk" };
        app.UseRequestLocalization(options => options
            .SetDefaultCulture("en")
            .AddSupportedCultures(supportedCultures)
            .AddSupportedUICultures(supportedCultures));

        // ── [9] IDENTITY ──────────────────────────────────────────────────────────
        // CookiePolicy: SameSite/HttpOnly/Secure politikaları uygulanır.
        app.UseCookiePolicy();
        app.UseAuthentication();
        app.UseAuthorization();

        // ── [10] OUTPUT CACHE ─────────────────────────────────────────────────────
        // Auth sonrası: user-aware cache (VaryByValue claim) mümkün.
        app.UseOutputCache();

        // ── [11] DOMAIN MIDDLEWARE ────────────────────────────────────────────────
        // JsonLocalizer: Accept-Language → kültür → çeviri anahtarı.
        app.UseJsonLocalization();

        // ── [12] ENDPOINTS ────────────────────────────────────────────────────────
        app.MapGet("/", (IJsonLocalizer loc, IResponseHelper res) =>
            res.Ok<object>(null, loc["WelcomeMessage"]));

        app.MapEndpoints();
        app.MapHub<CommentHub>("/hubs/comments");
        app.MapHub<GameHub>("/hubs/game");

        return app;
    }
}
