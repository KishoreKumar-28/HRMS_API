using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Infrastructure.Configuration.Masters;
using HRMS_Worker.Extensions;
using HRMS_Worker.HealthChecks;
using HRMS_Worker.Services;
using HRMS_Worker.Utilities;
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

// Configure PermissionSettings (required by application services)
builder.Services.Configure<PermissionSettings>(builder.Configuration.GetSection("PermissionSettings"));

// Configure SendGrid options for email services
builder.Services.Configure<HRMS_Domain.Models.DTOs.Email.SendGridOptions>(
    builder.Configuration.GetSection("SendGrid"));

// Register Worker-specific CurrentUserAccessor (does not depend on HTTP context)
builder.Services.AddScoped<WorkerCurrentUserAccessor>();

// Register repositories (reuse from API)
builder.Services.AddMasterRepository();

// Register only the application services that workers actually need
// These services are required by worker background jobs (attendance, leave, notifications)
builder.Services.AddApplicationServicesForWorker();

// Register worker-specific background service classes
builder.Services.AddScoped<AttendanceRegularizationReminderService>();
builder.Services.AddScoped<AttendanceUnifiedSchedulerService>();
builder.Services.AddScoped<LogSyncService>();
builder.Services.AddScoped<LeaveBackgroundService>();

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
