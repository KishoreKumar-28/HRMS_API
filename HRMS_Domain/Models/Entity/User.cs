using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class User
{
    public short UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? EmployeeCode { get; set; }

    public short? RoleId { get; set; }

    public short? BranchId { get; set; }

    public short? DepartmentId { get; set; }

    public short? TeamId { get; set; }

    public short? DesignationId { get; set; }

    public int? ReportingTo { get; set; }

    public short? WeekScheduleId { get; set; }

    public short? ShiftId { get; set; }

    public bool? IsActive { get; set; }

    public int? AddedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }
}
