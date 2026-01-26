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

    public Guid CompanyId { get; set; }

    public int? EmpTypeId { get; set; }

    public string? ProfileImage { get; set; }

    public string Gender { get; set; } = null!;

    public string? PersonalEmail { get; set; }

    public bool? FirstLogin { get; set; }

    public long? GradeId { get; set; }

    public int? TempUserId { get; set; }

    public virtual ICollection<AchievementType> AchievementTypeCreatedByNavigations { get; set; } = new List<AchievementType>();

    public virtual ICollection<AchievementType> AchievementTypeEditedByNavigations { get; set; } = new List<AchievementType>();

    public virtual ICollection<AnnualAttributeMaster> AnnualAttributeMasterCreatedByNavigations { get; set; } = new List<AnnualAttributeMaster>();

    public virtual ICollection<AnnualAttributeMaster> AnnualAttributeMasterEditedByNavigations { get; set; } = new List<AnnualAttributeMaster>();

    public virtual ICollection<AnnualAttributeQuestion> AnnualAttributeQuestionCreatedByNavigations { get; set; } = new List<AnnualAttributeQuestion>();

    public virtual ICollection<AnnualAttributeQuestion> AnnualAttributeQuestionEditedByNavigations { get; set; } = new List<AnnualAttributeQuestion>();

    public virtual ICollection<AnnualAttributeResponse> AnnualAttributeResponseCreatedByNavigations { get; set; } = new List<AnnualAttributeResponse>();

    public virtual ICollection<AnnualAttributeResponse> AnnualAttributeResponseEditedByNavigations { get; set; } = new List<AnnualAttributeResponse>();

    public virtual ICollection<AnnualReflectionAnswer> AnnualReflectionAnswerCreatedByNavigations { get; set; } = new List<AnnualReflectionAnswer>();

    public virtual ICollection<AnnualReflectionAnswer> AnnualReflectionAnswerEditedByNavigations { get; set; } = new List<AnnualReflectionAnswer>();

    public virtual ICollection<AnnualReflectionQuestion> AnnualReflectionQuestionCreatedByNavigations { get; set; } = new List<AnnualReflectionQuestion>();

    public virtual ICollection<AnnualReflectionQuestion> AnnualReflectionQuestionEditedByNavigations { get; set; } = new List<AnnualReflectionQuestion>();

    public virtual ICollection<AnnualReview> AnnualReviewEmployees { get; set; } = new List<AnnualReview>();

    public virtual ICollection<AnnualReview> AnnualReviewManagers { get; set; } = new List<AnnualReview>();

    public virtual ICollection<AnnualReviewNineBoxOutcome> AnnualReviewNineBoxOutcomeEmployees { get; set; } = new List<AnnualReviewNineBoxOutcome>();

    public virtual ICollection<AnnualReviewNineBoxOutcome> AnnualReviewNineBoxOutcomeManagers { get; set; } = new List<AnnualReviewNineBoxOutcome>();

    public virtual ICollection<AnnualTrainingNeed> AnnualTrainingNeedCreatedByNavigations { get; set; } = new List<AnnualTrainingNeed>();

    public virtual ICollection<AnnualTrainingNeed> AnnualTrainingNeedEditedByNavigations { get; set; } = new List<AnnualTrainingNeed>();

    public virtual ICollection<AnnualTrainingNeed> AnnualTrainingNeedEntryByUsers { get; set; } = new List<AnnualTrainingNeed>();

    public virtual ICollection<AppraisalCycleMaster> AppraisalCycleMasterCreatedByNavigations { get; set; } = new List<AppraisalCycleMaster>();

    public virtual ICollection<AppraisalCycleMaster> AppraisalCycleMasterEditedByNavigations { get; set; } = new List<AppraisalCycleMaster>();

    public virtual ICollection<AssignShift> AssignShiftCreatedByNavigations { get; set; } = new List<AssignShift>();

    public virtual ICollection<AssignShift> AssignShiftEditedByNavigations { get; set; } = new List<AssignShift>();

    public virtual ICollection<AssignShift> AssignShiftUsers { get; set; } = new List<AssignShift>();

    public virtual ICollection<AttendanceLocation> AttendanceLocationCreatedByNavigations { get; set; } = new List<AttendanceLocation>();

    public virtual ICollection<AttendanceLocation> AttendanceLocationEditedByNavigations { get; set; } = new List<AttendanceLocation>();

    public virtual ICollection<AttendancePunch> AttendancePunchCreatedByNavigations { get; set; } = new List<AttendancePunch>();

    public virtual ICollection<AttendancePunch> AttendancePunchUsers { get; set; } = new List<AttendancePunch>();

    public virtual ICollection<AttendanceRegularization> AttendanceRegularizationReviewerUsers { get; set; } = new List<AttendanceRegularization>();

    public virtual ICollection<AttendanceRegularization> AttendanceRegularizationUsers { get; set; } = new List<AttendanceRegularization>();

    public virtual ICollection<AttendanceStatusMaster> AttendanceStatusMasterCreatedByNavigations { get; set; } = new List<AttendanceStatusMaster>();

    public virtual ICollection<AttendanceStatusMaster> AttendanceStatusMasterEditedByNavigations { get; set; } = new List<AttendanceStatusMaster>();

    public virtual ICollection<AuthToken> AuthTokens { get; set; } = new List<AuthToken>();

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<BranchAddress> BranchAddressCreatedByNavigations { get; set; } = new List<BranchAddress>();

    public virtual ICollection<BranchAddress> BranchAddressEditedByNavigations { get; set; } = new List<BranchAddress>();

    public virtual ICollection<Branch> BranchCreatedByNavigations { get; set; } = new List<Branch>();

    public virtual ICollection<Branch> BranchEditedByNavigations { get; set; } = new List<Branch>();

    public virtual ICollection<CandidateScreening> CandidateScreeningApprovedByNavigations { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CandidateScreening> CandidateScreeningCreatedByNavigations { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CandidateScreening> CandidateScreeningEditedByNavigations { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CandidateScreening> CandidateScreeningReferralEmployees { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CategoryMaster> CategoryMasterCreatedByNavigations { get; set; } = new List<CategoryMaster>();

    public virtual ICollection<CategoryMaster> CategoryMasterUpdatedByNavigations { get; set; } = new List<CategoryMaster>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementCreatedByNavigations { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementEditedByNavigations { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementFinanceApprovedByNavigations { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementHrmanagerApprovedByNavigations { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementReportingHeadApprovedByNavigations { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursementUsers { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CertificationCourse> CertificationCourseCreatedByNavigations { get; set; } = new List<CertificationCourse>();

    public virtual ICollection<CertificationCourse> CertificationCourseEditedByNavigations { get; set; } = new List<CertificationCourse>();

    public virtual ICollection<CertificationCourse> CertificationCourseUsers { get; set; } = new List<CertificationCourse>();

    public virtual ICollection<City> CityCreatedByNavigations { get; set; } = new List<City>();

    public virtual ICollection<City> CityEditedByNavigations { get; set; } = new List<City>();

    public virtual ICollection<CompOffMaster> CompOffMasters { get; set; } = new List<CompOffMaster>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Company> CompanyCreatedByNavigations { get; set; } = new List<Company>();

    public virtual ICollection<Company> CompanyEditedByNavigations { get; set; } = new List<Company>();

    public virtual ICollection<ContactAddress> ContactAddressCreatedByNavigations { get; set; } = new List<ContactAddress>();

    public virtual ICollection<ContactAddress> ContactAddressEditedByNavigations { get; set; } = new List<ContactAddress>();

    public virtual ICollection<ContactAddress> ContactAddressUsers { get; set; } = new List<ContactAddress>();

    public virtual ICollection<CoreSkill> CoreSkillCreatedByNavigations { get; set; } = new List<CoreSkill>();

    public virtual ICollection<CoreSkill> CoreSkillEditedByNavigations { get; set; } = new List<CoreSkill>();

    public virtual ICollection<CoreSkill> CoreSkillUsers { get; set; } = new List<CoreSkill>();

    public virtual ICollection<Country> CountryCreatedByNavigations { get; set; } = new List<Country>();

    public virtual ICollection<Country> CountryEditedByNavigations { get; set; } = new List<Country>();

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<DailyAttendance> DailyAttendanceCreatedByNavigations { get; set; } = new List<DailyAttendance>();

    public virtual ICollection<DailyAttendance> DailyAttendanceEditedByNavigations { get; set; } = new List<DailyAttendance>();

    public virtual ICollection<DailyAttendance> DailyAttendanceUsers { get; set; } = new List<DailyAttendance>();

    public virtual ICollection<DataReimbursement> DataReimbursementCreatedByNavigations { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<DataReimbursement> DataReimbursementEditedByNavigations { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<DataReimbursement> DataReimbursementFinanceApprovedByNavigations { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<DataReimbursement> DataReimbursementHrmanagerApprovedByNavigations { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<DataReimbursement> DataReimbursementReportingHeadApprovedByNavigations { get; set; } = new List<DataReimbursement>();

    public virtual ICollection<DataReimbursement> DataReimbursementUsers { get; set; } = new List<DataReimbursement>();

    public virtual Department? Department { get; set; }

    public virtual ICollection<Department> DepartmentCreatedByNavigations { get; set; } = new List<Department>();

    public virtual ICollection<Department> DepartmentEditedByNavigations { get; set; } = new List<Department>();

    public virtual Designation? Designation { get; set; }

    public virtual ICollection<Designation> DesignationCreatedByNavigations { get; set; } = new List<Designation>();

    public virtual ICollection<Designation> DesignationEditedByNavigations { get; set; } = new List<Designation>();

    public virtual ICollection<DeviceTypeMaster> DeviceTypeMasterCreatedByNavigations { get; set; } = new List<DeviceTypeMaster>();

    public virtual ICollection<DeviceTypeMaster> DeviceTypeMasterEditedByNavigations { get; set; } = new List<DeviceTypeMaster>();

    public virtual ICollection<DeviceUserMap> DeviceUserMaps { get; set; } = new List<DeviceUserMap>();

    public virtual ICollection<DocumentType> DocumentTypeCreatedByNavigations { get; set; } = new List<DocumentType>();

    public virtual ICollection<DocumentType> DocumentTypeEditedByNavigations { get; set; } = new List<DocumentType>();

    public virtual ICollection<DocumentTypeMaster> DocumentTypeMasterCreatedByNavigations { get; set; } = new List<DocumentTypeMaster>();

    public virtual ICollection<DocumentTypeMaster> DocumentTypeMasterEditedByNavigations { get; set; } = new List<DocumentTypeMaster>();

    public virtual ICollection<DrivingDatum> DrivingDatumCreatedByNavigations { get; set; } = new List<DrivingDatum>();

    public virtual ICollection<DrivingDatum> DrivingDatumEditedByNavigations { get; set; } = new List<DrivingDatum>();

    public virtual ICollection<DrivingDatum> DrivingDatumUsers { get; set; } = new List<DrivingDatum>();

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EmailConfiguration> EmailConfigurationCreatedByNavigations { get; set; } = new List<EmailConfiguration>();

    public virtual ICollection<EmailConfiguration> EmailConfigurationEditedByNavigations { get; set; } = new List<EmailConfiguration>();

    public virtual EmployeeType? EmpType { get; set; }

    public virtual ICollection<EmployeeAchievement> EmployeeAchievementCreatedByNavigations { get; set; } = new List<EmployeeAchievement>();

    public virtual ICollection<EmployeeAchievement> EmployeeAchievementEditedByNavigations { get; set; } = new List<EmployeeAchievement>();

    public virtual ICollection<EmployeeAchievement> EmployeeAchievementUsers { get; set; } = new List<EmployeeAchievement>();

    public virtual ICollection<EmployeeAttendancePolicy> EmployeeAttendancePolicies { get; set; } = new List<EmployeeAttendancePolicy>();

    public virtual ICollection<EmployeeBand> EmployeeBandCreatedByNavigations { get; set; } = new List<EmployeeBand>();

    public virtual ICollection<EmployeeBand> EmployeeBandEditedByNavigations { get; set; } = new List<EmployeeBand>();

    public virtual ICollection<EmployeeBankInfo> EmployeeBankInfoCreatedByNavigations { get; set; } = new List<EmployeeBankInfo>();

    public virtual ICollection<EmployeeBankInfo> EmployeeBankInfoEditedByNavigations { get; set; } = new List<EmployeeBankInfo>();

    public virtual ICollection<EmployeeBankInfo> EmployeeBankInfoUsers { get; set; } = new List<EmployeeBankInfo>();

    public virtual ICollection<EmployeeFamily> EmployeeFamilyCreatedByNavigations { get; set; } = new List<EmployeeFamily>();

    public virtual ICollection<EmployeeFamily> EmployeeFamilyEditedByNavigations { get; set; } = new List<EmployeeFamily>();

    public virtual ICollection<EmployeeFamily> EmployeeFamilyUsers { get; set; } = new List<EmployeeFamily>();

    public virtual ICollection<EmployeeGrade> EmployeeGradeCreatedByNavigations { get; set; } = new List<EmployeeGrade>();

    public virtual ICollection<EmployeeGrade> EmployeeGradeEditedByNavigations { get; set; } = new List<EmployeeGrade>();

    public virtual ICollection<EmployeeOffboard> EmployeeOffboards { get; set; } = new List<EmployeeOffboard>();

    public virtual ICollection<EmployeeOtherCourse> EmployeeOtherCourseCreatedByNavigations { get; set; } = new List<EmployeeOtherCourse>();

    public virtual ICollection<EmployeeOtherCourse> EmployeeOtherCourseEditedByNavigations { get; set; } = new List<EmployeeOtherCourse>();

    public virtual ICollection<EmployeeOtherCourse> EmployeeOtherCourseUsers { get; set; } = new List<EmployeeOtherCourse>();

    public virtual ICollection<EmployeePrefixMaster> EmployeePrefixMasterCreatedByNavigations { get; set; } = new List<EmployeePrefixMaster>();

    public virtual ICollection<EmployeePrefixMaster> EmployeePrefixMasterEditedByNavigations { get; set; } = new List<EmployeePrefixMaster>();

    public virtual ICollection<EmployeeProbation> EmployeeProbationCreatedByNavigations { get; set; } = new List<EmployeeProbation>();

    public virtual ICollection<EmployeeProbation> EmployeeProbationUpdatedByNavigations { get; set; } = new List<EmployeeProbation>();

    public virtual ICollection<EmployeeQualification> EmployeeQualificationCreatedByNavigations { get; set; } = new List<EmployeeQualification>();

    public virtual ICollection<EmployeeQualification> EmployeeQualificationEditedByNavigations { get; set; } = new List<EmployeeQualification>();

    public virtual ICollection<EmployeeQualification> EmployeeQualificationUsers { get; set; } = new List<EmployeeQualification>();

    public virtual ICollection<EmployeeReference> EmployeeReferenceCreatedByNavigations { get; set; } = new List<EmployeeReference>();

    public virtual ICollection<EmployeeReference> EmployeeReferenceEditedByNavigations { get; set; } = new List<EmployeeReference>();

    public virtual ICollection<EmployeeReference> EmployeeReferenceUsers { get; set; } = new List<EmployeeReference>();

    public virtual ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();

    public virtual ICollection<EventGreeting> EventGreetingRecipientUsers { get; set; } = new List<EventGreeting>();

    public virtual ICollection<EventGreeting> EventGreetingSenderUsers { get; set; } = new List<EventGreeting>();

    public virtual ICollection<EventTemplate> EventTemplateCreatedByNavigations { get; set; } = new List<EventTemplate>();

    public virtual ICollection<EventTemplate> EventTemplateEditedByNavigations { get; set; } = new List<EventTemplate>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual ICollection<EventsOption> EventsOptionCreatedByNavigations { get; set; } = new List<EventsOption>();

    public virtual ICollection<EventsOption> EventsOptionEditedByNavigations { get; set; } = new List<EventsOption>();

    public virtual ICollection<GlobalAnnualMaster> GlobalAnnualMasterCreatedByNavigations { get; set; } = new List<GlobalAnnualMaster>();

    public virtual ICollection<GlobalAnnualMaster> GlobalAnnualMasterEditedByNavigations { get; set; } = new List<GlobalAnnualMaster>();

    public virtual ICollection<GoalKra> GoalKraCreatedByNavigations { get; set; } = new List<GoalKra>();

    public virtual ICollection<GoalKra> GoalKraEditedByNavigations { get; set; } = new List<GoalKra>();

    public virtual ICollection<GoalKra> GoalKraUsers { get; set; } = new List<GoalKra>();

    public virtual ICollection<GoalKraoverallComment> GoalKraoverallCommentReviewees { get; set; } = new List<GoalKraoverallComment>();

    public virtual ICollection<GoalKraoverallComment> GoalKraoverallCommentUsers { get; set; } = new List<GoalKraoverallComment>();

    public virtual ICollection<GoalKrareviewComment> GoalKrareviewComments { get; set; } = new List<GoalKrareviewComment>();

    public virtual ICollection<GoalKrareview> GoalKrareviews { get; set; } = new List<GoalKrareview>();

    public virtual EmployeeGrade? Grade { get; set; }

    public virtual ICollection<Holiday> HolidayCreatedByNavigations { get; set; } = new List<Holiday>();

    public virtual ICollection<Holiday> HolidayEditedByNavigations { get; set; } = new List<Holiday>();

    public virtual ICollection<Hrallocation> HrallocationAllocatedToNavigations { get; set; } = new List<Hrallocation>();

    public virtual ICollection<Hrallocation> HrallocationCreatedByNavigations { get; set; } = new List<Hrallocation>();

    public virtual ICollection<Hrallocation> HrallocationEditedByNavigations { get; set; } = new List<Hrallocation>();

    public virtual ICollection<IdCardTypeMaster> IdCardTypeMasterCreatedByNavigations { get; set; } = new List<IdCardTypeMaster>();

    public virtual ICollection<IdCardTypeMaster> IdCardTypeMasterUpdatedByNavigations { get; set; } = new List<IdCardTypeMaster>();

    public virtual ICollection<IdentificationDetail> IdentificationDetailCreatedByNavigations { get; set; } = new List<IdentificationDetail>();

    public virtual ICollection<IdentificationDetail> IdentificationDetailEditedByNavigations { get; set; } = new List<IdentificationDetail>();

    public virtual ICollection<IdentificationDetail> IdentificationDetailUsers { get; set; } = new List<IdentificationDetail>();

    public virtual ICollection<Interview> InterviewCreatedByNavigations { get; set; } = new List<Interview>();

    public virtual ICollection<Interview> InterviewEditedByNavigations { get; set; } = new List<Interview>();

    public virtual ICollection<Interview> InterviewFeedbackByNavigations { get; set; } = new List<Interview>();

    public virtual ICollection<Interview> InterviewPrimaryInterviewerNavigations { get; set; } = new List<Interview>();

    public virtual ICollection<Interview> InterviewSecondaryInterviewerNavigations { get; set; } = new List<Interview>();

    public virtual ICollection<User> InverseCreatedByNavigation { get; set; } = new List<User>();

    public virtual ICollection<User> InverseEditedByNavigation { get; set; } = new List<User>();

    public virtual ICollection<User> InverseReportingToNavigation { get; set; } = new List<User>();

    public virtual ICollection<KnowledgeBaseConfig> KnowledgeBaseConfigCreatedByNavigations { get; set; } = new List<KnowledgeBaseConfig>();

    public virtual ICollection<KnowledgeBaseConfig> KnowledgeBaseConfigEditedByNavigations { get; set; } = new List<KnowledgeBaseConfig>();

    public virtual ICollection<KnowledgeBaseDatum> KnowledgeBaseDatumCreatedByNavigations { get; set; } = new List<KnowledgeBaseDatum>();

    public virtual ICollection<KnowledgeBaseDatum> KnowledgeBaseDatumEditedByNavigations { get; set; } = new List<KnowledgeBaseDatum>();

    public virtual ICollection<KnowledgeBaseMaster> KnowledgeBaseMasterCreatedByNavigations { get; set; } = new List<KnowledgeBaseMaster>();

    public virtual ICollection<KnowledgeBaseMaster> KnowledgeBaseMasterEditedByNavigations { get; set; } = new List<KnowledgeBaseMaster>();

    public virtual ICollection<Language> LanguageCreatedByNavigations { get; set; } = new List<Language>();

    public virtual ICollection<LanguageDatum> LanguageDatumCreatedByNavigations { get; set; } = new List<LanguageDatum>();

    public virtual ICollection<LanguageDatum> LanguageDatumEditedByNavigations { get; set; } = new List<LanguageDatum>();

    public virtual ICollection<LanguageDatum> LanguageDatumUsers { get; set; } = new List<LanguageDatum>();

    public virtual ICollection<Language> LanguageEditedByNavigations { get; set; } = new List<Language>();

    public virtual ICollection<LeaveEntitlement> LeaveEntitlements { get; set; } = new List<LeaveEntitlement>();

    public virtual ICollection<LeaveTransaction> LeaveTransactionEmps { get; set; } = new List<LeaveTransaction>();

    public virtual ICollection<LeaveTransaction> LeaveTransactionStatusChangedByNavigations { get; set; } = new List<LeaveTransaction>();

    public virtual ICollection<LocalConveyance> LocalConveyanceCreatedByNavigations { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<LocalConveyance> LocalConveyanceEditedByNavigations { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<LocalConveyance> LocalConveyanceFinanceApprovedByNavigations { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<LocalConveyance> LocalConveyanceHrmanagerApprovedByNavigations { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<LocalConveyance> LocalConveyanceReportingHeadApprovedByNavigations { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<LocalConveyance> LocalConveyanceUsers { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<MaritalDatum> MaritalDatumCreatedByNavigations { get; set; } = new List<MaritalDatum>();

    public virtual ICollection<MaritalDatum> MaritalDatumEditedByNavigations { get; set; } = new List<MaritalDatum>();

    public virtual ICollection<MaritalDatum> MaritalDatumUsers { get; set; } = new List<MaritalDatum>();

    public virtual ICollection<MedicalDatum> MedicalDatumCreatedByNavigations { get; set; } = new List<MedicalDatum>();

    public virtual ICollection<MedicalDatum> MedicalDatumEditedByNavigations { get; set; } = new List<MedicalDatum>();

    public virtual ICollection<MedicalDatum> MedicalDatumUsers { get; set; } = new List<MedicalDatum>();

    public virtual ICollection<Membership> MembershipCreatedByNavigations { get; set; } = new List<Membership>();

    public virtual ICollection<Membership> MembershipEditedByNavigations { get; set; } = new List<Membership>();

    public virtual ICollection<Membership> MembershipUsers { get; set; } = new List<Membership>();

    public virtual ICollection<Menu> MenuCreatedByNavigations { get; set; } = new List<Menu>();

    public virtual ICollection<Menu> MenuEditedByNavigations { get; set; } = new List<Menu>();

    public virtual ICollection<MenuTransaction> MenuTransactionCreatedByNavigations { get; set; } = new List<MenuTransaction>();

    public virtual ICollection<MenuTransaction> MenuTransactionEditedByNavigations { get; set; } = new List<MenuTransaction>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementCreatedByNavigations { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementEditedByNavigations { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementFinanceApprovedByNavigations { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementHrmanagerApprovedByNavigations { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementReportingHeadApprovedByNavigations { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursementUsers { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<Mrfmaster> MrfmasterCreatedByNavigations { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<Mrfmaster> MrfmasterEditedByNavigations { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<Mrfmaster> MrfmasterExistingEmployees { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<Mrfmaster> MrfmasterReportingManagers { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<Mrfmaster> MrfmasterRequestedByNavigations { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<MrfstatusHistory> MrfstatusHistoryApprovedByNavigations { get; set; } = new List<MrfstatusHistory>();

    public virtual ICollection<MrfstatusHistory> MrfstatusHistoryCreatedByNavigations { get; set; } = new List<MrfstatusHistory>();

    public virtual ICollection<MrfstatusHistory> MrfstatusHistoryEditedByNavigations { get; set; } = new List<MrfstatusHistory>();

    public virtual ICollection<NineBoxMatrixMaster> NineBoxMatrixMasterCreatedByNavigations { get; set; } = new List<NineBoxMatrixMaster>();

    public virtual ICollection<NineBoxMatrixMaster> NineBoxMatrixMasterUpdatedByNavigations { get; set; } = new List<NineBoxMatrixMaster>();

    public virtual ICollection<NotificationConfiguration> NotificationConfigurationCreatedByNavigations { get; set; } = new List<NotificationConfiguration>();

    public virtual ICollection<NotificationConfiguration> NotificationConfigurationEditedByNavigations { get; set; } = new List<NotificationConfiguration>();

    public virtual ICollection<PassportDatum> PassportDatumCreatedByNavigations { get; set; } = new List<PassportDatum>();

    public virtual ICollection<PassportDatum> PassportDatumEditedByNavigations { get; set; } = new List<PassportDatum>();

    public virtual ICollection<PassportDatum> PassportDatumUsers { get; set; } = new List<PassportDatum>();

    public virtual ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();

    public virtual ICollection<Permission> PermissionCreatedByNavigations { get; set; } = new List<Permission>();

    public virtual ICollection<Permission> PermissionEditedByNavigations { get; set; } = new List<Permission>();

    public virtual ICollection<PersonalDatum> PersonalDatumCreatedByNavigations { get; set; } = new List<PersonalDatum>();

    public virtual ICollection<PersonalDatum> PersonalDatumEditedByNavigations { get; set; } = new List<PersonalDatum>();

    public virtual ICollection<PersonalDatum> PersonalDatumUsers { get; set; } = new List<PersonalDatum>();

    public virtual ICollection<PostofferApproval> PostofferApprovalCreatedByNavigations { get; set; } = new List<PostofferApproval>();

    public virtual ICollection<PostofferApproval> PostofferApprovalEditedByNavigations { get; set; } = new List<PostofferApproval>();

    public virtual ICollection<PostofferEmployeeDocument> PostofferEmployeeDocumentCreatedByNavigations { get; set; } = new List<PostofferEmployeeDocument>();

    public virtual ICollection<PostofferEmployeeDocument> PostofferEmployeeDocumentEditedByNavigations { get; set; } = new List<PostofferEmployeeDocument>();

    public virtual ICollection<PostofferEmployeeDocument> PostofferEmployeeDocumentUsers { get; set; } = new List<PostofferEmployeeDocument>();

    public virtual ICollection<PreofferApproval> PreofferApprovalCreatedByNavigations { get; set; } = new List<PreofferApproval>();

    public virtual ICollection<PreofferApproval> PreofferApprovalEditedByNavigations { get; set; } = new List<PreofferApproval>();

    public virtual ICollection<PreofferCompanyDocument> PreofferCompanyDocumentCreatedByNavigations { get; set; } = new List<PreofferCompanyDocument>();

    public virtual ICollection<PreofferCompanyDocument> PreofferCompanyDocumentEditedByNavigations { get; set; } = new List<PreofferCompanyDocument>();

    public virtual ICollection<PreviousEmployment> PreviousEmploymentCreatedByNavigations { get; set; } = new List<PreviousEmployment>();

    public virtual ICollection<PreviousEmployment> PreviousEmploymentEditedByNavigations { get; set; } = new List<PreviousEmployment>();

    public virtual ICollection<PreviousEmployment> PreviousEmploymentUsers { get; set; } = new List<PreviousEmployment>();

    public virtual ICollection<PunchModeMaster> PunchModeMasterCreatedByNavigations { get; set; } = new List<PunchModeMaster>();

    public virtual ICollection<PunchModeMaster> PunchModeMasterEditedByNavigations { get; set; } = new List<PunchModeMaster>();

    public virtual ICollection<PunchTypeMaster> PunchTypeMasterCreatedByNavigations { get; set; } = new List<PunchTypeMaster>();

    public virtual ICollection<PunchTypeMaster> PunchTypeMasterEditedByNavigations { get; set; } = new List<PunchTypeMaster>();

    public virtual ICollection<QuarterMaster> QuarterMasterCreatedByNavigations { get; set; } = new List<QuarterMaster>();

    public virtual ICollection<QuarterMaster> QuarterMasterEditedByNavigations { get; set; } = new List<QuarterMaster>();

    public virtual ICollection<QuarterlyGoal> QuarterlyGoalCreatedByNavigations { get; set; } = new List<QuarterlyGoal>();

    public virtual ICollection<QuarterlyGoal> QuarterlyGoalEditedByNavigations { get; set; } = new List<QuarterlyGoal>();

    public virtual ICollection<QuarterlyReview> QuarterlyReviewCreatedByNavigations { get; set; } = new List<QuarterlyReview>();

    public virtual ICollection<QuarterlyReview> QuarterlyReviewEditedByNavigations { get; set; } = new List<QuarterlyReview>();

    public virtual ICollection<QuarterlyReviewOutcome> QuarterlyReviewOutcomeCreatedByNavigations { get; set; } = new List<QuarterlyReviewOutcome>();

    public virtual ICollection<QuarterlyReviewOutcome> QuarterlyReviewOutcomeUpdatedByNavigations { get; set; } = new List<QuarterlyReviewOutcome>();

    public virtual ICollection<QuarterlyReviewOutcome> QuarterlyReviewOutcomeUsers { get; set; } = new List<QuarterlyReviewOutcome>();

    public virtual ICollection<QuarterlyReviewPotentialInput> QuarterlyReviewPotentialInputCreatedByNavigations { get; set; } = new List<QuarterlyReviewPotentialInput>();

    public virtual ICollection<QuarterlyReviewPotentialInput> QuarterlyReviewPotentialInputManagers { get; set; } = new List<QuarterlyReviewPotentialInput>();

    public virtual ICollection<QuarterlyReviewPotentialInput> QuarterlyReviewPotentialInputUpdatedByNavigations { get; set; } = new List<QuarterlyReviewPotentialInput>();

    public virtual ICollection<QuarterlyReviewPotentialInput> QuarterlyReviewPotentialInputUsers { get; set; } = new List<QuarterlyReviewPotentialInput>();

    public virtual ICollection<RatingDefinition> RatingDefinitionCreatedByNavigations { get; set; } = new List<RatingDefinition>();

    public virtual ICollection<RatingDefinition> RatingDefinitionEditedByNavigations { get; set; } = new List<RatingDefinition>();

    public virtual ICollection<RegularizationTypeMaster> RegularizationTypeMasterCreatedByNavigations { get; set; } = new List<RegularizationTypeMaster>();

    public virtual ICollection<RegularizationTypeMaster> RegularizationTypeMasterEditedByNavigations { get; set; } = new List<RegularizationTypeMaster>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceCreatedByNavigations { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceEditedByNavigations { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceFinanceApprovedByNavigations { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceHrmanagerApprovedByNavigations { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceReportingHeadApprovedByNavigations { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<RelocationAllowance> RelocationAllowanceUsers { get; set; } = new List<RelocationAllowance>();

    public virtual User? ReportingToNavigation { get; set; }

    public virtual Role? Role { get; set; }

    public virtual ICollection<RolePermission> RolePermissionCreatedByNavigations { get; set; } = new List<RolePermission>();

    public virtual ICollection<RolePermission> RolePermissionEditedByNavigations { get; set; } = new List<RolePermission>();

    public virtual ICollection<SalaryBreakUp> SalaryBreakUpCreatedByNavigations { get; set; } = new List<SalaryBreakUp>();

    public virtual ICollection<SalaryBreakUp> SalaryBreakUpEditedByNavigations { get; set; } = new List<SalaryBreakUp>();

    public virtual ICollection<SalaryBreakUp> SalaryBreakUpUsers { get; set; } = new List<SalaryBreakUp>();

    public virtual Shift? Shift { get; set; }

    public virtual ICollection<ShiftAllowance> ShiftAllowanceCreatedByNavigations { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceEditedByNavigations { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceFinanceApprovedByNavigations { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceHrmanagerApprovedByNavigations { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceReportingHeadApprovedByNavigations { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowanceUsers { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<ShiftChangeRequest> ShiftChangeRequestCreatedByNavigations { get; set; } = new List<ShiftChangeRequest>();

    public virtual ICollection<ShiftChangeRequest> ShiftChangeRequestUpdatedByNavigations { get; set; } = new List<ShiftChangeRequest>();

    public virtual ICollection<ShiftChangeRequest> ShiftChangeRequestUsers { get; set; } = new List<ShiftChangeRequest>();

    public virtual ICollection<Shift> ShiftCreatedByNavigations { get; set; } = new List<Shift>();

    public virtual ICollection<Shift> ShiftEditedByNavigations { get; set; } = new List<Shift>();

    public virtual ICollection<ShiftType> ShiftTypeCreatedByNavigations { get; set; } = new List<ShiftType>();

    public virtual ICollection<ShiftType> ShiftTypeEditedByNavigations { get; set; } = new List<ShiftType>();

    public virtual ICollection<State> StateCreatedByNavigations { get; set; } = new List<State>();

    public virtual ICollection<State> StateEditedByNavigations { get; set; } = new List<State>();

    public virtual Team? Team { get; set; }

    public virtual ICollection<Team> TeamCreatedByNavigations { get; set; } = new List<Team>();

    public virtual ICollection<Team> TeamEditedByNavigations { get; set; } = new List<Team>();

    public virtual TempUser? TempUser { get; set; }

    public virtual ICollection<TempUser> TempUsers { get; set; } = new List<TempUser>();

    public virtual ICollection<TemplateMaster> TemplateMasterCreatedByNavigations { get; set; } = new List<TemplateMaster>();

    public virtual ICollection<TemplateMaster> TemplateMasterUpdatedByNavigations { get; set; } = new List<TemplateMaster>();

    public virtual ICollection<TemplateTypeMaster> TemplateTypeMasterCreatedByNavigations { get; set; } = new List<TemplateTypeMaster>();

    public virtual ICollection<TemplateTypeMaster> TemplateTypeMasterUpdatedByNavigations { get; set; } = new List<TemplateTypeMaster>();

    public virtual ICollection<TrainingProgramMaster> TrainingProgramMasterCreatedByNavigations { get; set; } = new List<TrainingProgramMaster>();

    public virtual ICollection<TrainingProgramMaster> TrainingProgramMasterEditedByNavigations { get; set; } = new List<TrainingProgramMaster>();

    public virtual ICollection<UserAppraisalCycle> UserAppraisalCycleMappedByNavigations { get; set; } = new List<UserAppraisalCycle>();

    public virtual ICollection<UserAppraisalCycle> UserAppraisalCycleUsers { get; set; } = new List<UserAppraisalCycle>();

    public virtual ICollection<WfhBalance> WfhBalances { get; set; } = new List<WfhBalance>();

    public virtual ICollection<WfhTransaction> WfhTransactionEmps { get; set; } = new List<WfhTransaction>();

    public virtual ICollection<WfhTransaction> WfhTransactionStatusChangedByNavigations { get; set; } = new List<WfhTransaction>();

    public virtual ICollection<WorkforceSignOffComment> WorkforceSignOffComments { get; set; } = new List<WorkforceSignOffComment>();
}
