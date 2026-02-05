using HRMS_Worker.Core.Logging;
using HRMS_Worker.Extensions;
using HRMS_Worker.Workers;

// Initialize AppLogger early
AppLogger.Lifecycle("Application", "STARTING", "HRMS Worker Service initializing...");

try
{
    var builder = Host.CreateApplicationBuilder(args);

    // Add Windows Service and Systemd support
    builder.Services.AddWindowsService(options =>
    {
        options.ServiceName = "HRMS Worker Service";
    });
    builder.Services.AddSystemd();

    // Register HTTP client for calling HRMS API endpoints
    builder.Services.AddWorkerHttpClient(builder.Configuration);

    // Register background workers
    builder.Services.AddHostedService<AttendanceRecalculationWorker>();
    builder.Services.AddHostedService<LeaveManagementWorker>();
    builder.Services.AddHostedService<RegularizationReminderWorker>();
    builder.Services.AddHostedService<OfferLetterValidationWorker>();
    builder.Services.AddHostedService<ProbationWorker>();

    AppLogger.Info("All services registered successfully");

    var host = builder.Build();

    AppLogger.Lifecycle("Application", "STARTED", "HRMS Worker Service running");

    host.Run();
}
catch (Exception ex)
{
    AppLogger.Error("Fatal error during application startup", ex);
    throw;
}
finally
{
    AppLogger.Lifecycle("Application", "STOPPED", "HRMS Worker Service shutting down");
}

