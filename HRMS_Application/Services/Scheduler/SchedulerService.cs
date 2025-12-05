using HRMS_Application.Interfaces.Scheduler;
using HRMS_Application.Services.BackgroundService;
using HRMS_Domain.Utilities.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Scheduler
{
    /// <summary>
    /// Manual execution wrapper for background schedulers.
    /// </summary>
    public sealed class SchedulerService : ISchedulerService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SchedulerService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        /// <summary>
        /// Executes the Daily Regularization Reminder Scheduler once.
        /// </summary>
        public async Task RunRegularizationReminderAsync(CancellationToken ct)
        {
            AppLogger.Info("[SchedulerService] Manual trigger: Regularization Reminder");

            using var scope = _scopeFactory.CreateScope();

            var reminder = scope.ServiceProvider.GetRequiredService<DailyRegularizationReminderServiceInvoker>();
            await reminder.ExecuteNowAsync(ct);
        }

        /// <summary>
        /// Executes the Unified Attendance Recalculation Scheduler once.
        /// </summary>
        public async Task RunUnifiedAttendanceRecalculationAsync(CancellationToken ct)
        {
            AppLogger.Info("[SchedulerService] Manual trigger: Unified Attendance Recalculation");

            using var scope = _scopeFactory.CreateScope();

            var unified = scope.ServiceProvider.GetRequiredService<AttendanceUnifiedSchedulerInvoker>();
            await unified.ExecuteNowAsync(ct);
        }
    }

    /// <summary>
    /// Invoker for daily regularization reminder (wrapper around the background service logic).
    /// </summary>
    public sealed class DailyRegularizationReminderServiceInvoker
    {
        private readonly DailyRegularizationReminderService _service;

        public DailyRegularizationReminderServiceInvoker(DailyRegularizationReminderService svc)
        {
            _service = svc;
        }

        public Task ExecuteNowAsync(CancellationToken ct)
            => _service.RunOnceForApiInvocation(ct);
    }

    /// <summary>
    /// Invoker for day & night unified attendance scheduler.
    /// </summary>
    public sealed class AttendanceUnifiedSchedulerInvoker
    {
        private readonly AttendanceUnifiedScheduler _service;

        public AttendanceUnifiedSchedulerInvoker(AttendanceUnifiedScheduler svc)
        {
            _service = svc;
        }

        public Task ExecuteNowAsync(CancellationToken ct)
            => _service.RunOnceForApiInvocation(ct);
    }
}
