using System.Collections.Frozen;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Middlewares;

/// <summary>
/// CSRF (Cross-Site Request Forgery) koruması için Origin ve Referer header doğrulama middleware'i.
/// <para>
/// SameSite=Lax cookie politikasını tamamlar: cross-origin POST isteklerinde cookie gitmez,
/// bu middleware ise Origin/Referer header'ının izin listesinde olup olmadığını doğrular.
/// </para>
/// <para>
/// Güvenli metodlar (GET/HEAD/OPTIONS), SignalR hub path'leri ve
/// Authorization header taşıyan istekler (extension/mobile token) otomatik geçer.
/// </para>
/// </summary>
public sealed class OriginValidationMiddleware
{
    private static readonly FrozenSet<string> SafeMethods =
        new[] { "GET", "HEAD", "OPTIONS", "TRACE" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    private readonly RequestDelegate _next;
    private readonly FrozenSet<string> _allowedOrigins;
    private readonly ILogger<OriginValidationMiddleware> _logger;

    /// <summary>
    /// OriginValidationMiddleware oluşturur.
    /// AllowedOrigins listesi startup'ta bir kez FrozenSet'e derlenir → O(1) lookup.
    /// </summary>
    public OriginValidationMiddleware(
        RequestDelegate next,
        IConfiguration config,
        ILogger<OriginValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _allowedOrigins = (config.GetSection("AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:3000", "http://localhost:5173", "https://neleroluyor.com"])
            .ToFrozenSet(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Middleware pipeline yürütme metodu.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        // [1] Güvenli metodlar (GET/HEAD/OPTIONS/TRACE) → CSRF riski yok, geç.
        if (SafeMethods.Contains(context.Request.Method))
        {
            await _next(context);
            return;
        }

        // [2] SignalR WebSocket handshake → Origin kontrolü anlamsız, geç.
        if (context.Request.Path.StartsWithSegments("/hubs"))
        {
            await _next(context);
            return;
        }

        // [3] Authorization header varsa → Bearer token kullanıyor (extension/mobile).
        // Cookie yoktur, dolayısıyla CSRF riski yoktur.
        if (context.Request.Headers.ContainsKey("Authorization"))
        {
            await _next(context);
            return;
        }

        // [4] Origin veya Referer header'ından kaynak host'u belirle.
        var origin = context.Request.Headers.Origin.ToString();
        var referer = context.Request.Headers.Referer.ToString();

        string? sourceHost = null;

        if (!string.IsNullOrWhiteSpace(origin))
        {
            sourceHost = origin;
        }
        else if (!string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
        {
            sourceHost = refererUri.GetLeftPart(UriPartial.Authority);
        }

        // [5] Kaynak izin listesinde mi?
        if (sourceHost != null && _allowedOrigins.Contains(sourceHost))
        {
            await _next(context);
            return;
        }

        // [6] İzin verilmeyen kaynak → 403 + ApiResponse formatı + uyarı log'u.
        _logger.LogWarning(
            "CSRF koruması: şüpheli istek engellendi. Origin: {Origin}, Path: {Path}, IP: {IP}",
            origin, context.Request.Path, context.Connection.RemoteIpAddress);

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(
            ApiResponse<object>.Error("Geçersiz istek kaynağı.", StatusCodes.Status403Forbidden));
    }
}
