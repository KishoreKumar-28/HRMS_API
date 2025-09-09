using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class User
{
    public int UserId { get; set; }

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

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public bool IsProbation { get; set; }

    public bool IsConfirmed { get; set; }

    public DateOnly? ConfirmedDate { get; set; }

    public DateOnly? RelievedDate { get; set; }

    public int? ProbationMonths { get; set; }

    public DateOnly? JoiningDate { get; set; }

    public virtual ICollection<AuthToken> AuthTokens { get; set; } = new List<AuthToken>();

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<CertificationCourse> CertificationCourses { get; set; } = new List<CertificationCourse>();

    public virtual Department? Department { get; set; }

    public virtual Designation? Designation { get; set; }

    public virtual ICollection<DrivingDatum> DrivingData { get; set; } = new List<DrivingDatum>();

    public virtual ICollection<EmployeeReference> EmployeeReferences { get; set; } = new List<EmployeeReference>();

    public virtual ICollection<User> InverseReportingToNavigation { get; set; } = new List<User>();

    public virtual ICollection<LanguageDatum> LanguageData { get; set; } = new List<LanguageDatum>();

    public virtual ICollection<MaritalDatum> MaritalData { get; set; } = new List<MaritalDatum>();

    public virtual ICollection<MedicalDatum> MedicalData { get; set; } = new List<MedicalDatum>();

    public virtual ICollection<PassportDatum> PassportData { get; set; } = new List<PassportDatum>();

    public virtual ICollection<PersonalDatum> PersonalData { get; set; } = new List<PersonalDatum>();

    public virtual User? ReportingToNavigation { get; set; }

    public virtual Role? Role { get; set; }

    public virtual Shift? Shift { get; set; }

    public virtual Team? Team { get; set; }

    public virtual WeekSchedule? WeekSchedule { get; set; }
    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<User> InverseCreatedByNavigation { get; set; } = new List<User>();

    public virtual ICollection<User> InverseEditedByNavigation { get; set; } = new List<User>();
    public virtual ICollection<PersonalDatum> PersonalDatumCreatedByNavigations { get; set; } = new List<PersonalDatum>();

    public virtual ICollection<PersonalDatum> PersonalDatumEditedByNavigations { get; set; } = new List<PersonalDatum>();

    public virtual ICollection<PersonalDatum> PersonalDatumUsers { get; set; } = new List<PersonalDatum>();

}
