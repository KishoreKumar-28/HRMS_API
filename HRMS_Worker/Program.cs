using HRMS_API.Extensions;
using HRMS_Application.Services.BackgroundService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Configuration.Masters;
using HRMS_Worker.HealthChecks;
using HRMS_Worker.Workers;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// Add Windows Service and Systemd support
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "HRMS Worker Service";
});
builder.Services.AddSystemd();

// Configure database
var connectionString = builder.Configuration.GetConnectionString("PostgreSQLConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("PostgreSQLConnection connection string is not configured");
}

builder.Services.AddDbContext<HRMSDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register JWT authentication services (required by AuthService and other services)
builder.Services.AddJwtAuth(builder.Configuration);

// Register HTTP Context Accessor (required by CurrentUserAccessor, returns null in worker context)
builder.Services.AddHttpContextAccessor();

// Configure PermissionSettings (required by CurrentUserAccessor)
builder.Services.Configure<PermissionSettings>(builder.Configuration.GetSection("PermissionSettings"));

// Register CurrentUserAccessor (required by UserManagementService and other services)
builder.Services.AddScoped<CurrentUserAccessor>();

// Register repositories (reuse from API)
builder.Services.AddMasterRepository();

// Register application services (reuse from API)
builder.Services.AddApplicationServices();

// Register background service classes (for worker delegation)
builder.Services.AddScoped<DailyRegularizationReminderService>();

// Register background workers
builder.Services.AddHostedService<AttendanceRecalculationWorker>();
builder.Services.AddHostedService<LeaveManagementWorker>();
builder.Services.AddHostedService<LogSyncWorker>();
builder.Services.AddHostedService<RegularizationReminderWorker>();

// Configure health checks
builder.Services.AddHealthChecks()
    .AddNpgSql(
        connectionString,
        name: "database",
        tags: new[] { "db", "postgresql" })
    .AddCheck<AttendanceWorkerHealthCheck>(
        "attendance_worker",
        tags: new[] { "worker", "attendance" })
    .AddCheck<LeaveWorkerHealthCheck>(
        "leave_worker",
        tags: new[] { "worker", "leave" })
    .AddCheck<LogSyncWorkerHealthCheck>(
        "logsync_worker",
        tags: new[] { "worker", "logsync" })
    .AddCheck<RegularizationReminderWorkerHealthCheck>(
        "regularization_reminder_worker",
        tags: new[] { "worker", "regularization" });

var host = builder.Build();

// Run health check endpoint (optional - for containerized environments)
var healthCheckEnabled = builder.Configuration.GetValue<bool>("HealthChecks:Enabled", true);
if (healthCheckEnabled)
{
    // Log health check configuration
    var logger = host.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Health checks enabled. Workers will report their status.");
}

host.Run();
