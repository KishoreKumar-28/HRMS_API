using HRMS_Application.Configuration.Options;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Email;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Services.Attendance;
using HRMS_Application.Services.Email;
using HRMS_Application.Services.LeaveManagement;
using HRMS_Application.Services.Notifications;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Utilities.Email;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Email;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using HRMS_Infrastructure.Interfaces.Notifications;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Email;
using HRMS_Infrastructure.Repository.LeaveManagement;
using HRMS_Infrastructure.Repository.Notifications;
using Microsoft.Extensions.Options;

namespace HRMS_Worker.Extensions;

/// <summary>
/// Extension methods for registering services required by HRMS Worker.
/// This registers only the minimal set of application services needed for background jobs,
/// without depending on HTTP context or authentication.
/// </summary>
public static class WorkerServiceExtensions
{
    /// <summary>
    /// Registers application services required by the Worker Service.
    /// Only includes services actually used by background workers.
    /// </summary>
    public static IServiceCollection AddApplicationServicesForWorker(this IServiceCollection services)
    {
        // ===== AUDIT SERVICES =====
        services.AddScoped<IAuditRepository, AuditRepository>();

        // ===== ATTENDANCE SERVICES =====
        // Required by AttendanceRecalculationWorker and RegularizationReminderWorker
        services.AddScoped<IAttendancePunchRepository, AttendancePunchRepository>();
        services.AddScoped<IAttendancePunchService, AttendancePunchService>();
        services.AddScoped<IAttendanceRegularizationRepository, AttendanceRegularizationRepository>();
        services.AddScoped<IAttendanceRegularizationService, AttendanceRegularizationService>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IAttendanceService, AttendanceService>();

        // ===== EMAIL SERVICES =====
        // Required by all workers for sending notifications
        services.AddScoped<IEmailConfigurationRepository, EmailConfigurationRepository>();
        services.AddScoped<IEmailConfigurationService, EmailConfigurationService>();
        services.AddScoped<IEmailSender>(sp =>
        {
            var opt = sp.GetRequiredService<IOptions<SendGridOptions>>().Value;
            return new EmailSender(opt.ApiKey, opt.FromEmail, opt.FromName);
        });

        // ===== NOTIFICATION SERVICES =====
        // Required by RegularizationReminderWorker
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IUserDeviceRepository, UserDeviceRepository>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationConfigurationRepository, NotificationConfigurationRepository>();
        services.AddScoped<INotificationConfigurationService, NotificationConfigurationService>();

        // ===== LEAVE SERVICES =====
        // Required by LeaveManagementWorker
        services.AddScoped<ILeaveBackgroundJobService, LeaveBackgroundJobService>();
        services.AddScoped<ILeaveEntitlementRepository, LeaveEntitlementRepository>();
        services.AddScoped<ILeaveEntitlementService, LeaveEntitlementService>();
        services.AddScoped<ILeaveTransactionRepository, LeaveTransactionRepository>();
        services.AddScoped<ILeaveTransactionService, LeaveTransactionService>();

        return services;
    }
}
