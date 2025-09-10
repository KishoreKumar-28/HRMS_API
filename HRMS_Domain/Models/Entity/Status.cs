using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Status
{
    public int StatusId { get; set; }

    public string StatusAction { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<CertificationCourse> CertificationCourses { get; set; } = new List<CertificationCourse>();

    public virtual ICollection<CoreSkill> CoreSkills { get; set; } = new List<CoreSkill>();

    public virtual ICollection<EmployeeAchievement> EmployeeAchievements { get; set; } = new List<EmployeeAchievement>();

    public virtual ICollection<EmployeeReference> EmployeeReferences { get; set; } = new List<EmployeeReference>();
    public virtual ICollection<EmployeeBankInfo> EmployeeBankInfos { get; set; } = new List<EmployeeBankInfo>();
}
