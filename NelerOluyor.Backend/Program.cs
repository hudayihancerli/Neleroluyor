using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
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

    // 3. Configure CORS (allow frontend)
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        });
    });

    // 3.5. Configure Rate Limiter
    builder.Services.AddRateLimiter(options =>
    {
        options.AddFixedWindowLimiter("AuthLimit", opt =>
        {
            opt.PermitLimit = 5;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueLimit = 2;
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
            
            // BFF (Backend-For-Frontend): Cookie'den okuma
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    context.Token = context.Request.Cookies["X-Access-Token"];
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
        
    // 4.7 Transactional Outbox Processor
    builder.Services.AddHostedService<OutboxProcessorBackgroundWorker>();

    // 5. Configure Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // 6. Configure SignalR & Throttling
    builder.Services.AddSignalR(options =>
    {
        options.AddFilter<ThrottlingHubFilter>();
    });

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