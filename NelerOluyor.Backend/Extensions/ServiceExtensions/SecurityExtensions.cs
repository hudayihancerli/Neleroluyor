using System.Collections.Frozen;
using System.Text;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using NelerOluyor.Backend.Settings;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Extensions.ServiceExtensions;

/// <summary>
/// Güvenlik katmanı servis kayıtları: HSTS, Cookie Policy, CORS, JWT Auth,
/// RateLimiter ve Response Compression.
/// </summary>
public static class SecurityExtensions
{
    /// <summary>
    /// Tüm güvenlik altyapısını DI konteynerine kaydeder.
    /// </summary>
    public static IServiceCollection AddSecurity(
        this IServiceCollection services,
        IConfiguration config)
    {
        // ── HSTS ─────────────────────────────────────────────────────────────────
        // Production'da Strict-Transport-Security header'ı ekler.
        // app.UseHsts() çağrısı PipelineExtensions'da env kontrolüyle yapılır.
        services.AddHsts(options =>
        {
            options.MaxAge = TimeSpan.FromDays(365);
            options.IncludeSubDomains = true;
            options.Preload = true;
        });

        // ── Cookie Policy ─────────────────────────────────────────────────────────
        // SameSite=Lax: OAuth redirect'lerini korur (Strict bozardı),
        // cross-origin POST'ta cookie göndermez → CSRF riski azalır.
        services.Configure<CookiePolicyOptions>(options =>
        {
            options.MinimumSameSitePolicy = SameSiteMode.Lax;
            options.HttpOnly = HttpOnlyPolicy.Always;
            options.Secure = CookieSecurePolicy.Always;
        });

        // ── Response Compression ─────────────────────────────────────────────────
        // Nginx/Caddy proxy önünde çalışıyorsa PipelineSettings.EnableResponseCompression=false yap.
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });

        // ── CORS ─────────────────────────────────────────────────────────────────
        // SignalR WebSocket + Cookie için AllowCredentials() zorunlu;
        // bu yüzden AllowAnyOrigin() kullanılamaz.
        var allowedOrigins = config.GetSection("AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:3000", "http://localhost:5173", "https://neleroluyor.com"];

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy => policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials());
        });

        // ── JWT Authentication (BFF Pattern) ────────────────────────────────────
        var tokenSection = config.GetSection(JwtSettings.Name);
        services.Configure<JwtSettings>(tokenSection);
        var jwtSettings = tokenSection.Get<JwtSettings>() ?? new JwtSettings();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    RequireExpirationTime = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.SecurityKey))
                };

                // BFF: Cookie veya SignalR query string'den token oku.
                // SignalR WebSocket handshake'te Authorization header gönderilemez.
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // 1. Standart Authorization header'i kontrol et (Testler, Swagger, Mobil vb.)
                        var authHeader = context.Request.Headers.Authorization.ToString();
                        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        {
                            context.Token = authHeader["Bearer ".Length..].Trim();
                            return Task.CompletedTask;
                        }

                        // 2. SignalR WebSocket query string'i kontrol et
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken.ToString();
                            return Task.CompletedTask;
                        }

                        // 3. BFF Pattern: Cookie fallback
                        context.Token = context.Request.Cookies["X-Access-Token"];
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        // ── Rate Limiter ──────────────────────────────────────────────────────────
        services.AddRateLimiter(options =>
        {
            // Auth limiter: 1 dakikada 5 istek (brute-force koruması)
            options.AddFixedWindowLimiter("AuthLimit", opt =>
            {
                opt.PermitLimit = 5;
                opt.Window = TimeSpan.FromMinutes(1);
                opt.QueueLimit = 2;
                opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            });

            // Comment limiter: sliding window, 5 dakikada 20 yorum (spam koruması)
            options.AddSlidingWindowLimiter("CommentLimit", opt =>
            {
                opt.PermitLimit = 20;
                opt.Window = TimeSpan.FromMinutes(5);
                opt.SegmentsPerWindow = 5;
                opt.QueueLimit = 0;
                opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            });

            // Global IP limiter: 1 dakikada 200 istek (DoS koruması, auth'dan önce devreye girer)
            options.AddFixedWindowLimiter("GlobalIpLimit", opt =>
            {
                opt.PermitLimit = 200;
                opt.Window = TimeSpan.FromMinutes(1);
                opt.QueueLimit = 0;
            });

            // 429 response'u projenin ApiResponse formatında döndür (plain-text değil)
            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Error("Çok fazla istek gönderildi. Lütfen bekleyin.", 429),
                    cancellationToken: token);
            };
        });

        return services;
    }
}
