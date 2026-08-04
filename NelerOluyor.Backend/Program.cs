using NLog;
using NLog.Web;
using NelerOluyor.Backend.Extensions.ServiceExtensions;
using NelerOluyor.Backend.Extensions.PipelineExtensions;

// NLog: Setup NLog for Dependency injection
LogManager.Setup().LoadConfigurationFromAppSettings();
var logger = LogManager.GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // ── SERVICE REGISTRATIONS ────────────────────────────────────────────────
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddSecurity(builder.Configuration);
    builder.Services.AddApplication(builder.Configuration);
    builder.Services.AddApi(typeof(Program).Assembly, builder.Configuration);

    var app = builder.Build();

    // ── MIDDLEWARE PIPELINE ──────────────────────────────────────────────────
    app.UseNelerOluyorPipeline();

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
    // Ensure to flush and stop internal timers/threads before application-exit
    LogManager.Shutdown();
}

public partial class Program { }