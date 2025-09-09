using System;
using System.Collections.Generic;
using System.Net;

namespace HRMS_Domain.Models.Entity;

public partial class DailyAttendance2025
{
    public long AttendanceId { get; set; }

    public int UserId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal? TotalHours { get; set; }

    public decimal? WorkingHours { get; set; }

    public decimal? BreakHours { get; set; }

    public decimal? OvertimeHours { get; set; }

    public int AttendanceStatusId { get; set; }

    public short LateMinutes { get; set; }

    public short EarlyLeaveMinutes { get; set; }

    public int? CheckInLocationId { get; set; }

    public int? CheckOutLocationId { get; set; }

    public IPAddress? CheckInIp { get; set; }

    public IPAddress? CheckOutIp { get; set; }

    public string? DeviceInfo { get; set; }

    public string? CheckInPhotoUrl { get; set; }

    public string? CheckOutPhotoUrl { get; set; }

    public bool IsApproved { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? ApprovalComments { get; set; }

    public bool IsManualEntry { get; set; }

    public string? ManualEntryReason { get; set; }

    public List<string>? SupportingDocumentUrls { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual AttendanceStatusMaster AttendanceStatus { get; set; } = null!;
}
