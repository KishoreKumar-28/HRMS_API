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
        public Decimal? StartTime { get; set; } = 0;
        public Decimal? EndTime{ get; set; } = 0;
        public bool? IsActive { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; } = null!;

        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string? ReasonName { get; set; } = null!;

        public bool? IsProbation { get; set; }

        public bool? IsConfirmed { get; set; }

        public DateOnly? ConfirmedDate { get; set; }

        public DateOnly? RelievedDate { get; set; } 

        public int? ProbationMonths { get; set; }

        public DateOnly? JoiningDate { get; set; }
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

        public int? CreatedBy { get; set; }

        public int? EditedBy { get; set; }
        public string? ReasonToEdit { get; set; }
        public bool? IsProbation { get; set; }=false;

        public bool? IsConfirmed { get; set; } = false;

        public DateOnly? ConfirmedDate { get; set; } = null;

        public DateOnly? RelievedDate { get; set; } = null;

        public int? ProbationMonths { get; set; }

        public DateOnly? JoiningDate { get; set; }
    }

    public partial class PersonalDatumInDto
    {
        public int PersonalId { get; set; }

        public int UserId { get; set; }

        public string? Name { get; set; }

        public string? ShortName { get; set; }

        public DateTime? Dob { get; set; }

        public string? OfficialEmail { get; set; }

        public string? PersonalEmail { get; set; }

        public string? CountryOfBirth { get; set; }

        public string? DomicileState { get; set; }

        public string? PlaceOfBirth { get; set; }

        public string? HighQualification { get; set; }

        public bool? IsSpeciallyAbled { get; set; }

        public string? Religion { get; set; }

        public int? CreatedBy { get; set; }

        public int? EditedBy { get; set; }

       
        public string? ReasonToEdit { get; set; }
        public bool? IsActive { get; set; }
    }
    public class PersonalDataDto
    {
        public int PersonalId { get; set; }
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? ShortName { get; set; }
        public DateTime? DOB { get; set; }
        public string? OfficialEmail { get; set; }
        public string? PersonalEmail { get; set; }
        public string? CountryOfBirth { get; set; }
        public string? DomicileState { get; set; }
        public string? PlaceOfBirth { get; set; }
        public string? HighQualification { get; set; }
        public bool? IsSpeciallyAbled { get; set; }
        public string? Religion { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string? ReasonName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class MaritalDataDto
    {
        public int MaritalInfoId { get; set; }
        public int UserId { get; set; }
        public string MaritalStatus { get; set; }
        public DateTime? WeddingDate { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string EditedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
        public string ReasonName { get; set; }
        public bool? IsActive { get; set; }
    }
    public class MaritalDatumInDto
    {
        public int MaritalInfoId { get; set; }  
        public int UserId { get; set; }
        public string MaritalStatus { get; set; }
        public DateTime? WeddingDate { get; set; }
        public int? CreatedBy { get; set; }  
        public int? EditedBy { get; set; } 
        public string? ReasonToEdit { get; set; }
        public bool? IsActive { get; set; }
    }


}
