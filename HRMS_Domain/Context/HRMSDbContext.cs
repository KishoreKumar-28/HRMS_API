using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace HRMS_Domain.Context;

public partial class HRMSDbContext : DbContext
{
    public HRMSDbContext(DbContextOptions<HRMSDbContext> options)
        : base(options)
    {
    }

    public DbSet<PendingApprovalDto> PendingApprovals { get; set; }
    public virtual DbSet<AchievementType> AchievementTypes { get; set; }

    public virtual DbSet<AnnualAttributeMaster> AnnualAttributeMasters { get; set; }

    public virtual DbSet<AnnualAttributeQuestion> AnnualAttributeQuestions { get; set; }

    public virtual DbSet<AnnualAttributeResponse> AnnualAttributeResponses { get; set; }

    public virtual DbSet<AnnualReflectionAnswer> AnnualReflectionAnswers { get; set; }

    public virtual DbSet<AnnualReflectionQuestion> AnnualReflectionQuestions { get; set; }

    public virtual DbSet<AnnualReview> AnnualReviews { get; set; }

    public virtual DbSet<AnnualReviewNineBoxOutcome> AnnualReviewNineBoxOutcomes { get; set; }

    public virtual DbSet<AnnualTrainingNeed> AnnualTrainingNeeds { get; set; }

    public virtual DbSet<AppraisalCycleMaster> AppraisalCycleMasters { get; set; }

    public virtual DbSet<ApproveCheckList> ApproveCheckLists { get; set; }

    public virtual DbSet<AssignShift> AssignShifts { get; set; }

    public virtual DbSet<AttendanceDevice> AttendanceDevices { get; set; }

    public virtual DbSet<AttendanceLocation> AttendanceLocations { get; set; }

    public virtual DbSet<AttendancePolicy> AttendancePolicies { get; set; }

    public virtual DbSet<AttendancePunch> AttendancePunches { get; set; }

    public virtual DbSet<AttendanceRegularization> AttendanceRegularizations { get; set; }

    public virtual DbSet<AttendanceStatusMaster> AttendanceStatusMasters { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<AuthToken> AuthTokens { get; set; }

    public virtual DbSet<BiometricConnectionMaster> BiometricConnectionMasters { get; set; }

    public virtual DbSet<BiometricPunchTableConfig> BiometricPunchTableConfigs { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<BranchAddress> BranchAddresses { get; set; }

    public virtual DbSet<CandidateExperience> CandidateExperiences { get; set; }

    public virtual DbSet<CandidateOfferStatus> CandidateOfferStatuses { get; set; }

    public virtual DbSet<CandidateScreening> CandidateScreenings { get; set; }

    public virtual DbSet<CategoryMaster> CategoryMasters { get; set; }

    public virtual DbSet<CertificateReimbursement> CertificateReimbursements { get; set; }

    public virtual DbSet<CertificationCourse> CertificationCourses { get; set; }

    public virtual DbSet<CheckList> CheckLists { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<ClearanceType> ClearanceTypes { get; set; }

    public virtual DbSet<CompOffMaster> CompOffMasters { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<CompanyConfig> CompanyConfigs { get; set; }

    public virtual DbSet<ContactAddress> ContactAddresses { get; set; }

    public virtual DbSet<CoreSkill> CoreSkills { get; set; }

    public virtual DbSet<CostCenter> CostCenters { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<DailyAttendance> DailyAttendances { get; set; }

    public virtual DbSet<DataReimbursement> DataReimbursements { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Designation> Designations { get; set; }

    public virtual DbSet<DeviceTypeMaster> DeviceTypeMasters { get; set; }

    public virtual DbSet<DeviceUserMap> DeviceUserMaps { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<DocumentTypeMaster> DocumentTypeMasters { get; set; }

    public virtual DbSet<DrivingDatum> DrivingData { get; set; }

    public virtual DbSet<EmailConfiguration> EmailConfigurations { get; set; }

    public virtual DbSet<EmployeeAchievement> EmployeeAchievements { get; set; }

    public virtual DbSet<EmployeeAttendancePolicy> EmployeeAttendancePolicies { get; set; }

    public virtual DbSet<EmployeeBand> EmployeeBands { get; set; }

    public virtual DbSet<EmployeeBankInfo> EmployeeBankInfos { get; set; }

    public virtual DbSet<EmployeeFamily> EmployeeFamilies { get; set; }

    public virtual DbSet<EmployeeGrade> EmployeeGrades { get; set; }

    public virtual DbSet<EmployeeNoticePeriod> EmployeeNoticePeriods { get; set; }

    public virtual DbSet<EmployeeOffboard> EmployeeOffboards { get; set; }

    public virtual DbSet<EmployeeOffboardStateHistory> EmployeeOffboardStateHistories { get; set; }

    public virtual DbSet<EmployeeOffboardingChecklist> EmployeeOffboardingChecklists { get; set; }

    public virtual DbSet<EmployeeOffboardingClearance> EmployeeOffboardingClearances { get; set; }

    public virtual DbSet<EmployeeOtherCourse> EmployeeOtherCourses { get; set; }

    public virtual DbSet<EmployeePrefixMaster> EmployeePrefixMasters { get; set; }

    public virtual DbSet<EmployeeProbation> EmployeeProbations { get; set; }

    public virtual DbSet<EmployeeQualification> EmployeeQualifications { get; set; }

    public virtual DbSet<EmployeeReference> EmployeeReferences { get; set; }

    public virtual DbSet<EmployeeType> EmployeeTypes { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<EventAuditLog> EventAuditLogs { get; set; }

    public virtual DbSet<EventFeedback> EventFeedbacks { get; set; }

    public virtual DbSet<EventGreeting> EventGreetings { get; set; }

    public virtual DbSet<EventTemplate> EventTemplates { get; set; }

    public virtual DbSet<EventsOption> EventsOptions { get; set; }

    public virtual DbSet<ExitInterviewQuestion> ExitInterviewQuestions { get; set; }

    public virtual DbSet<ExitInterviewResponse> ExitInterviewResponses { get; set; }

    public virtual DbSet<GlobalAnnualMaster> GlobalAnnualMasters { get; set; }

    public virtual DbSet<GoalKra> GoalKras { get; set; }

    public virtual DbSet<GoalKraoverallComment> GoalKraoverallComments { get; set; }

    public virtual DbSet<GoalKrareview> GoalKrareviews { get; set; }

    public virtual DbSet<GoalKrareviewComment> GoalKrareviewComments { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<Hrallocation> Hrallocations { get; set; }

    public virtual DbSet<HrmsAppMetadatum> HrmsAppMetadata { get; set; }

    public virtual DbSet<IdCardTypeMaster> IdCardTypeMasters { get; set; }

    public virtual DbSet<IdentificationDetail> IdentificationDetails { get; set; }

    public virtual DbSet<IntervalsToken> IntervalsTokens { get; set; }

    public virtual DbSet<Interview> Interviews { get; set; }

    public virtual DbSet<InterviewMode> InterviewModes { get; set; }

    public virtual DbSet<KnowledgeBaseConfig> KnowledgeBaseConfigs { get; set; }

    public virtual DbSet<KnowledgeBaseDatum> KnowledgeBaseData { get; set; }

    public virtual DbSet<KnowledgeBaseMaster> KnowledgeBaseMasters { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LanguageDatum> LanguageData { get; set; }

    public virtual DbSet<LeaveEntitlement> LeaveEntitlements { get; set; }

    public virtual DbSet<LeavePolicy> LeavePolicies { get; set; }

    public virtual DbSet<LeaveTransaction> LeaveTransactions { get; set; }

    public virtual DbSet<LeaveType> LeaveTypes { get; set; }

    public virtual DbSet<LocalConveyance> LocalConveyances { get; set; }

    public virtual DbSet<MaritalDatum> MaritalData { get; set; }

    public virtual DbSet<MaritalStatusMaster> MaritalStatusMasters { get; set; }

    public virtual DbSet<MasterMetum> MasterMeta { get; set; }

    public virtual DbSet<MedicalDatum> MedicalData { get; set; }

    public virtual DbSet<Membership> Memberships { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<MenuTransaction> MenuTransactions { get; set; }

    public virtual DbSet<MobileBillReimbursement> MobileBillReimbursements { get; set; }

    public virtual DbSet<MrfPrefixMaster> MrfPrefixMasters { get; set; }

    public virtual DbSet<Mrfmaster> Mrfmasters { get; set; }

    public virtual DbSet<MrfstatusHistory> MrfstatusHistories { get; set; }

    public virtual DbSet<NineBoxMatrixMaster> NineBoxMatrixMasters { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationConfiguration> NotificationConfigurations { get; set; }

    public virtual DbSet<OffboardApproval> OffboardApprovals { get; set; }

    public virtual DbSet<OffboardExitReason> OffboardExitReasons { get; set; }

    public virtual DbSet<OffboardExitType> OffboardExitTypes { get; set; }

    public virtual DbSet<OffboardTask> OffboardTasks { get; set; }

    public virtual DbSet<OffboardingChecklistTemplate> OffboardingChecklistTemplates { get; set; }

    public virtual DbSet<PanelMember> PanelMembers { get; set; }

    public virtual DbSet<PassportDatum> PassportData { get; set; }

    public virtual DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    public virtual DbSet<PayrollDeduction> PayrollDeductions { get; set; }

    public virtual DbSet<PayrollEarning> PayrollEarnings { get; set; }

    public virtual DbSet<PayrollEmployee> PayrollEmployees { get; set; }

    public virtual DbSet<PayrollRun> PayrollRuns { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PermissionModule> PermissionModules { get; set; }

    public virtual DbSet<PersonalDatum> PersonalData { get; set; }

    public virtual DbSet<PostofferApproval> PostofferApprovals { get; set; }

    public virtual DbSet<PostofferEmployeeDocument> PostofferEmployeeDocuments { get; set; }

    public virtual DbSet<PreofferApproval> PreofferApprovals { get; set; }

    public virtual DbSet<PreofferCompanyDocument> PreofferCompanyDocuments { get; set; }

    public virtual DbSet<PreofferEmployeeDetail> PreofferEmployeeDetails { get; set; }

    public virtual DbSet<PreofferEmployeeDocument> PreofferEmployeeDocuments { get; set; }

    public virtual DbSet<PreofferTemplate> PreofferTemplates { get; set; }

    public virtual DbSet<PreviousEmployment> PreviousEmployments { get; set; }

    public virtual DbSet<PunchModeMaster> PunchModeMasters { get; set; }

    public virtual DbSet<PunchTypeMaster> PunchTypeMasters { get; set; }

    public virtual DbSet<QuarterMaster> QuarterMasters { get; set; }

    public virtual DbSet<QuarterlyGoal> QuarterlyGoals { get; set; }

    public virtual DbSet<QuarterlyReview> QuarterlyReviews { get; set; }

    public virtual DbSet<QuarterlyReviewOutcome> QuarterlyReviewOutcomes { get; set; }

    public virtual DbSet<QuarterlyReviewPotentialInput> QuarterlyReviewPotentialInputs { get; set; }

    public virtual DbSet<RatingDefinition> RatingDefinitions { get; set; }

    public virtual DbSet<RegularizationTypeMaster> RegularizationTypeMasters { get; set; }

    public virtual DbSet<RelocationAllowance> RelocationAllowances { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SalaryBreakUp> SalaryBreakUps { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<ShiftAllowance> ShiftAllowances { get; set; }

    public virtual DbSet<ShiftChangeRequest> ShiftChangeRequests { get; set; }

    public virtual DbSet<ShiftType> ShiftTypes { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<TempUser> TempUsers { get; set; }

    public virtual DbSet<TemplateMaster> TemplateMasters { get; set; }

    public virtual DbSet<TemplateTypeMaster> TemplateTypeMasters { get; set; }

    public virtual DbSet<TrainingProgramMaster> TrainingProgramMasters { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAppraisalCycle> UserAppraisalCycles { get; set; }

    public virtual DbSet<UserDevice> UserDevices { get; set; }

    public virtual DbSet<VwCaptureAttendance> VwCaptureAttendances { get; set; }

    public virtual DbSet<VwWhatsNew> VwWhatsNews { get; set; }

    public virtual DbSet<WfhBalance> WfhBalances { get; set; }

    public virtual DbSet<WfhPolicy> WfhPolicies { get; set; }

    public virtual DbSet<WfhTransaction> WfhTransactions { get; set; }

    public virtual DbSet<WorkforceSignOffComment> WorkforceSignOffComments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresExtension("pgcrypto")
            .HasPostgresExtension("uuid-ossp");

        modelBuilder.Entity<AchievementType>(entity =>
        {
            entity.HasKey(e => e.AchievementTypeId).HasName("AchievementTypes_pkey");

            entity.Property(e => e.AchievementTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TypeName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AchievementTypeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AchievementTypeEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<AnnualAttributeMaster>(entity =>
        {
            entity.HasKey(e => e.AttributeId).HasName("AnnualAttributeMaster_pkey");

            entity.ToTable("AnnualAttributeMaster");

            entity.HasIndex(e => new { e.CompanyId, e.AttributeName }, "uq_annualattribute_company_name").IsUnique();

            entity.Property(e => e.AttributeName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.AnnualAttributeMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_annualattribute_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualAttributeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_annualattribute_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualAttributeMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_annualattribute_editedby");
        });

        modelBuilder.Entity<AnnualAttributeQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("AnnualAttributeQuestion_pkey");

            entity.ToTable("AnnualAttributeQuestion");

            entity.HasIndex(e => new { e.AttributeId, e.QuestionText }, "uq_attributequestion_attribute_text").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Attribute).WithMany(p => p.AnnualAttributeQuestions)
                .HasForeignKey(d => d.AttributeId)
                .HasConstraintName("fk_attributequestion_attribute");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualAttributeQuestionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attributequestion_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualAttributeQuestionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_attributequestion_editedby");
        });

        modelBuilder.Entity<AnnualAttributeResponse>(entity =>
        {
            entity.HasKey(e => e.ResponseId).HasName("AnnualAttributeResponse_pkey");

            entity.ToTable("AnnualAttributeResponse");

            entity.HasIndex(e => new { e.AnnualReviewId, e.QuestionId }, "uq_attrresponse_review_question").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualAttributeResponses)
                .HasForeignKey(d => d.AnnualReviewId)
                .HasConstraintName("fk_attrresponse_review");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualAttributeResponseCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attrresponse_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualAttributeResponseEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_attrresponse_editedby");

            entity.HasOne(d => d.EmployeeRating).WithMany(p => p.AnnualAttributeResponseEmployeeRatings)
                .HasForeignKey(d => d.EmployeeRatingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attrres_emp_rating");

            entity.HasOne(d => d.ManagerRating).WithMany(p => p.AnnualAttributeResponseManagerRatings)
                .HasForeignKey(d => d.ManagerRatingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attrres_mgr_rating");

            entity.HasOne(d => d.Question).WithMany(p => p.AnnualAttributeResponses)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_attrresponse_question");
        });

        modelBuilder.Entity<AnnualReflectionAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("AnnualReflectionAnswer_pkey");

            entity.ToTable("AnnualReflectionAnswer");

            entity.HasIndex(e => new { e.AnnualReviewId, e.QuestionId }, "uq_reflectionanswer_review_question").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualReflectionAnswers)
                .HasForeignKey(d => d.AnnualReviewId)
                .HasConstraintName("fk_reflectionanswer_review");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualReflectionAnswerCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_reflectionanswer_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualReflectionAnswerEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reflectionanswer_editedby");

            entity.HasOne(d => d.Question).WithMany(p => p.AnnualReflectionAnswers)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_reflectionanswer_question");
        });

        modelBuilder.Entity<AnnualReflectionQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("AnnualReflectionQuestion_pkey");

            entity.ToTable("AnnualReflectionQuestion");

            entity.HasIndex(e => new { e.CompanyId, e.QuestionText }, "uq_reflectionquestion_company_text").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.AnnualReflectionQuestions)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_reflectionquestion_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualReflectionQuestionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_reflectionquestion_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualReflectionQuestionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reflectionquestion_editedby");
        });

        modelBuilder.Entity<AnnualReview>(entity =>
        {
            entity.HasKey(e => e.AnnualReviewId).HasName("AnnualReviews_pkey");

            entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.FinancialYear }, "uq_annualreview_employee_year")
                .IsUnique()
                .HasFilter("(\"IsActive\" = true)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FinancialYear).HasMaxLength(9);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.AnnualReviews)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualreview_company");

            entity.HasOne(d => d.Employee).WithMany(p => p.AnnualReviewEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualreview_employee");

            entity.HasOne(d => d.Manager).WithMany(p => p.AnnualReviewManagers)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("fk_annualreview_manager");

            entity.HasOne(d => d.QuarterlyReview).WithMany(p => p.AnnualReviews)
                .HasForeignKey(d => d.QuarterlyReviewId)
                .HasConstraintName("fk_annualreview_quarterlyreview");

            entity.HasOne(d => d.Status).WithMany(p => p.AnnualReviews)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualreview_status");
        });

        modelBuilder.Entity<AnnualReviewNineBoxOutcome>(entity =>
        {
            entity.HasKey(e => e.AnnualNineBoxOutcomeId).HasName("AnnualReviewNineBoxOutcome_pkey");

            entity.ToTable("AnnualReviewNineBoxOutcome");

            entity.HasIndex(e => e.AnnualReviewId, "idx_annualninebox_review");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualReviewNineBoxOutcomes)
                .HasForeignKey(d => d.AnnualReviewId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_annualreview");

            entity.HasOne(d => d.Employee).WithMany(p => p.AnnualReviewNineBoxOutcomeEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_employee");

            entity.HasOne(d => d.Manager).WithMany(p => p.AnnualReviewNineBoxOutcomeManagers)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_manager");

            entity.HasOne(d => d.NineBox).WithMany(p => p.AnnualReviewNineBoxOutcomes)
                .HasForeignKey(d => d.NineBoxId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_ninebox");
        });

        modelBuilder.Entity<AnnualTrainingNeed>(entity =>
        {
            entity.HasKey(e => e.TrainingNeedId).HasName("AnnualTrainingNeeds_pkey");

            entity.HasIndex(e => new { e.AnnualReviewId, e.TrainingProgramId }, "uq_trainingneeds_review_program").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualTrainingNeeds)
                .HasForeignKey(d => d.AnnualReviewId)
                .HasConstraintName("fk_trainingneeds_review");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualTrainingNeedCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trainingneeds_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualTrainingNeedEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_trainingneeds_editedby");

            entity.HasOne(d => d.EntryByUser).WithMany(p => p.AnnualTrainingNeedEntryByUsers)
                .HasForeignKey(d => d.EntryByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trainingneeds_entryby");

            entity.HasOne(d => d.TrainingProgram).WithMany(p => p.AnnualTrainingNeeds)
                .HasForeignKey(d => d.TrainingProgramId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trainingneeds_program");
        });

        modelBuilder.Entity<AnnualAttributeMaster>(entity =>
        {
            entity.HasKey(e => e.AttributeId).HasName("AnnualAttributeMaster_pkey");

            entity.ToTable("AnnualAttributeMaster");

            entity.HasIndex(e => new { e.CompanyId, e.AttributeName }, "uq_annualattribute_company_name").IsUnique();

            entity.Property(e => e.AttributeName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.AnnualAttributeMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_annualattribute_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualAttributeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_annualattribute_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualAttributeMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_annualattribute_editedby");
        });

        modelBuilder.Entity<AnnualAttributeQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("AnnualAttributeQuestion_pkey");

            entity.ToTable("AnnualAttributeQuestion");

            entity.HasIndex(e => new { e.AttributeId, e.QuestionText }, "uq_attributequestion_attribute_text").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Attribute).WithMany(p => p.AnnualAttributeQuestions)
                .HasForeignKey(d => d.AttributeId)
                .HasConstraintName("fk_attributequestion_attribute");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualAttributeQuestionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attributequestion_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualAttributeQuestionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_attributequestion_editedby");
        });

        modelBuilder.Entity<AnnualAttributeResponse>(entity =>
        {
            entity.HasKey(e => e.ResponseId).HasName("AnnualAttributeResponse_pkey");

            entity.ToTable("AnnualAttributeResponse");

            entity.HasIndex(e => new { e.AnnualReviewId, e.QuestionId }, "uq_attrresponse_review_question").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualAttributeResponses)
                .HasForeignKey(d => d.AnnualReviewId)
                .HasConstraintName("fk_attrresponse_review");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualAttributeResponseCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attrresponse_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualAttributeResponseEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_attrresponse_editedby");

            entity.HasOne(d => d.EmployeeRating).WithMany(p => p.AnnualAttributeResponseEmployeeRatings)
                .HasForeignKey(d => d.EmployeeRatingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attrres_emp_rating");

            entity.HasOne(d => d.ManagerRating).WithMany(p => p.AnnualAttributeResponseManagerRatings)
                .HasForeignKey(d => d.ManagerRatingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_attrres_mgr_rating");

            entity.HasOne(d => d.Question).WithMany(p => p.AnnualAttributeResponses)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_attrresponse_question");
        });

        modelBuilder.Entity<AnnualReflectionAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("AnnualReflectionAnswer_pkey");

            entity.ToTable("AnnualReflectionAnswer");

            entity.HasIndex(e => new { e.AnnualReviewId, e.QuestionId }, "uq_reflectionanswer_review_question").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualReflectionAnswers)
                .HasForeignKey(d => d.AnnualReviewId)
                .HasConstraintName("fk_reflectionanswer_review");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualReflectionAnswerCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_reflectionanswer_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualReflectionAnswerEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reflectionanswer_editedby");

            entity.HasOne(d => d.Question).WithMany(p => p.AnnualReflectionAnswers)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_reflectionanswer_question");
        });

        modelBuilder.Entity<AnnualReflectionQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("AnnualReflectionQuestion_pkey");

            entity.ToTable("AnnualReflectionQuestion");

            entity.HasIndex(e => new { e.CompanyId, e.QuestionText }, "uq_reflectionquestion_company_text").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.AnnualReflectionQuestions)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_reflectionquestion_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualReflectionQuestionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_reflectionquestion_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualReflectionQuestionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reflectionquestion_editedby");
        });

        modelBuilder.Entity<AnnualReview>(entity =>
        {
            entity.HasKey(e => e.AnnualReviewId).HasName("AnnualReviews_pkey");

            entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.FinancialYear }, "uq_annualreview_employee_year")
                .IsUnique()
                .HasFilter("(\"IsActive\" = true)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FinancialYear).HasMaxLength(9);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.AnnualReviews)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualreview_company");

            entity.HasOne(d => d.Employee).WithMany(p => p.AnnualReviewEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualreview_employee");

            entity.HasOne(d => d.Manager).WithMany(p => p.AnnualReviewManagers)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("fk_annualreview_manager");

            entity.HasOne(d => d.QuarterlyReview).WithMany(p => p.AnnualReviews)
                .HasForeignKey(d => d.QuarterlyReviewId)
                .HasConstraintName("fk_annualreview_quarterlyreview");

            entity.HasOne(d => d.Status).WithMany(p => p.AnnualReviews)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualreview_status");
        });

        modelBuilder.Entity<AnnualReviewNineBoxOutcome>(entity =>
        {
            entity.HasKey(e => e.AnnualNineBoxOutcomeId).HasName("AnnualReviewNineBoxOutcome_pkey");

            entity.ToTable("AnnualReviewNineBoxOutcome");

            entity.HasIndex(e => e.AnnualReviewId, "idx_annualninebox_review");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualReviewNineBoxOutcomes)
                .HasForeignKey(d => d.AnnualReviewId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_annualreview");

            entity.HasOne(d => d.Employee).WithMany(p => p.AnnualReviewNineBoxOutcomeEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_employee");

            entity.HasOne(d => d.Manager).WithMany(p => p.AnnualReviewNineBoxOutcomeManagers)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_manager");

            entity.HasOne(d => d.NineBox).WithMany(p => p.AnnualReviewNineBoxOutcomes)
                .HasForeignKey(d => d.NineBoxId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annualninebox_ninebox");
        });

        modelBuilder.Entity<AnnualTrainingNeed>(entity =>
        {
            entity.HasKey(e => e.TrainingNeedId).HasName("AnnualTrainingNeeds_pkey");

            entity.HasIndex(e => new { e.AnnualReviewId, e.TrainingProgramId }, "uq_trainingneeds_review_program").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AnnualReview).WithMany(p => p.AnnualTrainingNeeds)
                .HasForeignKey(d => d.AnnualReviewId)
                .HasConstraintName("fk_trainingneeds_review");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AnnualTrainingNeedCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trainingneeds_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AnnualTrainingNeedEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_trainingneeds_editedby");

            entity.HasOne(d => d.EntryByUser).WithMany(p => p.AnnualTrainingNeedEntryByUsers)
                .HasForeignKey(d => d.EntryByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trainingneeds_entryby");

            entity.HasOne(d => d.TrainingProgram).WithMany(p => p.AnnualTrainingNeeds)
                .HasForeignKey(d => d.TrainingProgramId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trainingneeds_program");
        });

        modelBuilder.Entity<AppraisalCycleMaster>(entity =>
        {
            entity.HasKey(e => e.CycleId).HasName("AppraisalCycleMaster_pkey");

            entity.ToTable("AppraisalCycleMaster");

            entity.Property(e => e.CycleId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CycleName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.AppraisalCycleMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_appraisalcycle_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AppraisalCycleMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_appraisalcycle_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AppraisalCycleMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_appraisalcycle_editedby");
        });

        modelBuilder.Entity<ApproveCheckList>(entity =>
        {
            entity.HasKey(e => e.ApproveCheckListId).HasName("ApproveCheckList_pkey");

            entity.ToTable("ApproveCheckList");

            entity.HasIndex(e => e.CheckListId, "fki_fk_approvechecklist_checklist");

            entity.Property(e => e.ApproveCheckListId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CheckList).WithMany(p => p.ApproveCheckLists)
                .HasForeignKey(d => d.CheckListId)
                .HasConstraintName("fk_approvechecklist_checklist");

            entity.HasOne(d => d.Company).WithMany(p => p.ApproveCheckLists)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_approvechecklist_company");
        });

        modelBuilder.Entity<AssignShift>(entity =>
        {
            entity.HasKey(e => e.AssignShiftId).HasName("AssignShift_pkey");

            entity.ToTable("AssignShift");

            entity.Property(e => e.AssignShiftId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.AssignShifts)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignshift_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.AssignShifts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignshift_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AssignShiftCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignshift_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AssignShiftEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_assignshift_editedby");

            entity.HasOne(d => d.Shift).WithMany(p => p.AssignShifts)
                .HasForeignKey(d => d.ShiftId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignshift_shift");

            entity.HasOne(d => d.User).WithMany(p => p.AssignShiftUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignshift_user");
        });

        modelBuilder.Entity<AttendanceDevice>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("AttendanceDevices_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.DeviceType).WithMany(p => p.AttendanceDevices)
                .HasForeignKey(d => d.DeviceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_AttDev_DeviceType");
        });

        modelBuilder.Entity<AttendanceLocation>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("AttendanceLocations_pkey");

            entity.HasIndex(e => e.CreatedBy, "IX_AttendanceLocations_CreatedBy");

            entity.HasIndex(e => e.EditedBy, "IX_AttendanceLocations_EditedBy");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsGeoFencingEnabled).HasDefaultValue(false);
            entity.Property(e => e.Latitude).HasPrecision(9, 6);
            entity.Property(e => e.LocationName).HasMaxLength(100);
            entity.Property(e => e.Longitude).HasPrecision(9, 6);
            entity.Property(e => e.RadiusMeters).HasDefaultValue(200);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AttendanceLocationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AttendanceLocationEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<AttendancePolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("AttendancePolicies_pkey");

            entity.HasIndex(e => new { e.CompanyId, e.BranchId, e.IsLocationRestricted }, "IX_AttendancePolicies_IsLocationRestricted");

            entity.Property(e => e.BreakTime)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("1.00");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EarlyGoingAllowedMinutes).HasDefaultValue((short)30);
            entity.Property(e => e.GracePeriodMinutes).HasDefaultValue((short)15);
            entity.Property(e => e.HalfDayThresholdHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("4.00");
            entity.Property(e => e.HolidayOvertimeMultiplier)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("2.50");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsAutoPresent).HasDefaultValue(false);
            entity.Property(e => e.IsBreakDeductible).HasDefaultValue(true);
            entity.Property(e => e.IsLocationRestricted).HasDefaultValue(true);
            entity.Property(e => e.MaxLateAllowedMinutes).HasDefaultValue((short)60);
            entity.Property(e => e.MaxOvertimeHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("4.00");
            entity.Property(e => e.MaxWorkingHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("12.00");
            entity.Property(e => e.MinWorkingHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("6.00");
            entity.Property(e => e.OvertimeMultiplier)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("1.50");
            entity.Property(e => e.OvertimeStartsAfter)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("8.00");
            entity.Property(e => e.PolicyName).HasMaxLength(100);
            entity.Property(e => e.StandardWorkingHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("8.00");
            entity.Property(e => e.WeekendOvertimeMultiplier)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("2.00");

            entity.HasOne(d => d.Branch).WithMany(p => p.AttendancePolicies)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_AttendancePolicy_Branch");

            entity.HasOne(d => d.Company).WithMany(p => p.AttendancePolicies)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendancePolicy_Company");
        });

        modelBuilder.Entity<AttendancePunch>(entity =>
        {
            entity.HasKey(e => e.PunchId).HasName("AttendancePunches_pkey");

            entity.HasIndex(e => e.CreatedBy, "IX_AttendancePunches_CreatedBy");

            entity.HasIndex(e => e.PunchDate, "IX_Punches_Date");

            entity.HasIndex(e => new { e.UserId, e.PunchDate }, "IX_Punches_User_Date");

            entity.HasIndex(e => new { e.UserId, e.PunchDateTime }, "UX_Punches_User_Instant").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CreatedBy).HasDefaultValue(0);
            entity.Property(e => e.Ipaddress).HasColumnName("IPAddress");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsProcessed).HasDefaultValue(false);
            entity.Property(e => e.Latitude).HasPrecision(9, 6);
            entity.Property(e => e.Longitude).HasPrecision(9, 6);
            entity.Property(e => e.PunchDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AttendancePunchCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Device).WithMany(p => p.AttendancePunches)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Punch_Device");

            entity.HasOne(d => d.Location).WithMany(p => p.AttendancePunches)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Punch_Location");

            entity.HasOne(d => d.PunchMode).WithMany(p => p.AttendancePunches)
                .HasForeignKey(d => d.PunchModeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Punch_Mode");

            entity.HasOne(d => d.PunchType).WithMany(p => p.AttendancePunches)
                .HasForeignKey(d => d.PunchTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Punch_Type");

            entity.HasOne(d => d.User).WithMany(p => p.AttendancePunchUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Punch_User");
        });

        modelBuilder.Entity<AttendanceRegularization>(entity =>
        {
            entity.HasKey(e => e.RegularizationId).HasName("AttendanceRegularization_pkey");

            entity.ToTable("AttendanceRegularization");

            entity.HasIndex(e => e.AttendanceId, "IX_Reg_Attendance");

            entity.HasIndex(e => e.ReviewerUserId, "IX_Reg_Reviewer");

            entity.HasIndex(e => e.UserId, "IX_Reg_User");

            entity.HasIndex(e => new { e.AttendanceId, e.CreatedAt }, "idx_attendance_reg_attid_createdat")
                .IsDescending(false, true)
                .HasFilter("(\"IsActive\" = true)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Attendance).WithMany(p => p.AttendanceRegularizations)
                .HasForeignKey(d => d.AttendanceId)
                .HasConstraintName("FK_Reg_Attendance");

            entity.HasOne(d => d.RegularizationType).WithMany(p => p.AttendanceRegularizations)
                .HasForeignKey(d => d.RegularizationTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Reg_Type");

            entity.HasOne(d => d.ReviewerUser).WithMany(p => p.AttendanceRegularizationReviewerUsers)
                .HasForeignKey(d => d.ReviewerUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Reg_Reviewer");

            entity.HasOne(d => d.Status).WithMany(p => p.AttendanceRegularizations)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Reg_Status");

            entity.HasOne(d => d.User).WithMany(p => p.AttendanceRegularizationUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Reg_User");
        });

        modelBuilder.Entity<AttendanceStatusMaster>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("AttendanceStatusMaster_pkey");

            entity.ToTable("AttendanceStatusMaster");

            entity.HasIndex(e => e.StatusCode, "AttendanceStatusMaster_StatusCode_key").IsUnique();

            entity.HasIndex(e => e.CreatedBy, "IX_AttendanceStatusMaster_CreatedBy");

            entity.HasIndex(e => e.EditedBy, "IX_AttendanceStatusMaster_EditedBy");

            entity.HasIndex(e => e.ShortCode, "uq_attendance_status_shortcode").IsUnique();

            entity.Property(e => e.CountsAsPaid).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsAbsent).HasDefaultValue(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsHalfDayApplicable).HasDefaultValue(false);
            entity.Property(e => e.IsHoliday).HasDefaultValue(false);
            entity.Property(e => e.IsLeave).HasDefaultValue(false);
            entity.Property(e => e.IsLossOfPay).HasDefaultValue(false);
            entity.Property(e => e.IsPresent).HasDefaultValue(false);
            entity.Property(e => e.IsWeekOff).HasDefaultValue(false);
            entity.Property(e => e.IsWfh)
                .HasDefaultValue(false)
                .HasColumnName("IsWFH");
            entity.Property(e => e.ShortCode).HasMaxLength(10);
            entity.Property(e => e.StatusCode).HasMaxLength(30);
            entity.Property(e => e.StatusName).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AttendanceStatusMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AttendanceStatusMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("AuditLog_pkey");

            entity.ToTable("AuditLog");

            entity.Property(e => e.AuditId).UseIdentityAlwaysColumn();
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<AuthToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AuthToken_pkey");

            entity.ToTable("AuthToken");

            entity.HasIndex(e => e.UserId, "idx_authtoken_user");

            entity.HasIndex(e => new { e.UserId, e.TokenHash }, "uq_authtoken_user_token").IsUnique();

            entity.Property(e => e.IssuedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.TempUser).WithMany(p => p.AuthTokens)
                .HasForeignKey(d => d.TempUserId)
                .HasConstraintName("fk_authtokens_tempuser");

            entity.HasOne(d => d.User).WithMany(p => p.AuthTokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_authtoken_user");
        });

        modelBuilder.Entity<BiometricConnectionMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BiometricConnectionMaster_pkey");

            entity.ToTable("BiometricConnectionMaster");

            entity.HasIndex(e => new { e.CompanyId, e.BranchId, e.DeviceTypeId }, "UQ_BioConn_CompanyBranchDeviceType").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BiometricPunchTableConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BiometricPunchTableConfig_pkey");

            entity.ToTable("BiometricPunchTableConfig");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.BiometricConnection).WithMany(p => p.BiometricPunchTableConfigs)
                .HasForeignKey(d => d.BiometricConnectionId)
                .HasConstraintName("BiometricPunchTableConfig_BiometricConnectionId_fkey");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.BranchId).HasName("Branch_pkey");

            entity.ToTable("Branch");

            entity.HasIndex(e => e.CompanyId, "idx_branch_company");

            entity.Property(e => e.BranchId).UseIdentityAlwaysColumn();
            entity.Property(e => e.BranchName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Branches)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_branch_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.BranchCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branch_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.BranchEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branch_editedby");
        });

        modelBuilder.Entity<BranchAddress>(entity =>
        {
            entity.HasKey(e => e.BranchAddressId).HasName("BranchAddress_pkey");

            entity.ToTable("BranchAddress");

            entity.HasIndex(e => e.BranchId, "idx_branchaddress_branch");

            entity.HasIndex(e => e.CityId, "idx_branchaddress_city");

            entity.HasIndex(e => e.CompanyId, "idx_branchaddress_company");

            entity.HasIndex(e => e.CountryId, "idx_branchaddress_country");

            entity.HasIndex(e => e.StateId, "idx_branchaddress_state");

            entity.Property(e => e.BranchAddressId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("fk_branchaddress_branch");

            entity.HasOne(d => d.City).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_city");

            entity.HasOne(d => d.Company).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_branchaddress_company");

            entity.HasOne(d => d.Country).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_country");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.BranchAddressCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.BranchAddressEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_editedby");

            entity.HasOne(d => d.State).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_state");
        });

        modelBuilder.Entity<CandidateExperience>(entity =>
        {
            entity.HasKey(e => e.ExperienceId).HasName("CandidateExperience_pkey");

            entity.ToTable("CandidateExperience");

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.ContactInfo).HasMaxLength(150);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Experience).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JobTitle).HasMaxLength(200);

            entity.HasOne(d => d.Candidate).WithMany(p => p.CandidateExperiences)
                .HasForeignKey(d => d.CandidateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_candidate");
        });

        modelBuilder.Entity<CandidateOfferStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("CandidateOfferStatus_pkey");

            entity.ToTable("CandidateOfferStatus");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.CandidateOfferStatuses)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_branch");

            entity.HasOne(d => d.Candidate).WithMany(p => p.CandidateOfferStatuses)
                .HasForeignKey(d => d.CandidateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_candidate");

            entity.HasOne(d => d.Company).WithMany(p => p.CandidateOfferStatuses)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_company");
        });

        modelBuilder.Entity<CandidateScreening>(entity =>
        {
            entity.HasKey(e => e.CandidateId).HasName("CandidateScreening_pkey");

            entity.ToTable("CandidateScreening");

            entity.HasIndex(e => e.CityId, "fki_fk_candidate_city");

            entity.HasIndex(e => e.CountryId, "fki_fk_candidate_country");

            entity.HasIndex(e => e.StateId, "fki_fk_candidate_state");

            entity.Property(e => e.CandidateId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AddressLine1).HasMaxLength(300);
            entity.Property(e => e.AddressLine2).HasMaxLength(300);
            entity.Property(e => e.AddressLine3).HasMaxLength(300);
            entity.Property(e => e.AlternateContactNumber).HasMaxLength(20);
            entity.Property(e => e.CandidateName).HasMaxLength(200);
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CurrentCtc)
                .HasMaxLength(50)
                .HasColumnName("CurrentCTC");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.Domicile).HasMaxLength(50);
            entity.Property(e => e.EmailId).HasMaxLength(200);
            entity.Property(e => e.EmergencyContactNumber).HasMaxLength(20);
            entity.Property(e => e.EmergencyContactPersonName).HasMaxLength(100);
            entity.Property(e => e.EmployeeSource).HasMaxLength(100);
            entity.Property(e => e.ExpectedCtc)
                .HasMaxLength(50)
                .HasColumnName("ExpectedCTC");
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.HighestQualification).HasMaxLength(200);
            entity.Property(e => e.Hrremark).HasColumnName("HRRemark");
            entity.Property(e => e.Institution).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsAddCandidate).HasDefaultValue(false);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.Mrfid).HasColumnName("MRFId");
            entity.Property(e => e.Nationality).HasMaxLength(50);
            entity.Property(e => e.NoticePeriod).HasMaxLength(50);
            entity.Property(e => e.Percentage).HasPrecision(5, 2);
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(20);
            entity.Property(e => e.ResumeName).HasMaxLength(255);
            entity.Property(e => e.ResumeUrl).HasMaxLength(500);
            entity.Property(e => e.Specialization).HasMaxLength(200);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CandidateScreeningApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("fk_candidate_approvedby");

            entity.HasOne(d => d.Branch).WithMany(p => p.CandidateScreenings)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_candidate_branch");

            entity.HasOne(d => d.City).WithMany(p => p.CandidateScreenings)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("fk_candidate_city");

            entity.HasOne(d => d.Company).WithMany(p => p.CandidateScreenings)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_candidatescreening_company");

            entity.HasOne(d => d.Country).WithMany(p => p.CandidateScreenings)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("fk_candidate_country");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CandidateScreeningCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_createdby");

            entity.HasOne(d => d.Department).WithMany(p => p.CandidateScreenings)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("fk_candidate_department");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CandidateScreeningEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_editedby");

            entity.HasOne(d => d.Mrf).WithMany(p => p.CandidateScreenings)
                .HasForeignKey(d => d.Mrfid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mrf");

            entity.HasOne(d => d.OverallStatus).WithMany(p => p.CandidateScreeningOverallStatuses)
                .HasForeignKey(d => d.OverallStatusId)
                .HasConstraintName("fk_candidate_overstatus");

            entity.HasOne(d => d.ReferralEmployee).WithMany(p => p.CandidateScreeningReferralEmployees)
                .HasForeignKey(d => d.ReferralEmployeeId)
                .HasConstraintName("fk_referral");

            entity.HasOne(d => d.State).WithMany(p => p.CandidateScreenings)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("fk_candidate_state");

            entity.HasOne(d => d.Status).WithMany(p => p.CandidateScreeningStatuses)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("fk_candidate_status");
        });

        modelBuilder.Entity<CategoryMaster>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("CategoryMaster_pkey");

            entity.ToTable("CategoryMaster");

            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CategoryMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_created_by");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.CategoryMasterUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_updated_by");
        });

        modelBuilder.Entity<CertificateReimbursement>(entity =>
        {
            entity.HasKey(e => e.CertificateReimbursementId).HasName("CertificateReimbursement_pkey");

            entity.ToTable("CertificateReimbursement");

            entity.Property(e => e.CertificateReimbursementId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.CertificateName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DocumentUrl).HasMaxLength(500);
            entity.Property(e => e.HrmanagerApprovedAt).HasColumnName("HRManagerApprovedAt");
            entity.Property(e => e.HrmanagerApprovedBy).HasColumnName("HRManagerApprovedBy");
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

            entity.HasOne(d => d.Branch).WithMany(p => p.CertificateReimbursements)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.CertificateReimbursements)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CertificateReimbursementCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CertificateReimbursementEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_reimbursement_editedby");

            entity.HasOne(d => d.FinanceApprovedByNavigation).WithMany(p => p.CertificateReimbursementFinanceApprovedByNavigations)
                .HasForeignKey(d => d.FinanceApprovedBy)
                .HasConstraintName("fk_finance_approvedby");

            entity.HasOne(d => d.FinanceStatus).WithMany(p => p.CertificateReimbursementFinanceStatuses)
                .HasForeignKey(d => d.FinanceStatusId)
                .HasConstraintName("fk_reimbursement_financestatusid");

            entity.HasOne(d => d.HrmanagerApprovedByNavigation).WithMany(p => p.CertificateReimbursementHrmanagerApprovedByNavigations)
                .HasForeignKey(d => d.HrmanagerApprovedBy)
                .HasConstraintName("fk_hr_manager_approvedby");

            entity.HasOne(d => d.ReportingHeadApprovedByNavigation).WithMany(p => p.CertificateReimbursementReportingHeadApprovedByNavigations)
                .HasForeignKey(d => d.ReportingHeadApprovedBy)
                .HasConstraintName("fk_reporting_head_approvedby");

            entity.HasOne(d => d.Status).WithMany(p => p.CertificateReimbursementStatuses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_statusid");

            entity.HasOne(d => d.User).WithMany(p => p.CertificateReimbursementUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_user");
        });

        modelBuilder.Entity<CertificationCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("CertificationCourse_pkey");

            entity.ToTable("CertificationCourse");

            entity.HasIndex(e => e.StatusId, "idx_cfc_status");

            entity.HasIndex(e => e.UserId, "idx_cfc_user");

            entity.Property(e => e.CourseId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CertificationCourseName).HasMaxLength(200);
            entity.Property(e => e.CourseAppraisal).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Institute).HasMaxLength(50);
            entity.Property(e => e.InstituteName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ValidUpto).HasMaxLength(10);
            entity.Property(e => e.YearOfPassing).HasMaxLength(10);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CertificationCourseCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_cfc_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CertificationCourseEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_cfc_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.CertificationCourses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_cfc_status");

            entity.HasOne(d => d.User).WithMany(p => p.CertificationCourseUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_cfc_user");
        });

        modelBuilder.Entity<CheckList>(entity =>
        {
            entity.HasKey(e => e.CheckListId).HasName("CheckList_pkey");

            entity.ToTable("CheckList");

            entity.Property(e => e.CheckListId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CheckListName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("City_pkey");

            entity.ToTable("City");

            entity.Property(e => e.CityId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CityName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CityCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CityEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");

            entity.HasOne(d => d.State).WithMany(p => p.Cities)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("fk_city_state");
        });

        modelBuilder.Entity<ClearanceType>(entity =>
        {
            entity.HasKey(e => e.ClearanceTypeId).HasName("ClearanceType_pkey");

            entity.ToTable("ClearanceType");

            entity.Property(e => e.ClearanceTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.ClearanceName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<CompOffMaster>(entity =>
        {
            entity.HasKey(e => e.CompOffId).HasName("CompOffMaster_pkey");

            entity.ToTable("CompOffMaster");

            entity.HasIndex(e => e.IsActive, "idx_compoff_isactive");

            entity.HasIndex(e => e.StatusId, "idx_compoff_statusid");

            entity.HasIndex(e => e.UserId, "idx_compoff_userid");

            entity.HasIndex(e => e.WorkDate, "idx_compoff_workdate");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RequiredHours).HasPrecision(5, 2);
            entity.Property(e => e.WorkedHours).HasPrecision(5, 2);

            entity.HasOne(d => d.Branch).WithMany(p => p.CompOffMasters)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("fk_compoff_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.CompOffMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_compoff_company");

            entity.HasOne(d => d.Status).WithMany(p => p.CompOffMasters)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_compoff_status");

            entity.HasOne(d => d.User).WithMany(p => p.CompOffMasters)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_compoff_user");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("Company_pkey");

            entity.ToTable("Company");

            entity.Property(e => e.CompanyId).HasDefaultValueSql("uuid_generate_v4()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CompanyCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_company_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CompanyEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_company_editedby");
        });

        modelBuilder.Entity<CompanyConfig>(entity =>
        {
            entity.HasKey(e => e.CompanyId);

            entity.ToTable("CompanyConfig");

            entity.Property(e => e.CompanyId).ValueGeneratedNever();
            entity.Property(e => e.AttendanceSource).HasDefaultValue((short)3);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PrimaryColor).HasMaxLength(20);
            entity.Property(e => e.SecondaryColor).HasMaxLength(20);
        });

        modelBuilder.Entity<ContactAddress>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("ContactAddress_pkey");

            entity.ToTable("ContactAddress");

            entity.Property(e => e.AddressId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.CityOthers).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MobileNo).HasMaxLength(15);
            entity.Property(e => e.PermanentAddress).HasMaxLength(200);
            entity.Property(e => e.PermanentCityOthers).HasMaxLength(100);
            entity.Property(e => e.PermanentPinCode).HasMaxLength(10);
            entity.Property(e => e.PinCode).HasMaxLength(10);

            entity.HasOne(d => d.City).WithMany(p => p.ContactAddressCities)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("fk_contactaddress_city");

            entity.HasOne(d => d.Country).WithMany(p => p.ContactAddressCountries)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("fk_contactaddress_country");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ContactAddressCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_contactaddress_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.ContactAddressEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_contactaddress_editedby");

            entity.HasOne(d => d.PermanentCity).WithMany(p => p.ContactAddressPermanentCities)
                .HasForeignKey(d => d.PermanentCityId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_contactaddress_permanentcity");

            entity.HasOne(d => d.PermanentCountry).WithMany(p => p.ContactAddressPermanentCountries)
                .HasForeignKey(d => d.PermanentCountryId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_contactaddress_permanentcountry");

            entity.HasOne(d => d.PermanentState).WithMany(p => p.ContactAddressPermanentStates)
                .HasForeignKey(d => d.PermanentStateId)
                .HasConstraintName("fk_contactaddress_permanentstate");

            entity.HasOne(d => d.State).WithMany(p => p.ContactAddressStates)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("fk_contactaddress_state");

            entity.HasOne(d => d.Status).WithMany(p => p.ContactAddresses)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("fk_status");

            entity.HasOne(d => d.User).WithMany(p => p.ContactAddressUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_contactaddress_user");
        });

        modelBuilder.Entity<CoreSkill>(entity =>
        {
            entity.HasKey(e => e.SkillId).HasName("CoreSkills_pkey");

            entity.Property(e => e.SkillId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.SkillName).HasMaxLength(150);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CoreSkillCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_core_skills_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CoreSkillEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_core_skills_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.CoreSkills)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_core_skills_status");

            entity.HasOne(d => d.User).WithMany(p => p.CoreSkillUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_core_skills_user");
        });

        modelBuilder.Entity<CostCenter>(entity =>
        {
            entity.ToTable("CostCenter");

            entity.Property(e => e.CostCenterCode).HasMaxLength(15);
            entity.Property(e => e.CostCenterName).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.CostCenters)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CostCenter_Company");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("Country_pkey");

            entity.ToTable("Country");

            entity.Property(e => e.CountryId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CountryName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CountryCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CountryEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });
        modelBuilder.Entity<PendingApprovalDto>().HasNoKey();
        modelBuilder.Entity<DailyAttendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("DailyAttendance_pkey");

            entity.ToTable("DailyAttendance");

            entity.HasIndex(e => e.CreatedBy, "IX_DailyAttendance_CreatedBy");

            entity.HasIndex(e => new { e.UserId, e.AttendanceDate }, "UQ_User_Date").IsUnique();

            entity.HasIndex(e => e.FirstHalfStatusId, "idx_dailyattendance_firsthalf_status");

            entity.HasIndex(e => e.SecondHalfStatusId, "idx_dailyattendance_secondhalf_status");

            entity.Property(e => e.AttendanceStatusCode)
                .HasMaxLength(10)
                .HasDefaultValueSql("''::character varying");
            entity.Property(e => e.BreakHours).HasPrecision(5, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsAutoMarked).HasDefaultValue(false);
            entity.Property(e => e.IsFreezed).HasDefaultValue(false);
            entity.Property(e => e.IsManuallyOverridden).HasDefaultValue(false);
            entity.Property(e => e.ManualOverrideRemarks).HasMaxLength(500);
            entity.Property(e => e.TotalHours).HasPrecision(5, 2);
            entity.Property(e => e.WorkingHours).HasPrecision(5, 2);

            entity.HasOne(d => d.AttendanceStatus).WithMany(p => p.DailyAttendanceAttendanceStatuses)
                .HasForeignKey(d => d.AttendanceStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Daily_Status");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DailyAttendanceCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DailyAttendanceEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("FK_DailyAttendance_EditedBy_User");

            entity.HasOne(d => d.FirstHalfStatus).WithMany(p => p.DailyAttendanceFirstHalfStatuses)
                .HasForeignKey(d => d.FirstHalfStatusId)
                .HasConstraintName("fk_dailyattendance_firsthalf_status");

            entity.HasOne(d => d.SecondHalfStatus).WithMany(p => p.DailyAttendanceSecondHalfStatuses)
                .HasForeignKey(d => d.SecondHalfStatusId)
                .HasConstraintName("fk_dailyattendance_secondhalf_status");

            entity.HasOne(d => d.User).WithMany(p => p.DailyAttendanceUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Daily_User");
        });

        modelBuilder.Entity<DataReimbursement>(entity =>
        {
            entity.HasKey(e => e.DataReimbursementId).HasName("DataReimbursement_pkey");

            entity.ToTable("DataReimbursement");

            entity.Property(e => e.DataReimbursementId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.BillNo).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DocumentUrl).HasMaxLength(500);
            entity.Property(e => e.HrmanagerApprovedAt).HasColumnName("HRManagerApprovedAt");
            entity.Property(e => e.HrmanagerApprovedBy).HasColumnName("HRManagerApprovedBy");
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

            entity.HasOne(d => d.Branch).WithMany(p => p.DataReimbursements)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.DataReimbursements)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DataReimbursementCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DataReimbursementEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_reimbursement_editedby");

            entity.HasOne(d => d.FinanceApprovedByNavigation).WithMany(p => p.DataReimbursementFinanceApprovedByNavigations)
                .HasForeignKey(d => d.FinanceApprovedBy)
                .HasConstraintName("fk_finance_approvedby");

            entity.HasOne(d => d.FinanceStatus).WithMany(p => p.DataReimbursementFinanceStatuses)
                .HasForeignKey(d => d.FinanceStatusId)
                .HasConstraintName("fk_reimbursement_financestatusid");

            entity.HasOne(d => d.HrmanagerApprovedByNavigation).WithMany(p => p.DataReimbursementHrmanagerApprovedByNavigations)
                .HasForeignKey(d => d.HrmanagerApprovedBy)
                .HasConstraintName("fk_hr_manager_approvedby");

            entity.HasOne(d => d.ReportingHeadApprovedByNavigation).WithMany(p => p.DataReimbursementReportingHeadApprovedByNavigations)
                .HasForeignKey(d => d.ReportingHeadApprovedBy)
                .HasConstraintName("fk_reporting_head_approvedby");

            entity.HasOne(d => d.Status).WithMany(p => p.DataReimbursementStatuses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_statusid");

            entity.HasOne(d => d.User).WithMany(p => p.DataReimbursementUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_user");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("Department_pkey");

            entity.ToTable("Department");

            entity.Property(e => e.DepartmentId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DepartmentName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Departments)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_role_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DepartmentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DepartmentEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.HasKey(e => e.DesignationId).HasName("Designation_pkey");

            entity.ToTable("Designation");

            entity.Property(e => e.DesignationId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DesignationName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Designations)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_role_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DesignationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DesignationEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<DeviceTypeMaster>(entity =>
        {
            entity.HasKey(e => e.DeviceTypeId).HasName("DeviceTypeMaster_pkey");

            entity.ToTable("DeviceTypeMaster");

            entity.HasIndex(e => e.DeviceTypeCode, "DeviceTypeMaster_DeviceTypeCode_key").IsUnique();

            entity.HasIndex(e => e.CreatedBy, "IX_DeviceTypeMaster_CreatedBy");

            entity.HasIndex(e => e.EditedBy, "IX_DeviceTypeMaster_EditedBy");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceTypeCode).HasMaxLength(30);
            entity.Property(e => e.DeviceTypeName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DeviceTypeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DeviceTypeMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<DeviceUserMap>(entity =>
        {
            entity.HasKey(e => e.DeviceUserMapId).HasName("DeviceUserMap_pkey");

            entity.ToTable("DeviceUserMap");

            entity.HasIndex(e => new { e.DeviceId, e.DeviceUserCode }, "UQ_Device_UserCode").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceUserCode).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Device).WithMany(p => p.DeviceUserMaps)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("FK_DevMap_Device");

            entity.HasOne(d => d.User).WithMany(p => p.DeviceUserMaps)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_DevMap_User");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.HasKey(e => e.DocumentTypeId).HasName("DocumentType_pkey");

            entity.ToTable("DocumentType");

            entity.HasIndex(e => new { e.DocumentTypeMasterId, e.DocumentTypeName }, "uq_doctype_per_master").IsUnique();

            entity.Property(e => e.DocumentTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.DocumentTypeName).HasMaxLength(250);
            entity.Property(e => e.EditedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DocumentTypeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("DocumentType_CreatedBy_fkey");

            entity.HasOne(d => d.DocumentTypeMaster).WithMany(p => p.DocumentTypes)
                .HasForeignKey(d => d.DocumentTypeMasterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("DocumentType_DocumentTypeMasterId_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DocumentTypeEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("DocumentType_EditedBy_fkey");

            entity.HasOne(d => d.Reason).WithMany(p => p.DocumentTypes)
                .HasForeignKey(d => d.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("DocumentType_ReasonId_fkey");
        });

        modelBuilder.Entity<DocumentTypeMaster>(entity =>
        {
            entity.HasKey(e => e.DocumentTypeMasterId).HasName("DocumentTypeMaster_pkey");

            entity.ToTable("DocumentTypeMaster");

            entity.HasIndex(e => e.DocumentTypeMasterName, "uq_doctype_master_name").IsUnique();

            entity.Property(e => e.DocumentTypeMasterId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.DocumentTypeMasterName).HasMaxLength(250);
            entity.Property(e => e.EditedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DocumentTypeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("DocumentTypeMaster_CreatedBy_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DocumentTypeMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("DocumentTypeMaster_EditedBy_fkey");

            entity.HasOne(d => d.Reason).WithMany(p => p.DocumentTypeMasters)
                .HasForeignKey(d => d.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("DocumentTypeMaster_ReasonId_fkey");
        });

        modelBuilder.Entity<DrivingDatum>(entity =>
        {
            entity.HasKey(e => e.Dlid).HasName("DrivingData_pkey");

            entity.HasIndex(e => e.UserId, "idx_driving_user");

            entity.Property(e => e.Dlid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("DLId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LicenseNo).HasMaxLength(20);
            entity.Property(e => e.PlaceOfIssue).HasMaxLength(50);
            entity.Property(e => e.ValidMonth).HasMaxLength(50);
            entity.Property(e => e.ValidYear).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DrivingDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_drivingdata_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DrivingDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_drivingdata_editedby");

            entity.HasOne(d => d.User).WithMany(p => p.DrivingDatumUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_driving_user");
        });

        modelBuilder.Entity<EmailConfiguration>(entity =>
        {
            entity.HasKey(e => e.EmailConfigId).HasName("EmailConfiguration_pkey");

            entity.ToTable("EmailConfiguration");

            entity.HasIndex(e => new { e.CompanyId, e.BranchId }, "idx_emailconfig_company_branch");

            entity.HasIndex(e => new { e.ModuleName, e.SubModuleName }, "idx_emailconfig_modulename");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.FromAddress).HasMaxLength(255);
            entity.Property(e => e.FromName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModuleName).HasMaxLength(150);
            entity.Property(e => e.SubModuleName).HasMaxLength(150);
            entity.Property(e => e.Subject).HasMaxLength(255);

            entity.HasOne(d => d.Branch).WithMany(p => p.EmailConfigurations)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_emailconfig_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.EmailConfigurations)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_emailconfig_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmailConfigurationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_emailconfig_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmailConfigurationEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_emailconfig_editedby");
        });

        modelBuilder.Entity<EmployeeAchievement>(entity =>
        {
            entity.HasKey(e => e.AchievementId).HasName("EmployeeAchievements_pkey");

            entity.Property(e => e.AchievementId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Achievement).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.AchievementType).WithMany(p => p.EmployeeAchievements)
                .HasForeignKey(d => d.AchievementTypeId)
                .HasConstraintName("fk_employeeachievements_achievementtype");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeAchievementCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeachievements_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeAchievementEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_employeeachievements_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeAchievements)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeachievements_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeAchievementUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeachievements_user");
        });

        modelBuilder.Entity<EmployeeAttendancePolicy>(entity =>
        {
            entity.HasKey(e => e.MappingId).HasName("EmployeeAttendancePolicies_pkey");

            entity.HasIndex(e => new { e.UserId, e.EffectiveFrom }, "UX_EmployeeAttendancePolicies_UserId_EffectiveFrom_Active")
                .IsUnique()
                .HasFilter("(\"IsActive\" = true)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Policy).WithMany(p => p.EmployeeAttendancePolicies)
                .HasForeignKey(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPolicy_Policy");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeAttendancePolicies)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPolicy_User");
        });

        modelBuilder.Entity<EmployeeBand>(entity =>
        {
            entity.HasKey(e => e.BandId).HasName("EmployeeBand_pkey");

            entity.ToTable("EmployeeBand");

            entity.HasIndex(e => e.BandCode, "uq_employeebands_code").IsUnique();

            entity.Property(e => e.BandId).UseIdentityAlwaysColumn();
            entity.Property(e => e.BandCode).HasMaxLength(20);
            entity.Property(e => e.BandName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxSalary).HasPrecision(12, 2);
            entity.Property(e => e.MinSalary).HasPrecision(12, 2);

            entity.HasOne(d => d.Audit).WithMany(p => p.EmployeeBands)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employeebands_audit");

            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeBands)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_employeebands_companyid");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeBandCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employeebands_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeBandEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employeebands_editedby");
        });

        modelBuilder.Entity<EmployeeBankInfo>(entity =>
        {
            entity.HasKey(e => e.BankInfoId).HasName("EmployeeBankInfo_pkey");

            entity.ToTable("EmployeeBankInfo");

            entity.Property(e => e.BankInfoId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AccountName).HasMaxLength(100);
            entity.Property(e => e.AttachmentFilePath).HasMaxLength(250);
            entity.Property(e => e.AttachmentFilePathName).HasMaxLength(250);
            entity.Property(e => e.BankAccountName).HasMaxLength(100);
            entity.Property(e => e.BankAccountNo).HasMaxLength(30);
            entity.Property(e => e.BranchName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Ifsccode)
                .HasMaxLength(15)
                .HasColumnName("IFSCCode");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PaymentTransaction).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeBankInfoCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_created_by");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeBankInfoEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_edited_by");

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeBankInfos)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeBankInfoUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_user");
        });

        modelBuilder.Entity<EmployeeFamily>(entity =>
        {
            entity.HasKey(e => e.FamilyId).HasName("EmployeeFamily_pkey");

            entity.ToTable("EmployeeFamily");

            entity.Property(e => e.FamilyId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.GratuitySharePercentage).HasPrecision(5, 2);
            entity.Property(e => e.IncomePerAnnum).HasPrecision(18, 2);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MemberName).HasMaxLength(50);
            entity.Property(e => e.NomineeForGratuity).HasDefaultValue(false);
            entity.Property(e => e.NomineeForPf)
                .HasDefaultValue(false)
                .HasColumnName("NomineeForPF");
            entity.Property(e => e.Occupation).HasMaxLength(200);
            entity.Property(e => e.PfsharePercentage)
                .HasPrecision(5, 2)
                .HasColumnName("PFSharePercentage");
            entity.Property(e => e.Relationship).HasMaxLength(50);
            entity.Property(e => e.StatusId).HasDefaultValue(3);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeFamilyCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeefamily_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeFamilyEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_employeefamily_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeFamilies)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employeefamily_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeFamilyUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeefamily_user");
        });

        modelBuilder.Entity<EmployeeGrade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("EmployeeGrades_pkey");

            entity.HasIndex(e => e.GradeCode, "uq_employeegrades_code").IsUnique();

            entity.Property(e => e.GradeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.GradeCode).HasMaxLength(20);
            entity.Property(e => e.GradeName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Audit).WithMany(p => p.EmployeeGrades)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employeegrades_audit");

            entity.HasOne(d => d.Band).WithMany(p => p.EmployeeGrades)
                .HasForeignKey(d => d.BandId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employeegrades_band");

            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeGrades)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_employeegrades_companyid");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeGradeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employeegrades_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeGradeEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employeegrades_editedby");
        });

        modelBuilder.Entity<EmployeeNoticePeriod>(entity =>
        {
            entity.HasKey(e => e.EmpNoticeId).HasName("EmployeeNoticePeriod_pkey");

            entity.ToTable("EmployeeNoticePeriod");

            entity.Property(e => e.EmpNoticeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<EmployeeOffboard>(entity =>
        {
            entity.HasKey(e => e.OffboardId).HasName("EmployeeOffboards_pkey");

            entity.Property(e => e.OffboardId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EmployeeRemarks)
                .HasMaxLength(500)
                .HasDefaultValueSql("NULL::character varying");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsNoticeWaived).HasDefaultValue(false);
            entity.Property(e => e.OffboardingStatus).HasMaxLength(50);
            entity.Property(e => e.PersonalEmail).HasMaxLength(50);
            entity.Property(e => e.RelievingLetterUrl)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmployeeOffboards)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("fk_employeeoffboards_user");

            entity.HasOne(d => d.ExitReason).WithMany(p => p.EmployeeOffboards)
                .HasForeignKey(d => d.ExitReasonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeoffboards_exitreason");

            entity.HasOne(d => d.ExitType).WithMany(p => p.EmployeeOffboards)
                .HasForeignKey(d => d.ExitTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeoffboards_exittype");
        });

        modelBuilder.Entity<EmployeeOffboardStateHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("EmployeeOffboardStateHistory_pkey");

            entity.ToTable("EmployeeOffboardStateHistory");

            entity.Property(e => e.HistoryId).UseIdentityAlwaysColumn();
            entity.Property(e => e.ChangedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.ChangedBy).HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.FromStatus).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.ToStatus).HasMaxLength(50);

            entity.HasOne(d => d.Offboard).WithMany(p => p.EmployeeOffboardStateHistories)
                .HasForeignKey(d => d.OffboardId)
                .HasConstraintName("fk_offboard_history");
        });

        modelBuilder.Entity<EmployeeOffboardingChecklist>(entity =>
        {
            entity.HasKey(e => e.ChecklistId).HasName("EmployeeOffboardingChecklist_pkey");

            entity.ToTable("EmployeeOffboardingChecklist");

            entity.Property(e => e.ChecklistId).UseIdentityAlwaysColumn();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ItemLabel).HasMaxLength(200);

            entity.HasOne(d => d.EmployeeClearance).WithMany(p => p.EmployeeOffboardingChecklists)
                .HasForeignKey(d => d.EmployeeClearanceId)
                .HasConstraintName("fk_emp_clearance_checklist");
        });

        modelBuilder.Entity<EmployeeOffboardingClearance>(entity =>
        {
            entity.HasKey(e => e.EmployeeClearanceId).HasName("EmployeeOffboardingClearance_pkey");

            entity.ToTable("EmployeeOffboardingClearance");

            entity.Property(e => e.EmployeeClearanceId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Status).HasMaxLength(30);

            entity.HasOne(d => d.ClearanceType).WithMany(p => p.EmployeeOffboardingClearances)
                .HasForeignKey(d => d.ClearanceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_emp_clearance_type");

            entity.HasOne(d => d.Offboard).WithMany(p => p.EmployeeOffboardingClearances)
                .HasForeignKey(d => d.OffboardId)
                .HasConstraintName("fk_emp_clearance_offboard");
        });

        modelBuilder.Entity<EmployeeOtherCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("EmployeeOtherCourses_pkey");

            entity.Property(e => e.CourseAppraisal).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Institute).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Qualification).HasMaxLength(100);
            entity.Property(e => e.StatusId).HasDefaultValue(3);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeOtherCourseCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeOtherCourseEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_editedby");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.EmployeeOtherCourses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employeefamily_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeOtherCourseUsers).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<EmployeePrefixMaster>(entity =>
        {
            entity.HasKey(e => e.PrefixId).HasName("EmployeePrefixMaster_pkey");

            entity.ToTable("EmployeePrefixMaster");

            entity.HasIndex(e => e.Prefix, "EmployeePrefixMaster_Prefix_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Prefix).HasMaxLength(10);
            entity.Property(e => e.Sequence).HasDefaultValue(0);

            entity.HasOne(d => d.Company).WithMany(p => p.EmployeePrefixMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_employee_prefix_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeePrefixMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employee_prefix_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeePrefixMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_employee_prefix_editedby");

            entity.HasOne(d => d.EmpType).WithMany(p => p.EmployeePrefixMasters)
                .HasForeignKey(d => d.EmpTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employee_prefix_emptype");
        });

        modelBuilder.Entity<EmployeeProbation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("EmployeeProbation_pkey");

            entity.ToTable("EmployeeProbation");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsAutoTriggered).HasDefaultValue(false);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.ConfirmationStatus).WithMany(p => p.EmployeeProbationConfirmationStatuses)
                .HasForeignKey(d => d.ConfirmationStatusId)
                .HasConstraintName("FK_EmployeeProbation_ConfirmationStatus");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeProbationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeProbation_CreatedBy");

            entity.HasOne(d => d.HrStatus).WithMany(p => p.EmployeeProbationHrStatuses)
                .HasForeignKey(d => d.HrStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeProbation_HrStatus");

            entity.HasOne(d => d.ManagerStatus).WithMany(p => p.EmployeeProbationManagerStatuses)
                .HasForeignKey(d => d.ManagerStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeProbation_ManagerStatus");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.EmployeeProbationUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_EmployeeProbation_UpdatedBy");
        });

        modelBuilder.Entity<EmployeeQualification>(entity =>
        {
            entity.HasKey(e => e.QualificationId).HasName("EmployeeQualification_pkey");

            entity.ToTable("EmployeeQualification");

            entity.Property(e => e.QualificationId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CourseAppraisal).HasMaxLength(50);
            entity.Property(e => e.CourseType).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Institute).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MediumOfInstruction).HasMaxLength(100);
            entity.Property(e => e.Qualification).HasMaxLength(200);
            entity.Property(e => e.Specialization).HasMaxLength(100);
            entity.Property(e => e.StatusId).HasDefaultValue(3);
            entity.Property(e => e.University).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeQualificationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeequalification_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeQualificationEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_employeequalification_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeQualifications)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employeefamily_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeQualificationUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_employeequalification_user");
        });

        modelBuilder.Entity<EmployeeReference>(entity =>
        {
            entity.HasKey(e => e.ReferenceId).HasName("EmployeeReference_pkey");

            entity.ToTable("EmployeeReference");

            entity.HasIndex(e => e.StatusId, "idx_empref_status");

            entity.HasIndex(e => e.UserId, "idx_empref_user");

            entity.Property(e => e.ReferenceId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.CompanyCollegeName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PhoneNo).HasMaxLength(15);
            entity.Property(e => e.ReferrerName).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeReferenceCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_empref_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeReferenceEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_empref_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeReferences)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_empref_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeReferenceUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_empref_user");
        });

        modelBuilder.Entity<EmployeeType>(entity =>
        {
            entity.HasKey(e => e.EmpTypeId).HasName("EmployeeTypes_pkey");

            entity.Property(e => e.EmpTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EmpTypeName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Audit).WithMany(p => p.EmployeeTypes)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_employeetypes_audit");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("Events_pkey");

            entity.Property(e => e.EventId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CreatedByRole).HasMaxLength(255);
            entity.Property(e => e.EventType).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.User).WithMany(p => p.Events)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_events_userid");
        });

        modelBuilder.Entity<EventAuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("EventAuditLog_pkey");

            entity.ToTable("EventAuditLog");

            entity.Property(e => e.Action).HasMaxLength(20);
            entity.Property(e => e.Changes).HasColumnType("jsonb");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EntityType).HasMaxLength(50);
        });

        modelBuilder.Entity<EventFeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("EventFeedbacks_pkey");

            entity.Property(e => e.Comments).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.EventFeedbacks)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("fk_feedbacks_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.EventFeedbacks)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_feedbacks_company");

            entity.HasOne(d => d.Event).WithMany(p => p.EventFeedbacks)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("fk_feedbacks_event");

            entity.HasOne(d => d.User).WithMany(p => p.EventFeedbacks)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_feedbacks_user");
        });

        modelBuilder.Entity<EventGreeting>(entity =>
        {
            entity.HasKey(e => e.GreetingId).HasName("EventGreeting_pkey");

            entity.ToTable("EventGreeting");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.GreetingImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SentNote).HasMaxLength(200);

            entity.HasOne(d => d.RecipientUser).WithMany(p => p.EventGreetingRecipientUsers)
                .HasForeignKey(d => d.RecipientUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_greeting_recipient");

            entity.HasOne(d => d.SenderUser).WithMany(p => p.EventGreetingSenderUsers)
                .HasForeignKey(d => d.SenderUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_greeting_sender");

            entity.HasOne(d => d.Template).WithMany(p => p.EventGreetings)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_greeting_template");
        });

        modelBuilder.Entity<EventTemplate>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("EventTemplate_pkey");

            entity.ToTable("EventTemplate");

            entity.HasIndex(e => new { e.EventsOptionId, e.CompanyId }, "idx_eventtemplate_option_company");

            entity.HasIndex(e => new { e.EventsOptionId, e.CompanyId, e.TemplateName }, "uq_eventtemplate").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TemplateDescription).HasMaxLength(250);
            entity.Property(e => e.TemplateImageUrl).HasMaxLength(500);
            entity.Property(e => e.TemplateName).HasMaxLength(150);

            entity.HasOne(d => d.Company).WithMany(p => p.EventTemplates)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_eventtemplate_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EventTemplateCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eventtemplate_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EventTemplateEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_eventtemplate_editedby");

            entity.HasOne(d => d.EventsOption).WithMany(p => p.EventTemplates)
                .HasForeignKey(d => d.EventsOptionId)
                .HasConstraintName("fk_eventtemplate_eventsoption");
        });

        modelBuilder.Entity<EventsOption>(entity =>
        {
            entity.HasKey(e => e.EventsOptionId).HasName("EventsOption_pkey");

            entity.ToTable("EventsOption");

            entity.Property(e => e.EventsOptionId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EventAuditLog).HasDefaultValue(0L);
            entity.Property(e => e.EventOptionName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EventsOptionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eventsoption_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EventsOptionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_eventsoption_editedby");
        });

        modelBuilder.Entity<ExitInterviewQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("ExitInterviewQuestion_pkey");

            entity.ToTable("ExitInterviewQuestion");

            entity.Property(e => e.QuestionId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsRequired).HasDefaultValue(true);
            entity.Property(e => e.QuestionText).HasMaxLength(300);
            entity.Property(e => e.QuestionType).HasMaxLength(30);
        });

        modelBuilder.Entity<ExitInterviewResponse>(entity =>
        {
            entity.HasKey(e => e.ResponseId).HasName("ExitInterviewResponse_pkey");

            entity.ToTable("ExitInterviewResponse");

            entity.Property(e => e.ResponseId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AnswerText).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Offboard).WithMany(p => p.ExitInterviewResponses)
                .HasForeignKey(d => d.OffboardId)
                .HasConstraintName("fk_exitinterview_offboard");

            entity.HasOne(d => d.Question).WithMany(p => p.ExitInterviewResponses)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_exitinterview_question");
        });

        modelBuilder.Entity<GlobalAnnualMaster>(entity =>
        {
            entity.HasKey(e => e.GlobalAnnualId).HasName("GlobalAnnualMaster_pkey");

            entity.ToTable("GlobalAnnualMaster");

            entity.HasIndex(e => new { e.CompanyId, e.TabKey }, "uq_globalannual_company_tab").IsUnique();

            entity.Property(e => e.GlobalAnnualId).UseIdentityAlwaysColumn();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TabKey).HasMaxLength(50);
            entity.Property(e => e.TabName).HasMaxLength(100);

            entity.HasOne(d => d.Company).WithMany(p => p.GlobalAnnualMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_globalannual_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.GlobalAnnualMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_globalannual_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.GlobalAnnualMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_globalannual_editedby");
        });

        modelBuilder.Entity<GoalKra>(entity =>
        {
            entity.HasKey(e => e.Kraid).HasName("GoalKRA_pkey");

            entity.ToTable("GoalKRA");

            entity.Property(e => e.Kraid).HasColumnName("KRAId");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.KraTitle).HasMaxLength(255);
            entity.Property(e => e.WeightagePercent).HasPrecision(5, 2);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.GoalKraCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goalkra_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.GoalKraEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_goalkra_editedby");

            entity.HasOne(d => d.Goal).WithMany(p => p.GoalKras)
                .HasForeignKey(d => d.GoalId)
                .HasConstraintName("fk_goalkra_goal");

            entity.HasOne(d => d.Status).WithMany(p => p.GoalKras)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goalkra_status");

            entity.HasOne(d => d.User).WithMany(p => p.GoalKraUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_goalkra_user");
        });

        modelBuilder.Entity<GoalKraoverallComment>(entity =>
        {
            entity.HasKey(e => e.OverallCommentId).HasName("GoalKRAOverallComment_pkey");

            entity.ToTable("GoalKRAOverallComment");

            entity.HasIndex(e => e.QuarterlyReviewId, "idx_overall_quarterly");

            entity.HasIndex(e => e.StatusId, "idx_overallcomment_status");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ParentComment).WithMany(p => p.InverseParentComment)
                .HasForeignKey(d => d.ParentCommentId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_overall_parent");

            entity.HasOne(d => d.QuarterlyReview).WithMany(p => p.GoalKraoverallComments)
                .HasForeignKey(d => d.QuarterlyReviewId)
                .HasConstraintName("fk_overall_quarterlyreview");

            entity.HasOne(d => d.Reviewee).WithMany(p => p.GoalKraoverallCommentReviewees)
                .HasForeignKey(d => d.RevieweeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_overall_reviewee");

            entity.HasOne(d => d.Status).WithMany(p => p.GoalKraoverallComments)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_overallcomment_status");

            entity.HasOne(d => d.User).WithMany(p => p.GoalKraoverallCommentUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_overall_user");
        });

        modelBuilder.Entity<GoalKrareview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("GoalKRAReview_pkey");

            entity.ToTable("GoalKRAReview");

            entity.HasIndex(e => e.Kraid, "idx_review_kra");

            entity.HasIndex(e => e.QuarterlyReviewId, "idx_review_quarterly");

            entity.HasIndex(e => e.StatusId, "idx_review_status");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EvaluationType).HasMaxLength(30);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Kraid).HasColumnName("KRAId");
            entity.Property(e => e.StatusId).HasDefaultValue(0);

            entity.HasOne(d => d.Kra).WithMany(p => p.GoalKrareviews)
                .HasForeignKey(d => d.Kraid)
                .HasConstraintName("fk_review_kra");

            entity.HasOne(d => d.QuarterlyReview).WithMany(p => p.GoalKrareviews)
                .HasForeignKey(d => d.QuarterlyReviewId)
                .HasConstraintName("fk_review_quarterly");

            entity.HasOne(d => d.Rating).WithMany(p => p.GoalKrareviews)
                .HasForeignKey(d => d.RatingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_review_rating");

            entity.HasOne(d => d.Reviewer).WithMany(p => p.GoalKrareviews)
                .HasForeignKey(d => d.ReviewerId)
                .HasConstraintName("fk_review_user");

            entity.HasOne(d => d.Status).WithMany(p => p.GoalKrareviews)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_review_status");
        });

        modelBuilder.Entity<GoalKrareviewComment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("GoalKRAReviewComment_pkey");

            entity.ToTable("GoalKRAReviewComment");

            entity.HasIndex(e => e.ParentCommentId, "idx_reviewcomment_parent");

            entity.HasIndex(e => e.ReviewId, "idx_reviewcomment_review");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ParentComment).WithMany(p => p.InverseParentComment)
                .HasForeignKey(d => d.ParentCommentId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_reviewcomment_parent");

            entity.HasOne(d => d.Review).WithMany(p => p.GoalKrareviewComments)
                .HasForeignKey(d => d.ReviewId)
                .HasConstraintName("fk_reviewcomment_review");

            entity.HasOne(d => d.User).WithMany(p => p.GoalKrareviewComments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_reviewcomment_user");
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.HolidayId).HasName("Holidays_pkey");

            entity.HasIndex(e => e.BranchId, "idx_holidays_branch");

            entity.HasIndex(e => e.CompanyId, "idx_holidays_company");

            entity.Property(e => e.HolidayId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.HolidayName).HasMaxLength(50);
            entity.Property(e => e.HolidayType).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.Holidays)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_holidays_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.Holidays)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_holidays_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.HolidayCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_holidays_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.HolidayEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_holidays_editedby");
        });

        modelBuilder.Entity<Hrallocation>(entity =>
        {
            entity.HasKey(e => e.AllocationId).HasName("HRAllocation_pkey");

            entity.ToTable("HRAllocation");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsAssigned).HasDefaultValue(false);
            entity.Property(e => e.Mrfid).HasColumnName("MRFId");

            entity.HasOne(d => d.AllocatedToNavigation).WithMany(p => p.HrallocationAllocatedToNavigations)
                .HasForeignKey(d => d.AllocatedTo)
                .HasConstraintName("fk_allocatedto_user");

            entity.HasOne(d => d.Branch).WithMany(p => p.Hrallocations)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_hrallocation_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.Hrallocations)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_hrallocation_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.HrallocationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_createdby_user");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.HrallocationEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_editedby_user");

            entity.HasOne(d => d.Mrf).WithMany(p => p.Hrallocations)
                .HasForeignKey(d => d.Mrfid)
                .HasConstraintName("fk_mrf");
        });

        modelBuilder.Entity<HrmsAppMetadatum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("HrMsAppMetadata_pkey");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('\"HrMsAppMetadata_id_seq\"'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Applink)
                .HasMaxLength(255)
                .HasColumnName("applink");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("createdat");
            entity.Property(e => e.Os)
                .HasMaxLength(20)
                .HasColumnName("os");
            entity.Property(e => e.Updatedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updatedat");
            entity.Property(e => e.Versioncode)
                .HasPrecision(10, 2)
                .HasColumnName("versioncode");
            entity.Property(e => e.Versionname)
                .HasMaxLength(50)
                .HasColumnName("versionname");
        });

        modelBuilder.Entity<IdCardTypeMaster>(entity =>
        {
            entity.HasKey(e => e.IdCardId).HasName("IdCardType_pkey");

            entity.ToTable("IdCardTypeMaster");

            entity.Property(e => e.IdCardId).HasDefaultValueSql("nextval('\"IdCardType_IdCardId_seq\"'::regclass)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IdCardTypeName).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.IdCardTypeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_idcardtype_createdby");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.IdCardTypeMasterUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("fk_idcardtype_updatedby");
        });

        modelBuilder.Entity<IdentificationDetail>(entity =>
        {
            entity.HasKey(e => e.IdentificationId).HasName("IdentificationDetails_pkey");

            entity.Property(e => e.AadharFileName).HasMaxLength(255);
            entity.Property(e => e.AadharFileUrl).HasMaxLength(500);
            entity.Property(e => e.AadharNo).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.ElectionCardNo).HasMaxLength(50);
            entity.Property(e => e.Esino)
                .HasMaxLength(50)
                .HasColumnName("ESINo");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NameAsPerAadhar).HasMaxLength(255);
            entity.Property(e => e.NameAsPerPanNo).HasMaxLength(255);
            entity.Property(e => e.NationalPopulationRegister).HasMaxLength(50);
            entity.Property(e => e.PanFileName).HasMaxLength(255);
            entity.Property(e => e.PanFileUrl).HasMaxLength(500);
            entity.Property(e => e.PanNo).HasMaxLength(20);
            entity.Property(e => e.Pfno)
                .HasMaxLength(50)
                .HasColumnName("PFNo");
            entity.Property(e => e.RationCardNo).HasMaxLength(50);
            entity.Property(e => e.Uan)
                .HasMaxLength(50)
                .HasColumnName("UAN");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.IdentificationDetailCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IdentificationDetails_CreatedBy");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.IdentificationDetailEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("FK_IdentificationDetails_EditedBy");

            entity.HasOne(d => d.User).WithMany(p => p.IdentificationDetailUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IdentificationDetails_User");
        });

        modelBuilder.Entity<IntervalsToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("IntervalsTokens_pkey");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Branch).WithMany(p => p.IntervalsTokens)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("fk_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.IntervalsTokens)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_company");
        });

        modelBuilder.Entity<Interview>(entity =>
        {
            entity.HasKey(e => e.InterviewId).HasName("Interview_pkey");

            entity.ToTable("Interview");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.InterviewRound).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.Interviews)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("fk_interview_branch");

            entity.HasOne(d => d.CandidateScreening).WithMany(p => p.Interviews)
                .HasForeignKey(d => d.CandidateScreeningId)
                .HasConstraintName("fk_candidatescreening");

            entity.HasOne(d => d.Company).WithMany(p => p.Interviews)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_interview_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InterviewCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.InterviewEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_editedby");

            entity.HasOne(d => d.FeedbackByNavigation).WithMany(p => p.InterviewFeedbackByNavigations)
                .HasForeignKey(d => d.FeedbackBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_feedbackby_user");

            entity.HasOne(d => d.InterviewMode).WithMany(p => p.Interviews)
                .HasForeignKey(d => d.InterviewModeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_interview_interviewmode");

            entity.HasOne(d => d.PrimaryInterviewerNavigation).WithMany(p => p.InterviewPrimaryInterviewerNavigations)
                .HasForeignKey(d => d.PrimaryInterviewer)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_primary_interviewer");

            entity.HasOne(d => d.SecondaryInterviewerNavigation).WithMany(p => p.InterviewSecondaryInterviewerNavigations)
                .HasForeignKey(d => d.SecondaryInterviewer)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_secondary_interviewer");

            entity.HasOne(d => d.Status).WithMany(p => p.Interviews)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_interview_status");
        });

        modelBuilder.Entity<InterviewMode>(entity =>
        {
            entity.HasKey(e => e.InterviewModeId).HasName("interviewmode_pkey");

            entity.ToTable("InterviewMode");

            entity.Property(e => e.InterviewModeId).HasDefaultValueSql("nextval('interviewmode_interviewmodeid_seq'::regclass)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.InterviewModeName).HasMaxLength(100);
            entity.Property(e => e.Isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<KnowledgeBaseConfig>(entity =>
        {
            entity.HasKey(e => e.KbconfigId).HasName("KnowledgeBaseConfig_pkey");

            entity.ToTable("KnowledgeBaseConfig");

            entity.HasIndex(e => e.CompanyId, "fki_fk_kbconfig_company");

            entity.HasIndex(e => e.CreatedBy, "fki_fk_kbconfig_createdby");

            entity.HasIndex(e => e.EditedBy, "fki_fk_kbconfig_editedby");

            entity.HasIndex(e => e.CompanyId, "idx_kbconfig_company");

            entity.Property(e => e.KbconfigId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("KBConfigId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Kbid).HasColumnName("KBId");

            entity.HasOne(d => d.Company).WithMany(p => p.KnowledgeBaseConfigs)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kbconfig_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.KnowledgeBaseConfigCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kbconfig_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.KnowledgeBaseConfigEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_kbconfig_editedby");
        });

        modelBuilder.Entity<KnowledgeBaseDatum>(entity =>
        {
            entity.HasKey(e => e.KbdataId).HasName("KnowledgeBaseData_pkey");

            entity.HasIndex(e => e.CreatedBy, "fki_fk_kbdata_createdby");

            entity.HasIndex(e => e.EditedBy, "fki_fk_kbdata_editedby");

            entity.HasIndex(e => e.Kbid, "fki_fk_kbdata_kbid");

            entity.HasIndex(e => e.Kbid, "idx_kbdata_kbconfig");

            entity.Property(e => e.KbdataId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("KBDataId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Kbid).HasColumnName("KBId");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.KnowledgeBaseDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kbdata_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.KnowledgeBaseDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_kbdata_editedby");

            entity.HasOne(d => d.Kb).WithMany(p => p.KnowledgeBaseData)
                .HasForeignKey(d => d.Kbid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kbdata_kbid");
        });

        modelBuilder.Entity<KnowledgeBaseMaster>(entity =>
        {
            entity.HasKey(e => e.Kbid).HasName("KnowledgeBaseMaster_pkey");

            entity.ToTable("KnowledgeBaseMaster");

            entity.HasIndex(e => e.CompanyId, "fki_fk_kbmaster_company");

            entity.HasIndex(e => e.CreatedBy, "fki_fk_kbmaster_createdby");

            entity.HasIndex(e => e.EditedBy, "fki_fk_kbmaster_editedby");

            entity.Property(e => e.Kbid).HasColumnName("KBId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModuleName).HasMaxLength(200);

            entity.HasOne(d => d.Company).WithMany(p => p.KnowledgeBaseMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_kbmaster_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.KnowledgeBaseMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kbmaster_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.KnowledgeBaseMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_kbmaster_editedby");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_kbmaster_parent");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.LanguageId).HasName("Language_pkey");

            entity.ToTable("Language");

            entity.Property(e => e.LanguageId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LanguageName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.LanguageCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.LanguageEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<LanguageDatum>(entity =>
        {
            entity.HasKey(e => e.LanguageDataId).HasName("LanguageData_pkey");

            entity.HasIndex(e => e.LanguageId, "idx_langdata_language");

            entity.HasIndex(e => e.UserId, "idx_langdata_user");

            entity.Property(e => e.LanguageDataId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.LanguageDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_languagedata_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.LanguageDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_languagedata_editedby");

            entity.HasOne(d => d.Language).WithMany(p => p.LanguageData)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_langdata_language");

            entity.HasOne(d => d.Status).WithMany(p => p.LanguageData)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("fk_languagedata_status");

            entity.HasOne(d => d.User).WithMany(p => p.LanguageDatumUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_langdata_user");
        });

        modelBuilder.Entity<LeaveEntitlement>(entity =>
        {
            entity.HasKey(e => e.LeaveEntitlementId).HasName("LeaveEntitlement_pkey");

            entity.ToTable("LeaveEntitlement");

            entity.Property(e => e.LeaveEntitlementId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Balance).HasPrecision(4, 1);
            entity.Property(e => e.CarryForward).HasPrecision(4, 1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsExpired).HasDefaultValue(false);
            entity.Property(e => e.MonthAllocation).HasPrecision(4, 1);
            entity.Property(e => e.TotalAllocated).HasPrecision(4, 1);
            entity.Property(e => e.TotalUsed).HasPrecision(4, 1);

            entity.HasOne(d => d.Audit).WithMany(p => p.LeaveEntitlements)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_leaveentitlement_audit");

            entity.HasOne(d => d.Emp).WithMany(p => p.LeaveEntitlements)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("fk_leaveentitlement_user");

            entity.HasOne(d => d.EmpType).WithMany(p => p.LeaveEntitlements)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("fk_leaveentitlement_emptype");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.LeaveEntitlements)
                .HasForeignKey(d => d.LeaveTypeId)
                .HasConstraintName("fk_leaveentitlement_leavetype");
        });

        modelBuilder.Entity<LeavePolicy>(entity =>
        {
            entity.HasKey(e => e.LeavePolicyId).HasName("LeavePolicy_pkey");

            entity.ToTable("LeavePolicy");

            entity.Property(e => e.LeavePolicyId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AllowFutureDate).HasDefaultValue(true);
            entity.Property(e => e.CarryForwardType).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EffectiveFrom).HasDefaultValueSql("CURRENT_DATE");
            entity.Property(e => e.ExpiryType).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsMonthlyCredit).HasDefaultValue(false);
            entity.Property(e => e.IsSandwichCheck).HasDefaultValue(false);
            entity.Property(e => e.MonthlyCredit).HasPrecision(4, 1);
            entity.Property(e => e.RequiresManagerApproval).HasDefaultValue(true);
            entity.Property(e => e.YearlyLeaveLimit).HasPrecision(4, 1);

            entity.HasOne(d => d.Audit).WithMany(p => p.LeavePolicies)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_leavepolicy_audit");

            entity.HasOne(d => d.EmpType).WithMany(p => p.LeavePolicies)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("fk_leavepolicy_emptype");

            entity.HasOne(d => d.Grade).WithMany(p => p.LeavePolicies)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_leavepolicy_grade");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.LeavePolicies)
                .HasForeignKey(d => d.LeaveTypeId)
                .HasConstraintName("fk_leavepolicy_leavetype");

            entity.HasMany(d => d.MaritalStatuses).WithMany(p => p.LeavePolicies)
                .UsingEntity<Dictionary<string, object>>(
                    "LeavePolicyMaritalStatus",
                    r => r.HasOne<MaritalStatusMaster>().WithMany()
                        .HasForeignKey("MaritalStatusId")
                        .HasConstraintName("fk_lpms_maritalstatus"),
                    l => l.HasOne<LeavePolicy>().WithMany()
                        .HasForeignKey("LeavePolicyId")
                        .HasConstraintName("fk_lpms_leavepolicy"),
                    j =>
                    {
                        j.HasKey("LeavePolicyId", "MaritalStatusId").HasName("LeavePolicyMaritalStatuses_pkey");
                        j.ToTable("LeavePolicyMaritalStatuses");
                    });
        });

        modelBuilder.Entity<LeaveTransaction>(entity =>
        {
            entity.HasKey(e => e.LeaveTransactionId).HasName("LeaveTransactions_pkey");

            entity.Property(e => e.LeaveTransactionId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EmergencyContact)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying");
            entity.Property(e => e.EmployeeContactNumber).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsMedicalLeave).HasDefaultValue(false);
            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.LeaveDocument).HasMaxLength(500);
            entity.Property(e => e.LeaveReason).HasMaxLength(200);
            entity.Property(e => e.NumberOfDays).HasPrecision(4, 1);
            entity.Property(e => e.Remarks).HasMaxLength(500);

            entity.HasOne(d => d.Audit).WithMany(p => p.LeaveTransactions)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_leavetransactions_audit");

            entity.HasOne(d => d.Emp).WithMany(p => p.LeaveTransactionEmps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("fk_leavetransactions_user");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.LeaveTransactions)
                .HasForeignKey(d => d.LeaveTypeId)
                .HasConstraintName("fk_leavetransactions_leavetype");

            entity.HasOne(d => d.StatusChangedByNavigation).WithMany(p => p.LeaveTransactionStatusChangedByNavigations)
                .HasForeignKey(d => d.StatusChangedBy)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_leavetransactions_statuschangedby");
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.HasKey(e => e.LeaveTypeId).HasName("LeaveTypes_pkey");

            entity.Property(e => e.LeaveTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LeaveTypeName).HasMaxLength(50);
            entity.Property(e => e.ShortCode).HasMaxLength(10);

            entity.HasOne(d => d.Audit).WithMany(p => p.LeaveTypes)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_leavetypes_audit");
        });

        modelBuilder.Entity<LocalConveyance>(entity =>
        {
            entity.HasKey(e => e.LocalConveyanceId).HasName("LocalConveyance_pkey");

            entity.ToTable("LocalConveyance");

            entity.Property(e => e.LocalConveyanceId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.BillNo).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DocumentUrl).HasMaxLength(500);
            entity.Property(e => e.HrmanagerApprovedAt).HasColumnName("HRManagerApprovedAt");
            entity.Property(e => e.HrmanagerApprovedBy).HasColumnName("HRManagerApprovedBy");
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

            entity.HasOne(d => d.Branch).WithMany(p => p.LocalConveyances)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.LocalConveyances)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.LocalConveyanceCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.LocalConveyanceEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_reimbursement_editedby");

            entity.HasOne(d => d.FinanceApprovedByNavigation).WithMany(p => p.LocalConveyanceFinanceApprovedByNavigations)
                .HasForeignKey(d => d.FinanceApprovedBy)
                .HasConstraintName("fk_finance_approvedby");

            entity.HasOne(d => d.FinanceStatus).WithMany(p => p.LocalConveyanceFinanceStatuses)
                .HasForeignKey(d => d.FinanceStatusId)
                .HasConstraintName("fk_reimbursement_financestatusid");

            entity.HasOne(d => d.HrmanagerApprovedByNavigation).WithMany(p => p.LocalConveyanceHrmanagerApprovedByNavigations)
                .HasForeignKey(d => d.HrmanagerApprovedBy)
                .HasConstraintName("fk_hr_manager_approvedby");

            entity.HasOne(d => d.ReportingHeadApprovedByNavigation).WithMany(p => p.LocalConveyanceReportingHeadApprovedByNavigations)
                .HasForeignKey(d => d.ReportingHeadApprovedBy)
                .HasConstraintName("fk_reporting_head_approvedby");

            entity.HasOne(d => d.Status).WithMany(p => p.LocalConveyanceStatuses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_statusid");

            entity.HasOne(d => d.User).WithMany(p => p.LocalConveyanceUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_user");
        });

        modelBuilder.Entity<MaritalDatum>(entity =>
        {
            entity.HasKey(e => e.MaritalInfoId).HasName("MaritalData_pkey");

            entity.HasIndex(e => e.MaritalStatusId, "fki_fk_marital_marital_status");

            entity.HasIndex(e => e.UserId, "idx_marital_user");

            entity.Property(e => e.MaritalInfoId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MaritalDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_marital_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MaritalDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_marital_editedby");

            entity.HasOne(d => d.MaritalStatus).WithMany(p => p.MaritalData)
                .HasForeignKey(d => d.MaritalStatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_marital_maritalstatus");

            entity.HasOne(d => d.User).WithMany(p => p.MaritalDatumUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_marital_user");
        });

        modelBuilder.Entity<MaritalStatusMaster>(entity =>
        {
            entity.HasKey(e => e.MaritalStatusId).HasName("MaritalStatusMaster_pkey");

            entity.ToTable("MaritalStatusMaster");

            entity.Property(e => e.MaritalStatusId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaritalStatusName).HasMaxLength(50);
        });

        modelBuilder.Entity<MasterMetum>(entity =>
        {
            entity.HasKey(e => e.MasterId).HasName("MasterMeta_pkey");

            entity.Property(e => e.MasterId).UseIdentityAlwaysColumn();
            entity.Property(e => e.ColumnId).HasMaxLength(50);
            entity.Property(e => e.ColumnName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EndpointName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MasterName).HasMaxLength(50);
        });

        modelBuilder.Entity<MedicalDatum>(entity =>
        {
            entity.HasKey(e => e.MedicalId).HasName("MedicalData_pkey");

            entity.HasIndex(e => e.UserId, "idx_medical_user");

            entity.Property(e => e.MedicalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.BloodGroup).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EyePowerLeft).HasMaxLength(6);
            entity.Property(e => e.EyePowerRight).HasMaxLength(6);
            entity.Property(e => e.Height).HasMaxLength(6);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Weight).HasMaxLength(6);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MedicalDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_medical_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MedicalDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_medical_editedby");

            entity.HasOne(d => d.User).WithMany(p => p.MedicalDatumUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_medical_user");
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.HasKey(e => e.MembershipId).HasName("Membership_pkey");

            entity.ToTable("Membership");

            entity.Property(e => e.MembershipId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MembershipNo).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.SubCategory).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MembershipCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_membership_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MembershipEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_membership_editedby");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.Memberships)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("fk_membership_status");

            entity.HasOne(d => d.User).WithMany(p => p.MembershipUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_membership_user");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("Menu_pkey");

            entity.ToTable("Menu");

            entity.HasIndex(e => e.MenuParentId, "idx_menu_parent");

            entity.Property(e => e.MenuId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MenuName).HasMaxLength(100);
            entity.Property(e => e.Path).HasMaxLength(255);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MenuCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MenuEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");

            entity.HasOne(d => d.MenuParent).WithMany(p => p.InverseMenuParent)
                .HasForeignKey(d => d.MenuParentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_menu_parent");
        });

        modelBuilder.Entity<MenuTransaction>(entity =>
        {
            entity.HasKey(e => e.MenuTransactionId).HasName("MenuTransaction_pkey");

            entity.ToTable("MenuTransaction");

            entity.HasIndex(e => e.RoleId, "idx_menutr_role");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MenuTransactionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MenuTransactionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");

            entity.HasOne(d => d.Menu).WithMany(p => p.MenuTransactions)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_menu");

            entity.HasOne(d => d.Role).WithMany(p => p.MenuTransactions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_menutr_role");
        });

        modelBuilder.Entity<MobileBillReimbursement>(entity =>
        {
            entity.HasKey(e => e.MobileBillReimbursementId).HasName("MobileBillReimbursement_pkey");

            entity.ToTable("MobileBillReimbursement");

            entity.Property(e => e.MobileBillReimbursementId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.BillNo).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DocumentUrl).HasMaxLength(500);
            entity.Property(e => e.FinanceStatusId).HasDefaultValue(3);
            entity.Property(e => e.HrmanagerApprovedBy).HasColumnName("HRManagerApprovedBy");
            entity.Property(e => e.HrmanagerStatusId)
                .HasDefaultValue(3)
                .HasColumnName("HRManagerStatusId");
            entity.Property(e => e.ReportingHeadStatusId).HasDefaultValue(3);

            entity.HasOne(d => d.Branch).WithMany(p => p.MobileBillReimbursements)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.MobileBillReimbursements)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MobileBillReimbursementCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MobileBillReimbursementEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_reimbursement_editedby");

            entity.HasOne(d => d.FinanceApprovedByNavigation).WithMany(p => p.MobileBillReimbursementFinanceApprovedByNavigations)
                .HasForeignKey(d => d.FinanceApprovedBy)
                .HasConstraintName("fk_finance_approvedby");

            entity.HasOne(d => d.FinanceStatus).WithMany(p => p.MobileBillReimbursementFinanceStatuses)
                .HasForeignKey(d => d.FinanceStatusId)
                .HasConstraintName("fk_finance_statusid");

            entity.HasOne(d => d.HrmanagerApprovedByNavigation).WithMany(p => p.MobileBillReimbursementHrmanagerApprovedByNavigations)
                .HasForeignKey(d => d.HrmanagerApprovedBy)
                .HasConstraintName("fk_hr_manager_approvedby");

            entity.HasOne(d => d.HrmanagerStatus).WithMany(p => p.MobileBillReimbursementHrmanagerStatuses)
                .HasForeignKey(d => d.HrmanagerStatusId)
                .HasConstraintName("fk_hrmanager_statusid");

            entity.HasOne(d => d.ReportingHeadApprovedByNavigation).WithMany(p => p.MobileBillReimbursementReportingHeadApprovedByNavigations)
                .HasForeignKey(d => d.ReportingHeadApprovedBy)
                .HasConstraintName("fk_reporting_head_approvedby");

            entity.HasOne(d => d.ReportingHeadStatus).WithMany(p => p.MobileBillReimbursementReportingHeadStatuses)
                .HasForeignKey(d => d.ReportingHeadStatusId)
                .HasConstraintName("fk_reportinghead_statusid");

            entity.HasOne(d => d.Status).WithMany(p => p.MobileBillReimbursementStatuses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_status");

            entity.HasOne(d => d.User).WithMany(p => p.MobileBillReimbursementUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_user");
        });

        modelBuilder.Entity<MrfPrefixMaster>(entity =>
        {
            entity.HasKey(e => e.PrefixId).HasName("MrfPrefixMaster_pkey");

            entity.ToTable("MrfPrefixMaster");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Prefix).HasMaxLength(10);
            entity.Property(e => e.Sequence).HasDefaultValue(0);
        });

        modelBuilder.Entity<Mrfmaster>(entity =>
        {
            entity.HasKey(e => e.Mrfid).HasName("MRFMaster_pkey");

            entity.ToTable("MRFMaster");

            entity.Property(e => e.Mrfid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("MRFId");
            entity.Property(e => e.AnnualCtcfrom)
                .HasMaxLength(50)
                .HasColumnName("AnnualCTCFrom");
            entity.Property(e => e.AnnualCtcto)
                .HasMaxLength(50)
                .HasColumnName("AnnualCTCTo");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Currency).HasMaxLength(10);
            entity.Property(e => e.ExperienceFrom).HasMaxLength(50);
            entity.Property(e => e.ExperienceTo).HasMaxLength(50);
            entity.Property(e => e.HiringType).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsOpenForEmployeeReferral).HasDefaultValue(false);
            entity.Property(e => e.IsOpenForInternalJobPost).HasDefaultValue(false);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.MrfNumber).HasMaxLength(50);
            entity.Property(e => e.PayrollType).HasMaxLength(100);
            entity.Property(e => e.PositionName).HasMaxLength(200);
            entity.Property(e => e.Priority)
                .HasMaxLength(50)
                .HasDefaultValueSql("'High'::character varying");
            entity.Property(e => e.Qualification).HasMaxLength(255);

            entity.HasOne(d => d.Branch).WithMany(p => p.Mrfmasters)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_mrf_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.Mrfmasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_MRFMaster_Company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MrfmasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("MRFMaster_CreatedBy_fkey");

            entity.HasOne(d => d.Designation).WithMany(p => p.Mrfmasters)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("fk_mrf_designation");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MrfmasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("MRFMaster_EditedBy_fkey");

            entity.HasOne(d => d.EmploymentType).WithMany(p => p.Mrfmasters)
                .HasForeignKey(d => d.EmploymentTypeId)
                .HasConstraintName("fk_mrf_employmenttype");

            entity.HasOne(d => d.ExistingEmployee).WithMany(p => p.MrfmasterExistingEmployees)
                .HasForeignKey(d => d.ExistingEmployeeId)
                .HasConstraintName("fk_mrf_existingemployee");

            entity.HasOne(d => d.ReportingManager).WithMany(p => p.MrfmasterReportingManagers)
                .HasForeignKey(d => d.ReportingManagerId)
                .HasConstraintName("fk_mrf_reportingmanager");

            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.MrfmasterRequestedByNavigations)
                .HasForeignKey(d => d.RequestedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("MRFMaster_RequestedBy_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Mrfmasters)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_mrf_role");

            entity.HasOne(d => d.Team).WithMany(p => p.Mrfmasters)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("fk_mrf_team");
        });

        modelBuilder.Entity<MrfstatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("MRFStatusHistory_pkey");

            entity.ToTable("MRFStatusHistory");

            entity.Property(e => e.HistoryId).UseIdentityAlwaysColumn();
            entity.Property(e => e.ActionDate).HasDefaultValueSql("now()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Mrfid).HasColumnName("MRFId");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.MrfstatusHistoryApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("MRFStatusHistory_ApprovedBy_fkey");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MrfstatusHistoryCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("MRFStatusHistory_CreatedBy_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MrfstatusHistoryEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("MRFStatusHistory_EditedBy_fkey");

            entity.HasOne(d => d.Mrf).WithMany(p => p.MrfstatusHistories)
                .HasForeignKey(d => d.Mrfid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_mrfstatushistory_mrf");

            entity.HasOne(d => d.Status).WithMany(p => p.MrfstatusHistories)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("MRFStatusHistory_StatusId_fkey");
        });

        modelBuilder.Entity<NineBoxMatrixMaster>(entity =>
        {
            entity.HasKey(e => e.NineBoxId).HasName("NineBoxMatrixMaster_pkey");

            entity.ToTable("NineBoxMatrixMaster");

            entity.HasIndex(e => new { e.PerformanceLevel, e.PotentialLevel }, "uq_perf_potential").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NineBoxMatrixMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ninebox_createdby");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.NineBoxMatrixMasterUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("fk_ninebox_updatedby");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("Notifications_pkey");

            entity.HasIndex(e => new { e.UserId, e.CompanyId, e.BranchId }, "ix_notifications_user_company_branch");

            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EntityId).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.DeviceType).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.DeviceTypeId)
                .HasConstraintName("Notifications_DeviceTypeId_fkey");
        });

        modelBuilder.Entity<NotificationConfiguration>(entity =>
        {
            entity.HasKey(e => e.NotificationConfigId).HasName("NotificationConfiguration_pkey");

            entity.ToTable("NotificationConfiguration");

            entity.HasIndex(e => e.CompanyId, "IX_NotificationConfiguration_Company");

            entity.HasIndex(e => new { e.ModuleName, e.SubModuleName }, "IX_NotificationConfiguration_Module");

            entity.Property(e => e.NotificationConfigId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CreatedBy).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModuleName).HasMaxLength(150);
            entity.Property(e => e.SubModuleName).HasMaxLength(150);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.Company).WithMany(p => p.NotificationConfigurations)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_NotificationConfiguration_Company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NotificationConfigurationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_NotificationConfiguration_CreatedBy");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.NotificationConfigurationEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_NotificationConfiguration_EditedBy");
        });

        modelBuilder.Entity<OffboardApproval>(entity =>
        {
            entity.HasKey(e => e.ApprovalId).HasName("OffboardApprovals_pkey");

            entity.Property(e => e.ApprovalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.ApprovalType).HasMaxLength(100);
            entity.Property(e => e.ApproverRole).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Decision)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pending'::character varying");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<OffboardExitReason>(entity =>
        {
            entity.HasKey(e => e.ExitReasonId).HasName("OffboardExitReason_pkey");

            entity.ToTable("OffboardExitReason");

            entity.Property(e => e.ExitReasonId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.ExitReasonName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Audit).WithMany(p => p.OffboardExitReasons)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_offboardexitreason_audit");

            entity.HasOne(d => d.ExitType).WithMany(p => p.OffboardExitReasons)
                .HasForeignKey(d => d.ExitTypeId)
                .HasConstraintName("fk_offboardexitreason_exittype");
        });

        modelBuilder.Entity<OffboardExitType>(entity =>
        {
            entity.HasKey(e => e.ExitTypeId).HasName("OffboardExitType_pkey");

            entity.ToTable("OffboardExitType");

            entity.Property(e => e.ExitTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.ExitTypeName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShortCode).HasMaxLength(10);

            entity.HasOne(d => d.Audit).WithMany(p => p.OffboardExitTypes)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_offboardexittype_audit");
        });

        modelBuilder.Entity<OffboardTask>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("OffboardTasks_pkey");

            entity.Property(e => e.TaskId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsCompleted).HasDefaultValue(false);
            entity.Property(e => e.TaskType)
                .HasMaxLength(200)
                .HasColumnName("Task Type");
        });

        modelBuilder.Entity<OffboardingChecklistTemplate>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("OffboardingChecklistTemplate_pkey");

            entity.ToTable("OffboardingChecklistTemplate");

            entity.Property(e => e.TemplateId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ItemLabel).HasMaxLength(200);

            entity.HasOne(d => d.ClearanceType).WithMany(p => p.OffboardingChecklistTemplates)
                .HasForeignKey(d => d.ClearanceTypeId)
                .HasConstraintName("fk_template_clearance_type");
        });

        modelBuilder.Entity<PanelMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PanelMembers_pkey");

            entity.HasOne(d => d.Branch).WithMany(p => p.PanelMembers)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_panelmembers_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.PanelMembers)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_panelmembers_company");
        });

        modelBuilder.Entity<PassportDatum>(entity =>
        {
            entity.HasKey(e => e.PassportId).HasName("PassportData_pkey");

            entity.HasIndex(e => e.UserId, "idx_passport_user");

            entity.Property(e => e.PassportId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Ecnrstatus).HasColumnName("ECNRStatus");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.PassportNumber).HasMaxLength(20);
            entity.Property(e => e.PlaceOfIssue).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PassportDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_passport_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PassportDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_passport_editedby");

            entity.HasOne(d => d.User).WithMany(p => p.PassportDatumUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_passport_user");
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PasswordResetTokens_pkey");

            entity.Property(e => e.AttemptCount).HasDefaultValue(1);
            entity.Property(e => e.CompanyId).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsUsed).HasDefaultValue(false);
            entity.Property(e => e.Token).HasMaxLength(200);

            entity.HasOne(d => d.Branch).WithMany(p => p.PasswordResetTokens)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_PasswordResetTokens_Branch");

            entity.HasOne(d => d.Company).WithMany(p => p.PasswordResetTokens)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PasswordResetTokens_Company");

            entity.HasOne(d => d.User).WithMany(p => p.PasswordResetTokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PasswordResetTokens_UserId_fkey");
        });

        modelBuilder.Entity<PayrollDeduction>(entity =>
        {
            entity.HasKey(e => e.PayrollDeductionId).HasName("PayrollDeductions_pkey");

            entity.Property(e => e.Amount).HasPrecision(12, 2);
            entity.Property(e => e.ComponentCode).HasMaxLength(50);
            entity.Property(e => e.ComponentName).HasMaxLength(100);

            entity.HasOne(d => d.PayrollEmployee).WithMany(p => p.PayrollDeductions)
                .HasForeignKey(d => d.PayrollEmployeeId)
                .HasConstraintName("PayrollDeductions_PayrollEmployeeId_fkey");
        });

        modelBuilder.Entity<PayrollEarning>(entity =>
        {
            entity.HasKey(e => e.PayrollEarningId).HasName("PayrollEarnings_pkey");

            entity.Property(e => e.Amount).HasPrecision(12, 2);
            entity.Property(e => e.ComponentCode).HasMaxLength(50);
            entity.Property(e => e.ComponentName).HasMaxLength(100);

            entity.HasOne(d => d.PayrollEmployee).WithMany(p => p.PayrollEarnings)
                .HasForeignKey(d => d.PayrollEmployeeId)
                .HasConstraintName("PayrollEarnings_PayrollEmployeeId_fkey");
        });

        modelBuilder.Entity<PayrollEmployee>(entity =>
        {
            entity.HasKey(e => e.PayrollEmployeeId).HasName("PayrollEmployee_pkey");

            entity.ToTable("PayrollEmployee");

            entity.HasIndex(e => new { e.PayrollRunId, e.UserId }, "PayrollEmployee_PayrollRunId_UserId_key").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Gross).HasPrecision(12, 2);
            entity.Property(e => e.Lopdays)
                .HasPrecision(12, 2)
                .HasColumnName("LOPDays");
            entity.Property(e => e.NetPay).HasPrecision(12, 2);
            entity.Property(e => e.PayDays).HasPrecision(12, 2);
            entity.Property(e => e.TotalDays).HasPrecision(12, 2);
            entity.Property(e => e.TotalDeductions).HasPrecision(12, 2);
            entity.Property(e => e.TotalEarnings).HasPrecision(12, 2);

            entity.HasOne(d => d.PayrollRun).WithMany(p => p.PayrollEmployees)
                .HasForeignKey(d => d.PayrollRunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PayrollEmployee_PayrollRunId_fkey");
        });

        modelBuilder.Entity<PayrollRun>(entity =>
        {
            entity.HasKey(e => e.PayrollRunId).HasName("PayrollRun_pkey");

            entity.ToTable("PayrollRun");

            entity.HasIndex(e => new { e.CompanyId, e.Month, e.Year }, "PayrollRun_CompanyId_Month_Year_key").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.RunDate)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Draft'::character varying");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("Permissions_pkey");

            entity.HasIndex(e => e.ModuleId, "IX_Permissions_ModuleId");

            entity.HasIndex(e => e.PermissionName, "Permissions_PermissionName_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PermissionName).HasMaxLength(200);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PermissionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Permissions_CreatedBy");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PermissionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Permissions_EditedBy");

            entity.HasOne(d => d.Module).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.ModuleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Permissions_PermissionModules");
        });

        modelBuilder.Entity<PermissionModule>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasName("PermissionModules_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModuleName).HasMaxLength(150);
        });

        modelBuilder.Entity<PersonalDatum>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PersonalData_pkey");

            entity.HasIndex(e => e.UserId, "idx_personal_user");

            entity.Property(e => e.PersonalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AlternateContactNumber).HasMaxLength(20);
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CountryOfBirth).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.DomicileState).HasMaxLength(50);
            entity.Property(e => e.EmergencyContactName).HasMaxLength(100);
            entity.Property(e => e.EmergencyContactNumber).HasMaxLength(20);
            entity.Property(e => e.HighQualification).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.OfficialEmail).HasMaxLength(200);
            entity.Property(e => e.PersonalEmail).HasMaxLength(200);
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(20);
            entity.Property(e => e.ShortName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PersonalDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_personal_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PersonalDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_personal_editedby");

            entity.HasOne(d => d.User).WithMany(p => p.PersonalDatumUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_personal_user");
        });

        modelBuilder.Entity<PostofferApproval>(entity =>
        {
            entity.HasKey(e => e.PostofferApprovalId).HasName("PostofferApproval_pkey");

            entity.ToTable("PostofferApproval");

            entity.Property(e => e.PostofferApprovalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Comments).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PostofferApprovalCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PostofferApproval_CreatedBy_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PostofferApprovalEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PostofferApproval_EditedBy_fkey");

            entity.HasOne(d => d.PostofferEmpDoc).WithMany(p => p.PostofferApprovals)
                .HasForeignKey(d => d.PostofferEmpDocId)
                .HasConstraintName("PostofferApproval_PostofferEmpDocId_fkey");

            entity.HasOne(d => d.Reason).WithMany(p => p.PostofferApprovals)
                .HasForeignKey(d => d.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PostofferApproval_ReasonId_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.PostofferApprovals)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PostofferApproval_StatusId_fkey");
        });

        modelBuilder.Entity<PostofferEmployeeDocument>(entity =>
        {
            entity.HasKey(e => e.PostofferEmpDocId).HasName("PostofferEmployeeDocuments_pkey");

            entity.Property(e => e.PostofferEmpDocId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PostofferEmployeeDocumentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_postoffer_employee_document_createby");

            entity.HasOne(d => d.DocStatus).WithMany(p => p.PostofferEmployeeDocuments)
                .HasForeignKey(d => d.DocStatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PostofferEmployeeDocuments_DocStatusId_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PostofferEmployeeDocumentEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_postoffer_employee_documents_editby");

            entity.HasOne(d => d.PreofferCompanyDoc).WithMany(p => p.PostofferEmployeeDocuments)
                .HasForeignKey(d => d.PreofferCompanyDocId)
                .HasConstraintName("PostofferEmployeeDocuments_PostofferCompanyDocId_fkey");

            entity.HasOne(d => d.Reason).WithMany(p => p.PostofferEmployeeDocuments)
                .HasForeignKey(d => d.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PostofferEmployeeDocuments_ReasonId_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.PostofferEmployeeDocumentUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_postoffer_employee_documents_userid");
        });

        modelBuilder.Entity<PreofferApproval>(entity =>
        {
            entity.HasKey(e => e.PreofferApprovalId).HasName("PreofferApproval_pkey");

            entity.ToTable("PreofferApproval");

            entity.HasIndex(e => e.PreofferEmpDocId, "idx_preoffer_approval_empdoc");

            entity.HasIndex(e => e.StatusId, "idx_preoffer_approval_status");

            entity.Property(e => e.PreofferApprovalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Comments).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PreofferApprovalCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferApproval_CreatedBy_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PreofferApprovalEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferApproval_EditedBy_fkey");

            entity.HasOne(d => d.PreofferEmpDoc).WithMany(p => p.PreofferApprovals)
                .HasForeignKey(d => d.PreofferEmpDocId)
                .HasConstraintName("PreofferApproval_PreofferEmpDocId_fkey");

            entity.HasOne(d => d.Reason).WithMany(p => p.PreofferApprovals)
                .HasForeignKey(d => d.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferApproval_ReasonId_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.PreofferApprovals)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferApproval_ApprovalStatusId_fkey");
        });

        modelBuilder.Entity<PreofferCompanyDocument>(entity =>
        {
            entity.HasKey(e => e.PreofferCompanyDocId).HasName("PreofferCompanyDocuments_pkey");

            entity.HasIndex(e => e.CompanyId, "idx_company_docs_company");

            entity.HasIndex(e => e.DocumentTypeId, "idx_company_docs_doctype");

            entity.Property(e => e.PreofferCompanyDocId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.PreofferCompanyDocuments)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("PreofferCompanyDocuments_CompanyId_fkey");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PreofferCompanyDocumentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferCompanyDocuments_CreatedBy_fkey");

            entity.HasOne(d => d.DocumentType).WithMany(p => p.PreofferCompanyDocuments)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("PreofferCompanyDocuments_DocumentTypeId_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PreofferCompanyDocumentEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferCompanyDocuments_EditedBy_fkey");

            entity.HasOne(d => d.Reason).WithMany(p => p.PreofferCompanyDocuments)
                .HasForeignKey(d => d.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferCompanyDocuments_ReasonId_fkey");
        });

        modelBuilder.Entity<PreofferEmployeeDetail>(entity =>
        {
            entity.HasKey(e => e.PreofferEmpDetailId).HasName("PreofferEmployeeDetail_pkey");

            entity.ToTable("PreofferEmployeeDetail");

            entity.HasIndex(e => e.GradeId, "fki_fk_preofferemployeedetail_employeegrade");

            entity.HasIndex(e => e.TempUserId, "fki_fk_preofferemployeedetail_tempuser");

            entity.Property(e => e.PreofferEmpDetailId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AnnualCtc).HasColumnName("AnnualCTC");
            entity.Property(e => e.CandidateName).HasMaxLength(250);
            entity.Property(e => e.Doj).HasColumnName("DOJ");
            entity.Property(e => e.Esi).HasColumnName("ESI");
            entity.Property(e => e.HasEsi).HasColumnName("HasESI");
            entity.Property(e => e.Hra).HasColumnName("HRA");
            entity.Property(e => e.PayFrequency).HasMaxLength(100);
            entity.Property(e => e.SplitMethod).HasMaxLength(100);

            entity.HasOne(d => d.Grade).WithMany(p => p.PreofferEmployeeDetails)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_preofferemployeedetail_employeegrade");

            entity.HasOne(d => d.TempUser).WithMany(p => p.PreofferEmployeeDetails)
                .HasForeignKey(d => d.TempUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_preofferemployeedetail_tempuser");
        });

        modelBuilder.Entity<PreofferEmployeeDocument>(entity =>
        {
            entity.HasKey(e => e.PreofferEmpDocId).HasName("PreofferEmployeeDocuments_pkey");

            entity.HasIndex(e => e.CreatedBy, "fki_fk_preoffer_employee_document_createby");

            entity.HasIndex(e => e.EditedBy, "fki_fk_preoffer_employee_documents_editby");

            entity.HasIndex(e => e.UserId, "fki_p");

            entity.HasIndex(e => e.PreofferCompanyDocId, "idx_emp_docs_companydoc");

            entity.HasIndex(e => e.UserId, "idx_emp_docs_user");

            entity.HasIndex(e => e.DocStatusId, "idx_preoffer_empdocs_status");

            entity.Property(e => e.PreofferEmpDocId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PreofferEmployeeDocumentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_preoffer_employee_document_createby");

            entity.HasOne(d => d.DocStatus).WithMany(p => p.PreofferEmployeeDocuments)
                .HasForeignKey(d => d.DocStatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferEmployeeDocuments_DocStatusId_fkey");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PreofferEmployeeDocumentEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_preoffer_employee_documents_editby");

            entity.HasOne(d => d.PreofferCompanyDoc).WithMany(p => p.PreofferEmployeeDocuments)
                .HasForeignKey(d => d.PreofferCompanyDocId)
                .HasConstraintName("PreofferEmployeeDocuments_PreofferCompanyDocId_fkey");

            entity.HasOne(d => d.Reason).WithMany(p => p.PreofferEmployeeDocuments)
                .HasForeignKey(d => d.ReasonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("PreofferEmployeeDocuments_ReasonId_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.PreofferEmployeeDocumentUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_preoffer_employee_documents_userid");
        });

        modelBuilder.Entity<PreofferTemplate>(entity =>
        {
            entity.HasKey(e => e.PreofferId).HasName("PreofferTemplate_pkey");

            entity.ToTable("PreofferTemplate");

            entity.HasOne(d => d.Branch).WithMany(p => p.PreofferTemplates)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PreofferTemplate_Branch");

            entity.HasOne(d => d.Company).WithMany(p => p.PreofferTemplates)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PreofferTemplate_Company");
        });

        modelBuilder.Entity<PreviousEmployment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PreviousEmployment_pkey");

            entity.ToTable("PreviousEmployment");

            entity.Property(e => e.CompanyName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.FunctionalArea).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.Others).HasMaxLength(250);
            entity.Property(e => e.StatusId).HasDefaultValue(3);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PreviousEmploymentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_prevemp_createdby");

            entity.HasOne(d => d.Designation).WithMany(p => p.PreviousEmployments)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_prevemp_designation");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PreviousEmploymentEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_prevemp_editedby");

            entity.HasOne(d => d.Role).WithMany(p => p.PreviousEmployments)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_prevemp_role");

            entity.HasOne(d => d.Status).WithMany(p => p.PreviousEmployments)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employeefamily_status");

            entity.HasOne(d => d.User).WithMany(p => p.PreviousEmploymentUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_prevemp_user");
        });

        modelBuilder.Entity<PunchModeMaster>(entity =>
        {
            entity.HasKey(e => e.PunchModeId).HasName("PunchModeMaster_pkey");

            entity.ToTable("PunchModeMaster");

            entity.HasIndex(e => e.CreatedBy, "IX_PunchModeMaster_CreatedBy");

            entity.HasIndex(e => e.EditedBy, "IX_PunchModeMaster_EditedBy");

            entity.HasIndex(e => e.PunchModeCode, "PunchModeMaster_PunchModeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PunchModeCode).HasMaxLength(30);
            entity.Property(e => e.PunchModeName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PunchModeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PunchModeMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<PunchTypeMaster>(entity =>
        {
            entity.HasKey(e => e.PunchTypeId).HasName("PunchTypeMaster_pkey");

            entity.ToTable("PunchTypeMaster");

            entity.HasIndex(e => e.CreatedBy, "IX_PunchTypeMaster_CreatedBy");

            entity.HasIndex(e => e.EditedBy, "IX_PunchTypeMaster_EditedBy");

            entity.HasIndex(e => e.PunchTypeCode, "PunchTypeMaster_PunchTypeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PunchTypeCode).HasMaxLength(20);
            entity.Property(e => e.PunchTypeName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PunchTypeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PunchTypeMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<QuarterMaster>(entity =>
        {
            entity.HasKey(e => e.Qid).HasName("QuarterMaster_pkey");

            entity.ToTable("QuarterMaster");

            entity.Property(e => e.Qid).HasColumnName("QId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EndMonth).HasMaxLength(20);
            entity.Property(e => e.FromMonth).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.QuarterMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_quartermaster_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.QuarterMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_quartermaster_createdby");

            entity.HasOne(d => d.Cycle).WithMany(p => p.QuarterMasters)
                .HasForeignKey(d => d.CycleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_quartermaster_cycle");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.QuarterMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_quartermaster_editedby");
        });

        modelBuilder.Entity<QuarterlyGoal>(entity =>
        {
            entity.HasKey(e => e.GoalId).HasName("QuarterlyGoals_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.GoalTitle).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Qid).HasColumnName("QId");
            entity.Property(e => e.YearRange).HasMaxLength(20);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.QuarterlyGoalCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_quarterlygoals_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.QuarterlyGoalEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_quarterlygoals_editedby");

            entity.HasOne(d => d.QidNavigation).WithMany(p => p.QuarterlyGoals)
                .HasForeignKey(d => d.Qid)
                .HasConstraintName("fk_quarterlygoals_quarter");
        });

        modelBuilder.Entity<QuarterlyReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("QuarterlyReviews_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Qid).HasColumnName("QId");
            entity.Property(e => e.ReviewTitle).HasMaxLength(255);
            entity.Property(e => e.YearRange).HasMaxLength(20);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.QuarterlyReviewCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_quarterlyreviews_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.QuarterlyReviewEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_quarterlyreviews_editedby");

            entity.HasOne(d => d.QidNavigation).WithMany(p => p.QuarterlyReviews)
                .HasForeignKey(d => d.Qid)
                .HasConstraintName("fk_quarterlyreviews_quartermaster");
        });

        modelBuilder.Entity<QuarterlyReviewOutcome>(entity =>
        {
            entity.HasKey(e => e.OutcomeId).HasName("QuarterlyReviewOutcome_pkey");

            entity.ToTable("QuarterlyReviewOutcome");

            entity.HasIndex(e => new { e.QuarterlyReviewId, e.UserId }, "uq_active_outcome")
                .IsUnique()
                .HasFilter("(\"IsActive\" = true)");

            entity.Property(e => e.CategoryName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PerformanceScore).HasPrecision(5, 2);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.QuarterlyReviewOutcomeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_outcome_createdby");

            entity.HasOne(d => d.NineBox).WithMany(p => p.QuarterlyReviewOutcomes)
                .HasForeignKey(d => d.NineBoxId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_outcome_ninebox");

            entity.HasOne(d => d.QuarterlyReview).WithMany(p => p.QuarterlyReviewOutcomes)
                .HasForeignKey(d => d.QuarterlyReviewId)
                .HasConstraintName("fk_outcome_review");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.QuarterlyReviewOutcomeUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("fk_outcome_updatedby");

            entity.HasOne(d => d.User).WithMany(p => p.QuarterlyReviewOutcomeUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_outcome_user");
        });

        modelBuilder.Entity<QuarterlyReviewPotentialInput>(entity =>
        {
            entity.HasKey(e => e.PotentialId).HasName("QuarterlyReviewPotentialInput_pkey");

            entity.ToTable("QuarterlyReviewPotentialInput");

            entity.HasIndex(e => new { e.QuarterlyReviewId, e.UserId }, "uq_active_potential")
                .IsUnique()
                .HasFilter("(\"IsActive\" = true)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.QuarterlyReviewPotentialInputCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_potential_createdby");

            entity.HasOne(d => d.Manager).WithMany(p => p.QuarterlyReviewPotentialInputManagers)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_potential_manager");

            entity.HasOne(d => d.QuarterlyReview).WithMany(p => p.QuarterlyReviewPotentialInputs)
                .HasForeignKey(d => d.QuarterlyReviewId)
                .HasConstraintName("fk_potential_review");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.QuarterlyReviewPotentialInputUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("fk_potential_updatedby");

            entity.HasOne(d => d.User).WithMany(p => p.QuarterlyReviewPotentialInputUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_potential_user");
        });

        modelBuilder.Entity<RatingDefinition>(entity =>
        {
            entity.HasKey(e => e.RatingId).HasName("RatingDefinitions_pkey");

            entity.HasIndex(e => e.CreatedBy, "idx_ratingdefinitions_createdby");

            entity.Property(e => e.RatingId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RatingName).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RatingDefinitionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ratingdefinitions_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.RatingDefinitionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_ratingdefinitions_editedby");
        });

        modelBuilder.Entity<RegularizationTypeMaster>(entity =>
        {
            entity.HasKey(e => e.RegularizationTypeId).HasName("RegularizationTypeMaster_pkey");

            entity.ToTable("RegularizationTypeMaster");

            entity.HasIndex(e => e.CreatedBy, "IX_RegularizationTypeMaster_CreatedBy");

            entity.HasIndex(e => e.EditedBy, "IX_RegularizationTypeMaster_EditedBy");

            entity.HasIndex(e => e.RegularizationTypeCode, "RegularizationTypeMaster_RegularizationTypeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RegularizationTypeCode).HasMaxLength(40);
            entity.Property(e => e.RegularizationTypeName).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RegularizationTypeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.RegularizationTypeMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RelocationAllowance>(entity =>
        {
            entity.HasKey(e => e.RelocationAllowancesId).HasName("RelocationAllowances_pkey");

            entity.Property(e => e.RelocationAllowancesId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.BillNo).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DocumentUrl).HasMaxLength(500);
            entity.Property(e => e.HrmanagerApprovedAt).HasColumnName("HRManagerApprovedAt");
            entity.Property(e => e.HrmanagerApprovedBy).HasColumnName("HRManagerApprovedBy");
            entity.Property(e => e.HrmanagerStatusId).HasColumnName("HRManagerStatusId");
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

            entity.HasOne(d => d.Branch).WithMany(p => p.RelocationAllowances)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.RelocationAllowances)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RelocationAllowanceCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.RelocationAllowanceEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_reimbursement_editedby");

            entity.HasOne(d => d.FinanceApprovedByNavigation).WithMany(p => p.RelocationAllowanceFinanceApprovedByNavigations)
                .HasForeignKey(d => d.FinanceApprovedBy)
                .HasConstraintName("fk_finance_approvedby");

            entity.HasOne(d => d.FinanceStatus).WithMany(p => p.RelocationAllowanceFinanceStatuses)
                .HasForeignKey(d => d.FinanceStatusId)
                .HasConstraintName("fk_reimbursement_financestatusid");

            entity.HasOne(d => d.HrmanagerApprovedByNavigation).WithMany(p => p.RelocationAllowanceHrmanagerApprovedByNavigations)
                .HasForeignKey(d => d.HrmanagerApprovedBy)
                .HasConstraintName("fk_hr_manager_approvedby");

            entity.HasOne(d => d.HrmanagerStatus).WithMany(p => p.RelocationAllowanceHrmanagerStatuses)
                .HasForeignKey(d => d.HrmanagerStatusId)
                .HasConstraintName("fk_reimbursement_hrmanagerstatusid");

            entity.HasOne(d => d.ReportingHeadApprovedByNavigation).WithMany(p => p.RelocationAllowanceReportingHeadApprovedByNavigations)
                .HasForeignKey(d => d.ReportingHeadApprovedBy)
                .HasConstraintName("fk_reporting_head_approvedby");

            entity.HasOne(d => d.ReportingHeadStatus).WithMany(p => p.RelocationAllowanceReportingHeadStatuses)
                .HasForeignKey(d => d.ReportingHeadStatusId)
                .HasConstraintName("fk_reimbursement_reportingheadstatusid");

            entity.HasOne(d => d.Status).WithMany(p => p.RelocationAllowanceStatuses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_statusid");

            entity.HasOne(d => d.User).WithMany(p => p.RelocationAllowanceUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_user");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("Role_pkey");

            entity.ToTable("Role");

            entity.Property(e => e.RoleId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleName).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.Roles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_role_company");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.RolePermissionId).HasName("RolePermissions_pkey");

            entity.HasIndex(e => new { e.RoleId, e.PermissionId }, "RolePermissions_RoleId_PermissionId_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RolePermissionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RolePermissions_CreatedBy");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.RolePermissionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_RolePermissions_EditedBy");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("FK_RolePermissions_Permission");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_RolePermissions_Role");
        });

        modelBuilder.Entity<SalaryBreakUp>(entity =>
        {
            entity.HasKey(e => e.SalaryBreakUpId).HasName("pk_salarybreakup_id");

            entity.ToTable("SalaryBreakUp");

            entity.Property(e => e.SalaryBreakUpId).UseIdentityAlwaysColumn();
            entity.Property(e => e.AnnualCtc).HasColumnName("AnnualCTC");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.Esi).HasColumnName("ESI");
            entity.Property(e => e.Esiemployee).HasColumnName("ESIEmployee");
            entity.Property(e => e.FinancialYearStartMonth).HasDefaultValue((short)4);
            entity.Property(e => e.Hra).HasColumnName("HRA");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SalaryBreakUpCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_salarybreakup_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.SalaryBreakUpEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_salarybreakup_editedby");

            entity.HasOne(d => d.TempUser).WithMany(p => p.SalaryBreakUps)
                .HasForeignKey(d => d.TempUserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_salarybreakup_tempuser");

            entity.HasOne(d => d.User).WithMany(p => p.SalaryBreakUpUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_salarybreakup_user");
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("Shifts_pkey");

            entity.ToTable("Shift");

            entity.Property(e => e.ShiftId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CrossMidnight).HasDefaultValue(false);
            entity.Property(e => e.EndTime).HasPrecision(4, 2);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftCode).HasMaxLength(30);
            entity.Property(e => e.ShiftName).HasMaxLength(100);
            entity.Property(e => e.ShiftTypeId).HasDefaultValue(1);
            entity.Property(e => e.StartTime).HasPrecision(4, 2);

            entity.HasOne(d => d.Company).WithMany(p => p.Shifts)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_shift_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ShiftCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_shift_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.ShiftEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_shift_editedby");

            entity.HasOne(d => d.ShiftType).WithMany(p => p.Shifts)
                .HasForeignKey(d => d.ShiftTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_shift_shifttype");
        });

        modelBuilder.Entity<ShiftAllowance>(entity =>
        {
            entity.HasKey(e => e.ShiftAllowancesId).HasName("ShiftAllowances_pkey");

            entity.Property(e => e.ShiftAllowancesId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DocumentUrl).HasMaxLength(500);
            entity.Property(e => e.HrmanagerApprovedAt).HasColumnName("HRManagerApprovedAt");
            entity.Property(e => e.HrmanagerApprovedBy).HasColumnName("HRManagerApprovedBy");
            entity.Property(e => e.HrmanagerStatusId).HasColumnName("HRManagerStatusId");
            entity.Property(e => e.Period).HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

            entity.HasOne(d => d.Branch).WithMany(p => p.ShiftAllowances)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.ShiftAllowances)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ShiftAllowanceCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.ShiftAllowanceEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_reimbursement_editedby");

            entity.HasOne(d => d.FinanceApprovedByNavigation).WithMany(p => p.ShiftAllowanceFinanceApprovedByNavigations)
                .HasForeignKey(d => d.FinanceApprovedBy)
                .HasConstraintName("fk_finance_approvedby");

            entity.HasOne(d => d.FinanceStatus).WithMany(p => p.ShiftAllowanceFinanceStatuses)
                .HasForeignKey(d => d.FinanceStatusId)
                .HasConstraintName("fk_reimbursement_financestatusid");

            entity.HasOne(d => d.HrmanagerApprovedByNavigation).WithMany(p => p.ShiftAllowanceHrmanagerApprovedByNavigations)
                .HasForeignKey(d => d.HrmanagerApprovedBy)
                .HasConstraintName("fk_hr_manager_approvedby");

            entity.HasOne(d => d.HrmanagerStatus).WithMany(p => p.ShiftAllowanceHrmanagerStatuses)
                .HasForeignKey(d => d.HrmanagerStatusId)
                .HasConstraintName("fk_reimbursement_hrmanagerstatusid");

            entity.HasOne(d => d.ReportingHeadApprovedByNavigation).WithMany(p => p.ShiftAllowanceReportingHeadApprovedByNavigations)
                .HasForeignKey(d => d.ReportingHeadApprovedBy)
                .HasConstraintName("fk_reporting_head_approvedby");

            entity.HasOne(d => d.ReportingHeadStatus).WithMany(p => p.ShiftAllowanceReportingHeadStatuses)
                .HasForeignKey(d => d.ReportingHeadStatusId)
                .HasConstraintName("fk_reimbursement_reportingheadstatusid");

            entity.HasOne(d => d.Status).WithMany(p => p.ShiftAllowanceStatuses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_statusid");

            entity.HasOne(d => d.User).WithMany(p => p.ShiftAllowanceUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reimbursement_user");
        });

        modelBuilder.Entity<ShiftChangeRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("ShiftChangeRequest_pkey");

            entity.ToTable("ShiftChangeRequest");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pending'::character varying");

            entity.HasOne(d => d.Branch).WithMany(p => p.ShiftChangeRequests)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ShiftChangeRequest_BranchId_fkey");

            entity.HasOne(d => d.Company).WithMany(p => p.ShiftChangeRequests)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ShiftChangeRequest_CompanyId_fkey");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ShiftChangeRequestCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ShiftChangeRequest_CreatedBy_fkey");

            entity.HasOne(d => d.CurrentShift).WithMany(p => p.ShiftChangeRequestCurrentShifts)
                .HasForeignKey(d => d.CurrentShiftId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ShiftChangeRequest_CurrentShiftId_fkey");

            entity.HasOne(d => d.RequestedShift).WithMany(p => p.ShiftChangeRequestRequestedShifts)
                .HasForeignKey(d => d.RequestedShiftId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ShiftChangeRequest_RequestedShiftId_fkey");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ShiftChangeRequestUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("ShiftChangeRequest_UpdatedBy_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.ShiftChangeRequestUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ShiftChangeRequest_UserId_fkey");
        });

        modelBuilder.Entity<ShiftType>(entity =>
        {
            entity.HasKey(e => e.ShiftTypeId).HasName("ShiftType_pkey");

            entity.ToTable("ShiftType");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftTypeName).HasMaxLength(200);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ShiftTypeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.ShiftTypeEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_editedby");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("State_pkey");

            entity.ToTable("State");

            entity.Property(e => e.StateId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StateName).HasMaxLength(50);

            entity.HasOne(d => d.Country).WithMany(p => p.States)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("fk_state_country");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.StateCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.StateEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("Status_pkey");

            entity.ToTable("Status");

            entity.Property(e => e.StatusId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StatusAction).HasMaxLength(50);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.TeamId).HasName("Teams_pkey");

            entity.Property(e => e.TeamId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TeamName).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.Teams)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_role_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TeamCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.Department).WithMany(p => p.Teams)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_team_department");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.TeamEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<TempUser>(entity =>
        {
            entity.HasKey(e => e.TempUserId).HasName("TempUsers_pkey");

            entity.HasIndex(e => e.EmployeeCode, "TempUsers_EmployeeCode_key").IsUnique();

            entity.HasIndex(e => e.CreatedBy, "fki_fk_tempuser_createdby");

            entity.HasIndex(e => e.RoleId, "fki_fk_tempuser_role");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.FirstLogin).HasDefaultValue(true);
            entity.Property(e => e.Gender)
                .HasMaxLength(20)
                .HasDefaultValueSql("'N/A'::character varying");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsConfirmed).HasDefaultValue(false);
            entity.Property(e => e.IsProbation).HasDefaultValue(true);
            entity.Property(e => e.UserName).HasMaxLength(150);

            entity.HasOne(d => d.Branch).WithMany(p => p.TempUsers)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("fk_tempuser_branch");

            entity.HasOne(d => d.Candidate).WithMany(p => p.TempUsers)
                .HasForeignKey(d => d.CandidateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tempusers_candidateid");

            entity.HasOne(d => d.Company).WithMany(p => p.TempUsers)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tempuser_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TempUsers)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tempuser_createdby");

            entity.HasOne(d => d.Department).WithMany(p => p.TempUsers)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("fk_tempuser_department");

            entity.HasOne(d => d.EmpType).WithMany(p => p.TempUsers)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("fk_tempuser_emptype");

            entity.HasOne(d => d.Role).WithMany(p => p.TempUsers)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_tempuser_role");
        });

        modelBuilder.Entity<TemplateMaster>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("TemplateMaster_pkey");

            entity.ToTable("TemplateMaster");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(255);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TemplateMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_template_createdby");

            entity.HasOne(d => d.TemplateType).WithMany(p => p.TemplateMasters)
                .HasForeignKey(d => d.TemplateTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_templatetype");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.TemplateMasterUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_template_updatedby");
        });

        modelBuilder.Entity<TemplateTypeMaster>(entity =>
        {
            entity.HasKey(e => e.TemplateTypeId).HasName("TemplateTypeMaster_pkey");

            entity.ToTable("TemplateTypeMaster");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(255);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TemplateTypeMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_templatetype_createdby");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.TemplateTypeMasterUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_templatetype_updatedby");
        });

        modelBuilder.Entity<TrainingProgramMaster>(entity =>
        {
            entity.HasKey(e => e.TrainingProgramId).HasName("TrainingProgramMaster_pkey");

            entity.ToTable("TrainingProgramMaster");

            entity.HasIndex(e => new { e.CompanyId, e.ProgramName }, "uq_trainingprogram_company_name").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ProgramName).HasMaxLength(255);
            entity.Property(e => e.ProgramType).HasMaxLength(100);

            entity.HasOne(d => d.Company).WithMany(p => p.TrainingProgramMasters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_trainingprogram_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TrainingProgramMasterCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trainingprogram_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.TrainingProgramMasterEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_trainingprogram_editedby");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("Users_pkey");

            entity.HasIndex(e => e.Email, "Users_Email_key").IsUnique();

            entity.HasIndex(e => e.BranchId, "idx_users_branch");

            entity.HasIndex(e => e.DepartmentId, "idx_users_department");

            entity.HasIndex(e => e.DesignationId, "idx_users_designation");

            entity.HasIndex(e => e.ReportingTo, "idx_users_reporting");

            entity.HasIndex(e => e.RoleId, "idx_users_role");

            entity.HasIndex(e => e.ShiftId, "idx_users_shift");

            entity.HasIndex(e => e.TeamId, "idx_users_team");

            entity.Property(e => e.UserId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.EmployeeCode).HasMaxLength(10);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsConfirmed).HasDefaultValue(false);
            entity.Property(e => e.IsProbation).HasDefaultValue(false);
            entity.Property(e => e.Password).HasMaxLength(200);
            entity.Property(e => e.PersonalEmail).HasMaxLength(200);
            entity.Property(e => e.ProfileImage).HasMaxLength(500);
            entity.Property(e => e.UserName).HasMaxLength(200);

            entity.HasOne(d => d.Branch).WithMany(p => p.Users)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_users_branch");

            entity.HasOne(d => d.Company).WithMany(p => p.Users)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InverseCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_createdby");

            entity.HasOne(d => d.Department).WithMany(p => p.Users)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_department");

            entity.HasOne(d => d.Designation).WithMany(p => p.Users)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_designation");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.InverseEditedByNavigation)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_editedby");

            entity.HasOne(d => d.EmpType).WithMany(p => p.Users)
                .HasForeignKey(d => d.EmpTypeId)
                .HasConstraintName("fk_users_emptype");

            entity.HasOne(d => d.Grade).WithMany(p => p.Users)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_grade");

            entity.HasOne(d => d.ReportingToNavigation).WithMany(p => p.InverseReportingToNavigation)
                .HasForeignKey(d => d.ReportingTo)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_reporting");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_users_role");

            entity.HasOne(d => d.Shift).WithMany(p => p.Users)
                .HasForeignKey(d => d.ShiftId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_shift");

            entity.HasOne(d => d.Team).WithMany(p => p.Users)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_team");

            entity.HasOne(d => d.TempUser).WithMany(p => p.Users)
                .HasForeignKey(d => d.TempUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_users_tempuser");
        });

        modelBuilder.Entity<UserAppraisalCycle>(entity =>
        {
            entity.HasKey(e => e.UserCycleId).HasName("UserAppraisalCycle_pkey");

            entity.ToTable("UserAppraisalCycle");

            entity.HasIndex(e => new { e.UserId, e.CycleId }, "uq_user_cycle")
                .IsUnique()
                .HasFilter("(\"IsActive\" = true)");

            entity.Property(e => e.UserCycleId).UseIdentityAlwaysColumn();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MappedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Cycle).WithMany(p => p.UserAppraisalCycles)
                .HasForeignKey(d => d.CycleId)
                .HasConstraintName("fk_usercycle_cycle");

            entity.HasOne(d => d.MappedByNavigation).WithMany(p => p.UserAppraisalCycleMappedByNavigations)
                .HasForeignKey(d => d.MappedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_usercycle_mappedby");

            entity.HasOne(d => d.User).WithMany(p => p.UserAppraisalCycleUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_usercycle_user");
        });

        modelBuilder.Entity<UserDevice>(entity =>
        {
            entity.HasKey(e => e.UserDeviceId).HasName("UserDevices_pkey");

            entity.HasIndex(e => new { e.UserId, e.CompanyId, e.BranchId }, "ix_userdevices_user_company_branch");

            entity.HasIndex(e => e.FcmToken, "ux_userdevices_token").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.DeviceType).WithMany(p => p.UserDevices)
                .HasForeignKey(d => d.DeviceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("UserDevices_DeviceTypeId_fkey");
        });

        modelBuilder.Entity<VwCaptureAttendance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_CaptureAttendance");

            entity.Property(e => e.AssignedShiftName).HasMaxLength(100);
            entity.Property(e => e.AttendanceStatus).HasMaxLength(30);
            entity.Property(e => e.AttendanceStatusCode).HasMaxLength(10);
            entity.Property(e => e.BranchName).HasMaxLength(50);
            entity.Property(e => e.BreakHours).HasPrecision(5, 2);
            entity.Property(e => e.CompanyName).HasMaxLength(50);
            entity.Property(e => e.DefaultShiftName).HasMaxLength(100);
            entity.Property(e => e.DepartmentName).HasMaxLength(50);
            entity.Property(e => e.DesignationName).HasMaxLength(50);
            entity.Property(e => e.DivisionName).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.EmpTypeName).HasMaxLength(50);
            entity.Property(e => e.EmployeeCode).HasMaxLength(10);
            entity.Property(e => e.FirstHalfStatusCode).HasMaxLength(30);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.LeaveTypeName).HasMaxLength(50);
            entity.Property(e => e.PersonalEmail).HasMaxLength(200);
            entity.Property(e => e.RegularizationStatus).HasColumnType("character varying");
            entity.Property(e => e.ReportingManager).HasMaxLength(200);
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.SecondHalfStatusCode).HasMaxLength(30);
            entity.Property(e => e.TotalHours).HasPrecision(5, 2);
            entity.Property(e => e.UserName).HasMaxLength(200);
            entity.Property(e => e.WorkingHours).HasPrecision(5, 2);
        });

        modelBuilder.Entity<VwWhatsNew>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_whats_new");

            entity.Property(e => e.Designation)
                .HasMaxLength(50)
                .HasColumnName("designation");
            entity.Property(e => e.Eventdata).HasColumnName("eventdata");
            entity.Property(e => e.ExtraInfo).HasColumnName("extra_info");
            entity.Property(e => e.ProfileImage).HasMaxLength(500);
            entity.Property(e => e.Section).HasColumnName("section");
            entity.Property(e => e.UserName).HasColumnType("character varying");
        });

        modelBuilder.Entity<WfhBalance>(entity =>
        {
            entity.HasKey(e => e.WfhBalanceId).HasName("WfhBalance_pkey");

            entity.ToTable("WfhBalance");

            entity.HasIndex(e => new { e.EmpId, e.Year, e.Month }, "uq_wfhbalance_emp_year_month").IsUnique();

            entity.Property(e => e.WfhBalanceId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Balance).HasPrecision(4, 1);
            entity.Property(e => e.LastUpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.WfhUsedInMonth).HasPrecision(5, 2);
            entity.Property(e => e.WfhUsedInYear).HasPrecision(5, 2);

            entity.HasOne(d => d.Audit).WithMany(p => p.WfhBalances)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_wfhbalance_audit");

            entity.HasOne(d => d.Emp).WithMany(p => p.WfhBalances)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("fk_wfhbalance_user");
        });

        modelBuilder.Entity<WfhPolicy>(entity =>
        {
            entity.HasKey(e => e.WfhPolicyId).HasName("WfhPolicy_pkey");

            entity.ToTable("WfhPolicy");

            entity.Property(e => e.WfhPolicyId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EffectiveFrom).HasDefaultValueSql("CURRENT_DATE");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RequiresManagerApproval).HasDefaultValue(true);
            entity.Property(e => e.WfhPolicyName).HasMaxLength(200);

            entity.HasOne(d => d.Audit).WithMany(p => p.WfhPolicies)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_wfhpolicy_audit");

            entity.HasOne(d => d.Company).WithMany(p => p.WfhPolicies)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_wfhpolicy_companyid");

            entity.HasOne(d => d.Grade).WithMany(p => p.WfhPolicies)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wfhpolicy_grade");
        });

        modelBuilder.Entity<WfhTransaction>(entity =>
        {
            entity.HasKey(e => e.WfhTransactionId).HasName("WfhTransactions_pkey");

            entity.Property(e => e.WfhTransactionId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EmergencyContact)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsMedical).HasDefaultValue(false);
            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.NumberOfDays).HasPrecision(4, 1);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.WfhReason).HasMaxLength(200);
            entity.Property(e => e.WfhReasonDocument).HasMaxLength(500);

            entity.HasOne(d => d.Audit).WithMany(p => p.WfhTransactions)
                .HasForeignKey(d => d.AuditId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_leavetransactions_audit");

            entity.HasOne(d => d.Emp).WithMany(p => p.WfhTransactionEmps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("fk_wfhtransactions_user");

            entity.HasOne(d => d.StatusChangedByNavigation).WithMany(p => p.WfhTransactionStatusChangedByNavigations)
                .HasForeignKey(d => d.StatusChangedBy)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_wfhtransactions_statuschangedby");
        });

        modelBuilder.Entity<PendingApprovalDto>().HasNoKey();

        modelBuilder.Entity<AttendanceSummaryDto>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<LateEarlyReportRawDto>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<WorkforceSignOffComment>(entity =>
        {
            entity.HasKey(e => e.SignOffId).HasName("WorkforceSignOffComment_pkey");

            entity.ToTable("WorkforceSignOffComment");

            entity.HasIndex(e => e.QuarterlyReviewId, "idx_signoff_quarterly");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.QuarterlyReview).WithMany(p => p.WorkforceSignOffComments)
                .HasForeignKey(d => d.QuarterlyReviewId)
                .HasConstraintName("fk_signoff_quarter");

            entity.HasOne(d => d.User).WithMany(p => p.WorkforceSignOffComments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_signoff_user");
        });
        modelBuilder.HasSequence("Reason_ReasonId_seq");
        modelBuilder.HasSequence("reimbursement_approval_id_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
