using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class TempUser
{
    public int TempUserId { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public short? DepartmentId { get; set; }

    public string PasswordHash { get; set; } = null!;

    public int? EmpTypeId { get; set; }

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }

    public bool IsConfirmed { get; set; }

    public bool IsProbation { get; set; }

    public DateOnly JoiningDate { get; set; }

    public string? Gender { get; set; }

    public bool FirstLogin { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsActive { get; set; }

    public int CandidateId { get; set; }

    public short? RoleId { get; set; }

    public virtual ICollection<AuthToken> AuthTokens { get; set; } = new List<AuthToken>();

    public virtual Branch? Branch { get; set; }

    public virtual CandidateScreening Candidate { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Department? Department { get; set; }

    public virtual EmployeeType? EmpType { get; set; }

    public virtual ICollection<PreofferEmployeeDetail> PreofferEmployeeDetails { get; set; } = new List<PreofferEmployeeDetail>();

    public virtual ICollection<PreofferEmployeeDocument> PreofferEmployeeDocumentCreatedByNavigations { get; set; } = new List<PreofferEmployeeDocument>();

    public virtual ICollection<PreofferEmployeeDocument> PreofferEmployeeDocumentEditedByNavigations { get; set; } = new List<PreofferEmployeeDocument>();

    public virtual ICollection<PreofferEmployeeDocument> PreofferEmployeeDocumentUsers { get; set; } = new List<PreofferEmployeeDocument>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<SalaryBreakUp> SalaryBreakUps { get; set; } = new List<SalaryBreakUp>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
