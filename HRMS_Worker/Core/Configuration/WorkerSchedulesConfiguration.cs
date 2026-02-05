namespace HRMS_Worker.Core.Configuration;

/// <summary>
/// Configuration model for worker scheduling
/// </summary>
public sealed class WorkerScheduleConfiguration
{
    public bool Enabled { get; set; } = true;
    public string Schedule { get; set; } = "08:00";
    public string Timezone { get; set; } = "Asia/Kolkata";

    public TimeSpan GetScheduleTimeSpan()
    {
        var parts = Schedule.Split(':');
        var hour = int.Parse(parts[0]);
        var minute = parts.Length > 1 ? int.Parse(parts[1]) : 0;
        return new TimeSpan(hour, minute, 0);
    }
}

/// <summary>
/// Root configuration for all worker schedules
/// </summary>
public sealed class WorkerSchedulesConfiguration
{
    public const string SectionName = "WorkerSchedules";

    public WorkerScheduleConfiguration AttendanceRecalculation { get; set; } = new();
    public WorkerScheduleConfiguration RegularizationReminder { get; set; } = new();
    public WorkerScheduleConfiguration LeaveManagement { get; set; } = new();
    public WorkerScheduleConfiguration OfferLetterValidation { get; set; } = new();
    public WorkerScheduleConfiguration Probation { get; set; } = new();
}
