using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Company
{
    public Guid CompanyId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AnnualAttributeMaster> AnnualAttributeMasters { get; set; } = new List<AnnualAttributeMaster>();

    public virtual ICollection<AnnualReflectionQuestion> AnnualReflectionQuestions { get; set; } = new List<AnnualReflectionQuestion>();

    public virtual ICollection<AnnualReview> AnnualReviews { get; set; } = new List<AnnualReview>();

    public virtual ICollection<AppraisalCycleMaster> AppraisalCycleMasters { get; set; } = new List<AppraisalCycleMaster>();

    public virtual ICollection<ApproveCheckList> ApproveCheckLists { get; set; } = new List<ApproveCheckList>();

    public virtual ICollection<AssignShift> AssignShifts { get; set; } = new List<AssignShift>();

    public virtual ICollection<AttendancePolicy> AttendancePolicies { get; set; } = new List<AttendancePolicy>();

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public virtual ICollection<CandidateOfferStatus> CandidateOfferStatuses { get; set; } = new List<CandidateOfferStatus>();

    public virtual ICollection<CandidateScreening> CandidateScreenings { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursements { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CompOffMaster> CompOffMasters { get; set; } = new List<CompOffMaster>();

    public virtual ICollection<CostCenter> CostCenters { get; set; } = new List<CostCenter>();

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<DataReimbursement> DataReimbursements { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<Designation> Designations { get; set; } = new List<Designation>();

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EmailConfiguration> EmailConfigurations { get; set; } = new List<EmailConfiguration>();

    public virtual ICollection<EmployeeBand> EmployeeBands { get; set; } = new List<EmployeeBand>();

    public virtual ICollection<EmployeeGrade> EmployeeGrades { get; set; } = new List<EmployeeGrade>();

    public virtual ICollection<EmployeePrefixMaster> EmployeePrefixMasters { get; set; } = new List<EmployeePrefixMaster>();

    public virtual ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();

    public virtual ICollection<EventTemplate> EventTemplates { get; set; } = new List<EventTemplate>();

    public virtual ICollection<GlobalAnnualMaster> GlobalAnnualMasters { get; set; } = new List<GlobalAnnualMaster>();

    public virtual ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();

    public virtual ICollection<Hrallocation> Hrallocations { get; set; } = new List<Hrallocation>();

    public virtual ICollection<IntervalsToken> IntervalsTokens { get; set; } = new List<IntervalsToken>();

    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    public virtual ICollection<KnowledgeBaseConfig> KnowledgeBaseConfigs { get; set; } = new List<KnowledgeBaseConfig>();

    public virtual ICollection<KnowledgeBaseMaster> KnowledgeBaseMasters { get; set; } = new List<KnowledgeBaseMaster>();

    public virtual ICollection<LocalConveyance> LocalConveyances { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursements { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<Mrfmaster> Mrfmasters { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<NotificationConfiguration> NotificationConfigurations { get; set; } = new List<NotificationConfiguration>();

    public virtual ICollection<PanelMember> PanelMembers { get; set; } = new List<PanelMember>();

    public virtual ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();

    public virtual ICollection<PreofferCompanyDocument> PreofferCompanyDocuments { get; set; } = new List<PreofferCompanyDocument>();

    public virtual ICollection<PreofferTemplate> PreofferTemplates { get; set; } = new List<PreofferTemplate>();

    public virtual ICollection<QuarterMaster> QuarterMasters { get; set; } = new List<QuarterMaster>();

    public virtual ICollection<RelocationAllowance> RelocationAllowances { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    public virtual ICollection<ShiftAllowance> ShiftAllowances { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftChangeRequest> ShiftChangeRequests { get; set; } = new List<ShiftChangeRequest>();

    public virtual ICollection<Shift> Shifts { get; set; } = new List<Shift>();

    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();

    public virtual ICollection<TempUser> TempUsers { get; set; } = new List<TempUser>();

    public virtual ICollection<TrainingProgramMaster> TrainingProgramMasters { get; set; } = new List<TrainingProgramMaster>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<WfhPolicy> WfhPolicies { get; set; } = new List<WfhPolicy>();
}
