using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{
    public class UserDto
    {

        public int UserId { get; set; }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string? EmployeeCode { get; set; }

        public short? RoleId { get; set; }
        public string? RoleName { get; set; }=null!;

        public short? BranchId { get; set; }
        public string? BranchName { get; set; }=null !;

        public short? DepartmentId { get; set; }
        public string? DepartmentName { get; set; } = null!;

        public short? TeamId { get; set; }
        public string? TeamName { get; set; } = null!;

        public short? DesignationId { get; set; }
        public string? Designation {  get; set; } = null!;

        public int? ReportingTo { get; set; }
        public string? ReportingToName { get; set; } = null!;

        public short? WeekScheduleId { get; set; }
        public string? WeekScheduleName { get; set; } = null!;
        public string? StartDay { get; set; } = null!;
        public string EndDay { get; set; } = null!;
        public short? ShiftId { get; set; }
        public string? ShiftName { get; set; } = null!;
        public DateTime? StartTime { get; set; } = null!;
        public DateTime? EndTime{ get; set; } = null!;
        public bool? IsActive { get; set; }

        public int? AddedBy { get; set; }
        public string? AddedByName { get; set; } = null!;

        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string? ReasonName { get; set; } = null!;

    }

    public class UserInDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; } 

        public string Password { get; set; } 

        public string EmployeeCode { get; set; }

        public short RoleId { get; set; }

        public short BranchId { get; set; }

        public short DepartmentId { get; set; }

        public short TeamId { get; set; }

        public short DesignationId { get; set; }

        public int ReportingTo { get; set; }

        public short WeekScheduleId { get; set; }

        public short ShiftId { get; set; }

        public bool IsActive { get; set; } = true;

        public int? AddedBy { get; set; }

        public int? EditedBy { get; set; }
        public string? ReasonToEdit { get; set; }
    }
}
