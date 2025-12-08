using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Scheduler;
using HRMS_Application.Services.BackgroundService;
using HRMS_Domain.Models.DTOs.Scheduler;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.UserManagement;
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

        public async Task RunRegularizationReminderFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct)
        {
            AppLogger.Info("[SchedulerService] Manual trigger: Regularization Reminder (Filtered)");

            using var scope = _scopeFactory.CreateScope();

            var reminder = scope.ServiceProvider.GetRequiredService<DailyRegularizationReminderServiceInvoker>();
            await reminder.ExecuteFilteredAsync(req, ct);
        }

        public async Task RunAttendanceRecalculationFilteredAsync(
            RegularizationReminderFilterDto req,
            CancellationToken ct)
        {
            AppLogger.Info("[SchedulerService] Manual trigger: Attendance Recalculation (Filtered)");

            using var scope = _scopeFactory.CreateScope();
            var invoker = scope.ServiceProvider.GetRequiredService<AttendanceRecalculationFilteredInvoker>();

            await invoker.ExecuteFilteredAsync(req, ct);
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

        public Task ExecuteFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct)
            => _service.RunFilteredForApiInvocation(req, ct);
    }
    public sealed class AttendanceRecalculationFilteredInvoker
    {
        private readonly IAttendancePunchService _service;
        private readonly IUserManagement _filterRepo;
        private readonly CurrentUserAccessor _me;

        public AttendanceRecalculationFilteredInvoker(
            IAttendancePunchService punchService,
            IUserManagement filterRepo,
            CurrentUserAccessor me)
        {
            _service = punchService;
            _filterRepo = filterRepo;
            _me = me;
        }

        public async Task ExecuteFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct)
        {
            // Fetch users based on filters
            var userIds = await _filterRepo.GetUserListAsync(_me.CompanyId(),_me.BranchId(), req.UserId, null,
                req.DepartmentId, req.TeamId, null ,true, ct);

            if (!userIds.Any())
            {
                AppLogger.Warn("[FilteredRecalc] No users matched the filter.");
                return;
            }

            var from = req.FromDate;
            var to = req.ToDate;

            foreach (var uid in userIds)
            {
                await _service.RecalculateAttendanceAsync(uid.UserId, from, to, ct);
            }
        }
    }

}
