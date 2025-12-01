using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CandidateScreening
{
    public int CandidateId { get; set; }

    public int Mrfid { get; set; }

    public string CandidateName { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public DateOnly Dob { get; set; }

    public string EmailId { get; set; } = null!;

    public string ContactNumber { get; set; } = null!;

    public string HighestQualification { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    public string Institution { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? EditedBy { get; set; }

    public bool IsActive { get; set; }

    public string CurrentCtc { get; set; } = null!;

    public string ExpectedCtc { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string Hrremark { get; set; } = null!;

    public string EmployeeSource { get; set; } = null!;

    public int? ReferralEmployeeId { get; set; }

    public int? StatusId { get; set; }

    public int? ApprovedBy { get; set; }

    public bool? IsOfferReleased { get; set; }

    public short? DepartmentId { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public string? NoticePeriod { get; set; }

    public bool? IsAddCandidate { get; set; }

    public decimal? Percentage { get; set; }

    public DateOnly? EducationStartDate { get; set; }

    public DateOnly? EducationEndDate { get; set; }

    public string? ResumeName { get; set; }

    public string? ResumeUrl { get; set; }

    public int? OverallStatusId { get; set; }

    public string? Reason { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? AddressLine3 { get; set; }

    public short? CityId { get; set; }

    public short? StateId { get; set; }

    public short? CountryId { get; set; }

    public string? AlternateContactNumber { get; set; }

    public string? EmergencyContactPersonName { get; set; }

    public string? EmergencyContactNumber { get; set; }

    public string? Domicile { get; set; }

    public string? PlaceOfBirth { get; set; }

    public string? Religion { get; set; }

    public bool? IsSpeciallyAbled { get; set; }

    public string? Nationality { get; set; }

    public long? ReasonId { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<CandidateExperience> CandidateExperiences { get; set; } = new List<CandidateExperience>();

    public virtual ICollection<CandidateOfferStatus> CandidateOfferStatuses { get; set; } = new List<CandidateOfferStatus>();

    public virtual City? City { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Country? Country { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Department? Department { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    public virtual Mrfmaster Mrf { get; set; } = null!;

    public virtual Status? OverallStatus { get; set; }

    public virtual User? ReferralEmployee { get; set; }

    public virtual State? State { get; set; }

    public virtual Status? Status { get; set; }

    public virtual ICollection<TempUser> TempUsers { get; set; } = new List<TempUser>();
}
