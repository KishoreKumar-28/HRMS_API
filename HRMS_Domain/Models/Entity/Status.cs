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

    public virtual ICollection<AnnualReview> AnnualReviews { get; set; } = new List<AnnualReview>();

    public virtual ICollection<CandidateScreening> CandidateScreeningOverallStatuses { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CandidateScreening> CandidateScreeningStatuses { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementFinanceStatuses { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementStatuses { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificationCourse> CertificationCourses { get; set; } = new List<CertificationCourse>();

    public virtual ICollection<ContactAddress> ContactAddresses { get; set; } = new List<ContactAddress>();

    public virtual ICollection<CoreSkill> CoreSkills { get; set; } = new List<CoreSkill>();

    public virtual ICollection<DataReimbursement> DataReimbursementFinanceStatuses { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<DataReimbursement> DataReimbursementStatuses { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<EmployeeAchievement> EmployeeAchievements { get; set; } = new List<EmployeeAchievement>();

    public virtual ICollection<EmployeeBankInfo> EmployeeBankInfos { get; set; } = new List<EmployeeBankInfo>();

    public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; } = new List<EmployeeFamily>();

    public virtual ICollection<EmployeeOtherCourse> EmployeeOtherCourses { get; set; } = new List<EmployeeOtherCourse>();

    public virtual ICollection<EmployeeProbation> EmployeeProbationConfirmationStatuses { get; set; } = new List<EmployeeProbation>();

    public virtual ICollection<EmployeeProbation> EmployeeProbationHrStatuses { get; set; } = new List<EmployeeProbation>();

    public virtual ICollection<EmployeeProbation> EmployeeProbationManagerStatuses { get; set; } = new List<EmployeeProbation>();

    public virtual ICollection<EmployeeQualification> EmployeeQualifications { get; set; } = new List<EmployeeQualification>();

    public virtual ICollection<EmployeeReference> EmployeeReferences { get; set; } = new List<EmployeeReference>();

    public virtual ICollection<GoalKraoverallComment> GoalKraoverallComments { get; set; } = new List<GoalKraoverallComment>();

    public virtual ICollection<GoalKrareview> GoalKrareviews { get; set; } = new List<GoalKrareview>();

    public virtual ICollection<GoalKra> GoalKras { get; set; } = new List<GoalKra>();

    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    public virtual ICollection<LanguageDatum> LanguageData { get; set; } = new List<LanguageDatum>();

    public virtual ICollection<LocalConveyance> LocalConveyanceFinanceStatuses { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<LocalConveyance> LocalConveyanceStatuses { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<Membership> Memberships { get; set; } = new List<Membership>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementFinanceStatuses { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementHrmanagerStatuses { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementReportingHeadStatuses { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementStatuses { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MrfstatusHistory> MrfstatusHistories { get; set; } = new List<MrfstatusHistory>();

    public virtual ICollection<PostofferApproval> PostofferApprovals { get; set; } = new List<PostofferApproval>();

    public virtual ICollection<PostofferEmployeeDocument> PostofferEmployeeDocuments { get; set; } = new List<PostofferEmployeeDocument>();

    public virtual ICollection<PreofferApproval> PreofferApprovals { get; set; } = new List<PreofferApproval>();

    public virtual ICollection<PreofferEmployeeDocument> PreofferEmployeeDocuments { get; set; } = new List<PreofferEmployeeDocument>();

    public virtual ICollection<PreviousEmployment> PreviousEmployments { get; set; } = new List<PreviousEmployment>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceFinanceStatuses { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceHrmanagerStatuses { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceReportingHeadStatuses { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceStatuses { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceFinanceStatuses { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceHrmanagerStatuses { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceReportingHeadStatuses { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceStatuses { get; set; } = new List<ShiftAllowance>();
}
