using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Middlewares;
using NelerOluyor.Backend.Services;
using NelerOluyor.Backend.Services.Implementations;
using NelerOluyor.Backend.Settings;
using NelerOluyor.Models;
using NLog;
using NLog.Web;
using FluentValidation;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.FeatureManagement;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.SignalR;
using NelerOluyor.Backend.Middlewares.Filters;
using NelerOluyor.Backend.Hubs;
using NelerOluyor.Backend.BackgroundWorkers;
using NelerOluyor.Backend.Infrastructure.Implementations;
using NelerOluyor.Backend.Features.Comments;
using NelerOluyor.Backend.Features.Auth;
using NelerOluyor.Backend.Features.Profiles;
using NelerOluyor.Backend.Features.Notifications;

LogManager.Setup().LoadConfigurationFromAppSettings();
var logger = LogManager.GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    
    // NLog: Setup NLog for Dependency injection
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // 1. Configure EF Core (PostgreSQL)
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                           ?? "Host=127.0.0.1;Port=5432;Database=neleroluyor;Username=postgres;Password=464646";
                           
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    // 2. Configure JSON Localization Store (Singleton)
    builder.Services.AddSingleton<ITranslationStore, TranslationStore>();
    builder.Services.AddScoped<IJsonLocalizer, JsonLocalizer>();
    
    // 2.2 Configure Username Generator Service
    builder.Services.AddScoped<IUsernameGeneratorService, UsernameGeneratorService>();

    // 2.5 Configure Response Helper
    builder.Services.AddSingleton<IResponseHelper, ResponseHelper>();

    // 2.6 Feature Services (SRP: İş mantığı service katmanında yönetilir)
    builder.Services.AddScoped<ICommentService, CommentService>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IProfileService, ProfileService>();
    builder.Services.AddScoped<INotificationService, NotificationService>();
    builder.Services.AddScoped<ICookieService, CookieService>();
    builder.Services.AddSingleton<IBannedIpCache, InMemoryBannedIpCache>();

    // 3. Configure CORS (allow frontend)
    // NOT: SignalR WebSocket bağlantılarında credentials (cookie) göndermek için
    // AllowAnyOrigin() kullanılamaz; WithOrigins() + AllowCredentials() gereklidir.
    var allowedOrigins = builder.Configuration
        .GetSection("AllowedOrigins")
        .Get<string[]>() ?? ["http://localhost:3000", "http://localhost:5173", "https://neleroluyor.com"];

    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials(); // SignalR WebSocket + cookie için zorunlu
        });
    });

    // 3.5. Configure Rate Limiter
    builder.Services.AddRateLimiter(options =>
    {
        // Auth limiter: 1 dakikada 5 istek
        options.AddFixedWindowLimiter("AuthLimit", opt =>
        {
            opt.PermitLimit = 5;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueLimit = 2;
            opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        });

        // Comment limiter: sliding window, 5 dakikada 20 yorum
        options.AddSlidingWindowLimiter("CommentLimit", opt =>
        {
            opt.PermitLimit = 20;
            opt.Window = TimeSpan.FromMinutes(5);
            opt.SegmentsPerWindow = 5;
            opt.QueueLimit = 0;
            opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        });
    });

    // 3.6. Configure FluentValidation
    builder.Services.AddValidatorsFromAssemblyContaining<Program>();

    // 4. Configure Authentication & Authorization (JWT)
    var tokenSection = builder.Configuration.GetSection(JwtSettings.Name);
    builder.Services.Configure<JwtSettings>(tokenSection);
    
    var jwtSettings = tokenSection.Get<JwtSettings>() ?? new JwtSettings();
    
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecurityKey))
            };
            
            // BFF (Backend-For-Frontend): Cookie veya SignalR query string'den token oku.
            // SignalR WebSocket handshake sırasında Authorization header gönderilemez;
            // bu yüzden client query string'e "access_token" ekler.
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    // Önce SignalR'ın kullandığı query string'e bak
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                    {
                        context.Token = accessToken;
                    }
                    else
                    {
                        // BFF: Cookie'den oku (tarayıcı tabanlı istemciler için)
                        context.Token = context.Request.Cookies["X-Access-Token"];
                    }
                    
                    return Task.CompletedTask;
                }
            };
        });
    builder.Services.AddAuthorization();
    
    // 4.5 Configure Token Service
    builder.Services.AddScoped<ITokenService, TokenService>();

    // 4.6 Resilience (Polly) with external services
    builder.Services.AddHttpClient("ExternalService")
        .AddStandardResilienceHandler();
        
    // 4.7 Transactional Outbox Processor + Event Dispatcher
    builder.Services.AddScoped<IEventDispatcher, SignalREventDispatcher>();
    builder.Services.AddHostedService<OutboxProcessorBackgroundWorker>();

    // 5. Configure Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // 6. Configure SignalR & Throttling
    // NOT: MessagePack protokolü için Microsoft.AspNetCore.SignalR.Protocols.MessagePack
    // NuGet paketi gereklidir. Proje bunu ekledikten sonra .AddMessagePackProtocol() açılabilir.
    builder.Services.AddSignalR(options =>
    {
        options.AddFilter<ThrottlingHubFilter>();
    });
    // .AddMessagePackProtocol(); // Paket eklendikten sonra aktif et

    // Email Service Registration
    builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection(SmtpSettings.Name));
    builder.Services.AddScoped<IEmailService, EmailService>();

    // Vertical Slice & Error Handling Registrations
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddDistributedMemoryCache(); // For IDistributedCache (Idempotency)
    builder.Services.AddEndpoints(typeof(Program).Assembly);

    // Feature Flags (Microsoft.FeatureManagement)
    builder.Services.AddFeatureManagement();

    // OpenTelemetry (Distributed Tracing)
    builder.Services.AddOpenTelemetry()
        .ConfigureResource(resource => resource.AddService("NelerOluyor.Backend"))
        .WithTracing(tracing =>
        {
            tracing.AddAspNetCoreInstrumentation()
                   .AddHttpClientInstrumentation()
                   .AddEntityFrameworkCoreInstrumentation()
                   .AddOtlpExporter(); // Jaeger/Zipkin uyumlu standart dışa aktarıcı
        });

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseExceptionHandler(new ExceptionHandlerOptions
    {
        SuppressDiagnosticsCallback = context => context.Exception is NelerOluyor.Backend.Infrastructure.Exceptions.AppException
    });

    // IP Restriction Middleware
    app.UseMiddleware<IpRestrictionMiddleware>();

    app.UseRateLimiter();

    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    // 5. Localization Middleware
    app.UseJsonLocalization();

    app.MapGet("/", (IJsonLocalizer loc, IResponseHelper res) => res.Ok<object>(null, loc["WelcomeMessage"]));

    app.MapEndpoints();
    app.MapHub<GameHub>("/hubs/game");
    app.MapHub<CommentHub>("/hubs/comments"); // Yorum odası hub'ı

    app.Run();
}
catch (Exception exception)
{
    // NLog: catch setup errors
    logger.Error(exception, "Stopped program because of exception");
    throw;
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    LogManager.Shutdown();
}