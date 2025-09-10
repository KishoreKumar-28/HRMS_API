using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeQualification
{
    public int QualificationId { get; set; }

    public int UserId { get; set; }

    public string Qualification { get; set; } = null!;

    public string? Specialization { get; set; }

    public string? University { get; set; }

    public string? Institute { get; set; }

    public string? MediumOfInstruction { get; set; }

    public int? YearOfPassing { get; set; }

    public string? CourseType { get; set; }

    public string? CourseAppraisal { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public long? ReasonId { get; set; }

    public int StatusId { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
