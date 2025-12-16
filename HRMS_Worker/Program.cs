using HRMS_Worker.Extensions;
using HRMS_Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

// Add Windows Service and Systemd support
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "HRMS Worker Service";
});
builder.Services.AddSystemd();

// Register HTTP client for calling HRMS API endpoints
// Workers act as lightweight schedulers that trigger API endpoints
builder.Services.AddWorkerHttpClient(builder.Configuration);

// Register background workers
builder.Services.AddHostedService<AttendanceRecalculationWorker>();
builder.Services.AddHostedService<LeaveManagementWorker>();
builder.Services.AddHostedService<LogSyncWorker>();
builder.Services.AddHostedService<RegularizationReminderWorker>();

var host = builder.Build();

host.Run();
