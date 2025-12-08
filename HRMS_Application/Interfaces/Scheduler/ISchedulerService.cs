using HRMS_Domain.Models.DTOs.Scheduler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Scheduler
{
    /// <summary>
    /// Service interface for manually executing scheduler operations:
    /// <list type="bullet">
    /// <item><description>Daily Regularization Reminder</description></item>
    /// <item><description>Unified Attendance Recalculation (Day + Night)</description></item>
    /// </list>
    /// </summary>
    public interface ISchedulerService
    {
        Task RunRegularizationReminderFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct);
        Task RunAttendanceRecalculationFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct);
        Task RunRegularizationPeriodReminderAsync(RegularizationReminderFilterDto req, CancellationToken ct);


    }
}
