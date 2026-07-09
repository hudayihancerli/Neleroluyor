using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NelerOluyor.Backend.Endpoints;
using NelerOluyor.Backend.Extensions;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Backend.Middlewares;
using NelerOluyor.Backend.Services;
using NelerOluyor.Backend.Services.Implementations;
using NelerOluyor.Backend.Settings;
using NelerOluyor.Models;
using NLog;
using NLog.Web;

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

    // 4. Configure Authentication & Authorization (JWT)
    var tokenSection = builder.Configuration.GetSection("Token");
    var jwtKey = tokenSection["SecurityKey"] ?? "VerySecretAndLongKeyNelerOluyor123456789";
    var jwtIssuer = tokenSection["Issuer"] ?? "NelerOluyor";
    var jwtAudience = tokenSection["Audience"] ?? "NelerOluyor";
    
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
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
            };
        });
    builder.Services.AddAuthorization();

    // 5. Configure Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Email Service Registration
    builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection(SmtpSettings.Name));
    builder.Services.AddScoped<IEmailService, EmailService>();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    // 5. Localization Middleware
    app.UseJsonLocalization();

    app.MapGet("/", (IJsonLocalizer loc, IResponseHelper res) => res.Ok<object>(null, loc["WelcomeMessage"]));

    app.MapAllEndpoints();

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