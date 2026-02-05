using HRMS_Application.Configuration.Options;
using HRMS_Application.Interfaces;
using HRMS_Application.Interfaces.AadharApproval;
using HRMS_Application.Interfaces.Approvals;
using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.CompanyBranchWithAddress;
using HRMS_Application.Interfaces.CompanyConfiguration;
using HRMS_Application.Interfaces.CostCenter;
using HRMS_Application.Interfaces.Dashboard;
using HRMS_Application.Interfaces.Email;
using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Application.Services.EmployeeOffboarding;
using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.HierarchyChart;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.IIntervals;
using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Master;
using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.Metadata;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Application.Interfaces.Payroll;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Application.Interfaces.QuarterMasterService;
using HRMS_Application.Interfaces.AppraisalCycle;
using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Application.Interfaces.Reports;
using HRMS_Application.Interfaces.Scheduler;
using HRMS_Application.Interfaces.Shared;
using HRMS_Application.Interfaces.StatusService;
using HRMS_Application.Interfaces.StatutoryReport;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.Template;
using HRMS_Application.Interfaces.TemplateType;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Application.Interfaces.UserManagement.CoreSkillsService;
using HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService;
using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;
using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;
using HRMS_Application.Interfaces.UserManagement.IdentificationDetail;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Application.Interfaces.Utility;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Application.Interfaces.AnnualReview;
using HRMS_Application.Interfaces.AnnualReview.Masters;
using HRMS_Application.Interfaces.AnnualReview.Masters;
using HRMS_Application.Services;
using HRMS_Application.Services.AadharApproval;
using HRMS_Application.Services.Approvals;
using HRMS_Application.Services.AssignShiftUser;
using HRMS_Application.Services.Attendance;
using HRMS_Application.Services.Auth;
using HRMS_Application.Services.BackgroundService;
using HRMS_Application.Services.CompanyBranchWithAddress;
using HRMS_Application.Services.CompanyConfiguration;
using HRMS_Application.Services.CompanyService;
using HRMS_Application.Services.CostCenter;
using HRMS_Application.Services.Dashboard;
using HRMS_Application.Services.Email;
using HRMS_Application.Services.EmployeeOffboarding;
using HRMS_Application.Services.Events;
using HRMS_Application.Services.FileUploadService;
using HRMS_Application.Services.HierarchyChart;
using HRMS_Application.Services.HolidayService;
using HRMS_Application.Services.Intervals;
using HRMS_Application.Services.KnowledgeBase;
using HRMS_Application.Services.LeaveManagement;
using HRMS_Application.Services.Master;
using HRMS_Application.Services.Masters;
using HRMS_Application.Services.Metadata;
using HRMS_Application.Services.MRF;
using HRMS_Application.Services.Notifications;
using HRMS_Application.Services.OnboardingMangement;
using HRMS_Application.Services.Payroll;
using HRMS_Application.Services.Permissions;
using HRMS_Application.Services.QuarterlyGoalsReview;
using HRMS_Application.Services.QuarterMasterService;
using HRMS_Application.Services.AppraisalCycle;
using HRMS_Application.Services.Reimbursement;
using HRMS_Application.Services.Reports;
using HRMS_Application.Services.Scheduler;
using HRMS_Application.Services.Shared;
using HRMS_Application.Services.StatusService;
using HRMS_Application.Services.StatutoryReport;
using HRMS_Application.Services.TalentAcquisition;
using HRMS_Application.Services.Template;
using HRMS_Application.Services.TemplateType;
using HRMS_Application.Services.UserManagement;
using HRMS_Application.Services.UserManagement.CertificationCourse;
using HRMS_Application.Services.UserManagement.CoreSkillsService;
using HRMS_Application.Services.UserManagement.EmployeeAchievementService;
using HRMS_Application.Services.UserManagement.EmployeeBankInfoService;
using HRMS_Application.Services.UserManagement.EmployeeReferenceService;
using HRMS_Application.Services.UserManagement.Identification;
using HRMS_Application.Services.UserOnboarding;
using HRMS_Application.Services.Utility;
using HRMS_Application.Services.WFHManagement;
using HRMS_Application.Services.AnnualReview.Masters;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces;
using HRMS_Infrastructure.Interfaces.AadharApproval;
using HRMS_Infrastructure.Interfaces.Approvals;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Auth;
using HRMS_Infrastructure.Interfaces.Biometric;
using HRMS_Infrastructure.Interfaces.CompanyBranchWithAddressRepository;
using HRMS_Infrastructure.Interfaces.CompanyConfiguration;
using HRMS_Infrastructure.Interfaces.CostCenter;
using HRMS_Infrastructure.Interfaces.Dashboard;
using HRMS_Infrastructure.Interfaces.Email;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.Event;
using HRMS_Infrastructure.Interfaces.FileUploadRepository;
using HRMS_Infrastructure.Interfaces.HierarchyChart;
using HRMS_Infrastructure.Interfaces.HolidayRepository;
using HRMS_Infrastructure.Interfaces.HrMsAppMetadataRepository;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using HRMS_Infrastructure.Interfaces.IIntervalsRepo;
using HRMS_Infrastructure.Interfaces.KnowledgeBase;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using HRMS_Infrastructure.Interfaces.Master;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.Notifications;
using HRMS_Infrastructure.Interfaces.OnboardingMangement;
using HRMS_Infrastructure.Interfaces.Payroll;
using HRMS_Infrastructure.Interfaces.Permissions;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Interfaces.QuarterMasterRepository;
using HRMS_Infrastructure.Interfaces.AppraisalCycle;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.StatutoryReport;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Interfaces.Template;
using HRMS_Infrastructure.Interfaces.TemplateType;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement.CertificationCourse;
using HRMS_Infrastructure.Interfaces.UserManagement.CoreSkillsRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeReferenceRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.EmploymentAchievementRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.IdentificationDetail;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Interfaces.WFHManagement;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using HRMS_Infrastructure.Repositories;
using HRMS_Infrastructure.Repositories.Intervals;
using HRMS_Infrastructure.Repositories.Master;
using HRMS_Infrastructure.Repositories.Metadata;

//using HRMS_Infrastructure.Repositories.Metadata;
using HRMS_Infrastructure.Repositories.Reimbursement;
using HRMS_Infrastructure.Repository.AadharApprovals;
using HRMS_Infrastructure.Repository.Approvals;
using HRMS_Infrastructure.Repository.AssignShiftRepository;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Auth;
using HRMS_Infrastructure.Repository.Biometric;
using HRMS_Infrastructure.Repository.CompanyBranchWithAddressRepository;
using HRMS_Infrastructure.Repository.CompanyConfiguration;
using HRMS_Infrastructure.Repository.CompanyRepo;
using HRMS_Infrastructure.Repository.CostCenter;
using HRMS_Infrastructure.Repository.Dashboard;
using HRMS_Infrastructure.Repository.Email;
using HRMS_Infrastructure.Repository.EmployeeOffboarding;
using HRMS_Infrastructure.Repository.Event;
using HRMS_Infrastructure.Repository.AnnualReview;
using HRMS_Infrastructure.Repository.FileUploadRepository;
using HRMS_Infrastructure.Repository.HierarchyChart;
using HRMS_Infrastructure.Repository.HolidaysRepository;
using HRMS_Infrastructure.Repository.KnowledgeBase;
using HRMS_Infrastructure.Repository.LeaveManagement;
using HRMS_Infrastructure.Repository.Masters;
using HRMS_Infrastructure.Repository.MRF;
using HRMS_Infrastructure.Repository.Notifications;
using HRMS_Infrastructure.Repository.OnboardingManagement;
using HRMS_Infrastructure.Repository.Payroll;
using HRMS_Infrastructure.Repository.Permissions;
using HRMS_Infrastructure.Repository.Preoffer;
using HRMS_Infrastructure.Repository.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Repository.QuarterMasterRepository;
using HRMS_Infrastructure.Repository.AppraisalCycle;
using HRMS_Infrastructure.Repository.StatusRepo;
using HRMS_Infrastructure.Repository.StatutoryReport;
using HRMS_Infrastructure.Repository.TalentAcquisition;
using HRMS_Infrastructure.Repository.TalentAcquistion;
using HRMS_Infrastructure.Repository.Template;
using HRMS_Infrastructure.Repository.TemplateType;
using HRMS_Infrastructure.Repository.UserManagement;
using HRMS_Infrastructure.Repository.UserManagement.CertificationCourseRepository;
using HRMS_Infrastructure.Repository.UserManagement.CoreSkillsRepository;
using HRMS_Infrastructure.Repository.UserManagement.EmployeeAchievementRepository;
using HRMS_Infrastructure.Repository.UserManagement.EmployeeBankInfoRepository;
using HRMS_Infrastructure.Repository.UserManagement.EmployeeReferenceRepository;
using HRMS_Infrastructure.Repository.UserManagement.IdentificationRepository;
using HRMS_Infrastructure.Repository.UserOnboarding;
using HRMS_Infrastructure.Repository.WFHManagement;
using HRMS_Infrastructure.Repository.AnnualReview;
using HRMS_Infrastructure.Services.Biometric;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.ComponentModel;
using static HRMS_Application.Services.Scheduler.AttendanceRecalculationFilteredInvoker;

namespace HRMS_API.Extensions
{
    /// <summary>  
    /// Provides extension methods for configuring application services.  
    /// </summary>  
    public static class ServiceExtension
    {
        /// <summary>  
        /// Adds application-specific services to the provided <see cref="IServiceCollection"/>.  
        /// </summary>  
        /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>  
        /// <returns>The updated <see cref="IServiceCollection"/>.</returns>  
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped<IUserManagement, UserManagementRepo>();
            services.AddScoped<IUserManagementService, UserManagementService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAuthRepo, AuthRepo>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<ICompanyBranchWithAddressRepository, CompanyBranchWithAddressRepository>();
            services.AddScoped<ICompanyBranchWithAddressService, CompanyBranchWithAddressService>();
            services.AddScoped<IPersonalData, PersonalDataRepo>();
            services.AddScoped<IPersonalDataService, PersonalDataService>();
            services.AddScoped<IMaritalData, MaritalDataRepo>();
            services.AddScoped<IMaritalDataService, MaritalDataServices>();
            services.AddScoped<IDrivingData, DrivingDataRepo>();
            services.AddScoped<IDrivingDataService, DrivingDataService>();
            services.AddScoped<IMedicalData, MedicalDataRepo>();
            services.AddScoped<IMedicalDataService, MedicalDataServices>();
            services.AddScoped<IPassportData, PassportDataRepo>();
            services.AddScoped<IPassportDataService, PassportDataServices>();
            services.AddScoped<ILanguageData, LanguageDataRepo>();
            services.AddScoped<ILanguageDataService, LanguageDataService>();
            services.AddScoped<ICertificationCourseRepository, CertificationCourseRepository>();
            services.AddScoped<ICertificationCourseService, CertificationCourseService>();
            services.AddScoped<IEmployeeReferenceRepository, EmployeeReferenceRepository>();
            services.AddScoped<IEmployeeReferenceService, EmployeeReferenceService>();
            services.AddScoped<ICoreSkillsRepository, CoreSkillsRepository>();
            services.AddScoped<ICoreSkillsService, CoreSkillsService>();
            services.AddScoped<IEmployeeAchievementRepository, EmployeeAchievementRepository>();
            services.AddScoped<IEmployeeAchievementService, EmployeeAchievementService>();
            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IMembership, MembershipRepo>();
            services.AddScoped<IMembershipService, MembershipService>();
            services.AddScoped<IContactAddress, ContactAddressRepo>();
            services.AddScoped<IContactAddressService, ContactAddressService>();
            services.AddScoped<IAttendancePunchRepository, AttendancePunchRepository>();
            services.AddScoped<IAttendancePunchService, AttendancePunchService>();
            services.AddScoped<IAuditRepository, AuditRepository>();
            services.AddScoped<IAttendanceStatusRepository, AttendanceStatusRepository>();
            services.AddScoped<IAttendanceStatusService, AttendanceStatusService>();
            services.AddScoped<IRegTypeRepository, RegTypeRepository>();
            services.AddScoped<IRegTypeService, RegTypeService>();
            services.AddScoped<IPunchModeRepository, PunchModeRepository>();
            services.AddScoped<IPunchModeService, PunchModeService>();
            services.AddScoped<IPunchTypeRepository, PunchTypeRepository>();
            services.AddScoped<IPunchTypeService, PunchTypeService>();
            services.AddScoped<IDeviceTypeRepository, DeviceTypeRepository>();
            services.AddScoped<IDeviceTypeService, DeviceTypeService>();
            services.AddScoped<IAttendanceLocationRepository, AttendanceLocationRepository>();
            services.AddScoped<IAttendanceLocationService, AttendanceLocationService>();
            services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
            services.AddScoped<ILeaveTypeService, LeaveTypeService>();
            services.AddScoped<IPreviousEmployment, PreviousEmploymentRepo>();
            services.AddScoped<IPreviousEmploymentService, PreviousEmploymentService>();
            services.AddScoped<IEmployeeOtherCourseData, EmployeeOtherCourseRepo>();
            services.AddScoped<IEmployeeOtherCourseService, EmployeeOtherCourseService>();
            services.AddScoped<IEmployeeFamilyData, EmployeeFamilyRepo>();
            services.AddScoped<IEmployeeFamilyService, EmployeeFamilyService>();
            services.AddScoped<IEmployeeQualificationData, EmployeeQualificationRepo>();
            services.AddScoped<IEmployeeQualificationService, EmployeeQualificationService>();
            services.AddScoped<IHolidayRepository, HolidayRepository>();
            services.AddScoped<IHolidayService, HolidayService>();
            services.AddScoped<IEmployeeTypeRepository, EmployeeTypeRepository>();
            services.AddScoped<IEmployeeTypeService, EmployeeTypeService>();
            services.AddScoped<IEmployeeBankInfoRepository, EmployeeBankInfoRepository>();
            services.AddScoped<IEmployeeBankInfoService, EmployeeBankInfoService>();
            services.AddScoped<IFileUploadRepository, FileUploadRepository>();
            services.AddScoped<IFileUploadService, FileUploadService>();
            services.AddScoped<IAssignShiftService, AssignShiftService>();
            services.AddScoped<IAssignShiftRepo, AssignShiftRepository>();
            services.AddScoped<IAttendanceDeviceRepository, AttendanceDeviceRepository>();
            services.AddScoped<IAttendanceDeviceService, AttendanceDeviceService>();
            services.AddScoped<IEmailSender>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                return new EmailSender(
                    config["AzureCommunicationService:Endpoint"],
                    config["AzureCommunicationService:AccessKey"],
                    config["AzureCommunicationService:FromEmail"],
                    config["AzureCommunicationService:FromName"]
                );
            });
            services.AddScoped<IAcsEmailSender>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();

                return new AcsEmailSender(
                    config["AzureCommunicationService:Endpoint"],
                    config["AzureCommunicationService:AccessKey"],
                    config["AzureCommunicationService:FromEmail"],
                    config["AzureCommunicationService:FromName"]
                );
            });
            services.AddScoped<ILeavePolicyRepository, LeavePolicyRepository>();
            services.AddScoped<ILeavePolicyService, LeavePolicyService>();
            services.AddScoped<ILeaveEntitlementRepository, LeaveEntitlementRepository>();
            services.AddScoped<ILeaveEntitlementService, LeaveEntitlementService>();
            services.AddScoped<IEventService, EventService>();
            services.AddScoped<IEventRepo, EventRepository>();
            services.AddScoped<IFeedbackRepo, EventFeedbackRepository>();
            services.AddScoped<IFeedbackService, EventFeedbackService>();
            services.AddScoped<IEventAuditLogRepo, EventAuditLogRepository>();
            services.AddScoped<IMobileBillReimbursementRepository, MobileBillReimbursementRepository>();
            services.AddScoped<IMobileBillReimbursementService, MobileBillReimbursementService>();
            services.AddScoped<IDataReimbursementRepository, DataReimbursementRepository>();
            services.AddScoped<IDataReimbursementService, DataReimbursementService>();
            services.AddScoped<ILocalConveyanceRepository, LocalConveyanceRepository>();
            services.AddScoped<ILocalConveyanceService, LocalConveyanceService>();
            services.AddScoped<IRelocationAllowanceRepository, RelocationAllowanceRepository>();
            services.AddScoped<IRelocationAllowanceService, RelocationAllowanceService>();
            services.AddScoped<IShiftAllowanceRepository, ShiftAllowanceRepository>();
            services.AddScoped<IShiftAllowanceService, ShiftAllowanceService>();
            services.AddScoped<IShiftChangeRequestService, ShiftChangeRequestService>();
            services.AddScoped<IShiftChangeRequestRepo, ShiftChangeRequestRepository>();
            services.AddScoped<IHrmsAppMetadataRepository, HrMsAppMetadataRepository>();
            services.AddScoped<IHrMsAppMetadataService, HrMsAppMetadataService>();
            services.AddScoped<IIntervalsService, IntervalsService>();
            services.AddScoped<IIntervalsRepository, IntervalsRepository>();

            services.AddScoped<ICertificateReimbursementRepository, CertificateReimbursementRepository>();
            services.AddScoped<ICertificateReimbursementService, CertificateReimbursementService>();
            services.AddScoped<IIdCardTypeService, IdCardTypeService>();
            services.AddScoped<IIdCardTypeRepository, IdCardTypeRepository>();
            services.AddScoped<ILeaveManagerService, LeaveManagerService>();
            services.AddScoped<IMRFRepo, MrfMasterRepository>();
            services.AddScoped<IMRFService, MRFService>();
            services.AddScoped<IHRAllocationService, HRAllocationService>();
            services.AddScoped<IHRAllocationRepo, HRAllocationRepo>();
            services.AddScoped<IPanelMemberRepo, PanelMemberRepo>();
            services.AddScoped<IMRFPrefixService, MRFPrefixService>();
            services.AddScoped<IMRFPrefixRepo, MRFPrefixRepo>();
            services.AddScoped<IPanelMembersService, PanelMemberService>();
            services.AddScoped<IAttendancePolicyService, AttendancePolicyService>();
            services.AddScoped<IAttendancePolicyRepository, AttendancePolicyRepository>();
            services.AddScoped<IEmployeeAttendancePolicyService, EmployeeAttendancePolicyService>();
            services.AddScoped<IEmployeeAttendancePolicyRepository, EmployeeAttendancePolicyRepository>();
            services.AddScoped<IAttendanceRegularizationService, AttendanceRegularizationService>();
            services.AddScoped<IAttendanceRegularizationRepository, AttendanceRegularizationRepository>();
            services.AddSingleton<IAuthorizationPolicyProvider, DynamicAuthorizationPolicyProvider>();
            services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
            services.AddScoped<IUserHierarchy, UserHierarchyRepo>();
            services.AddScoped<IUserHierarchyService, UserHierarchyService>();
            services.AddScoped<ILeaveTransactionRepository, LeaveTransactionRepository>();
            services.AddScoped<ILeaveTransactionService, LeaveTransactionService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IInterviewService, InterviewService>();
            services.AddScoped<IInterviewRepository, InterviewRepository>();
            services.AddScoped<InterviewModeData, InterviewModeService>();
            services.AddScoped<InterviewModeRepo, InterviewModeRepository>();
            services.AddScoped<IQuarterMasterRepository, QuarterMasterRepository>();
            services.AddScoped<IQuarterMasterService, QuarterMasterService>();
            services.AddScoped<IQuarterlyGoalsReviewsRepository, QuarterlyGoalsReviewsRepository>();
            services.AddScoped<IQuarterlyGoalsReviewsService, QuarterlyGoalsReviewsService>();
            services.AddScoped<IAppraisalCycleRepository, AppraisalCycleRepository>();
            services.AddScoped<IAppraisalCycleService, AppraisalCycleService>();
            services.AddScoped<IUserAppraisalCycleRepository, UserAppraisalCycleRepository>();
            services.AddScoped<IUserAppraisalCycleService, UserAppraisalCycleService>();

            //services.AddHostedService<QuarterlySchedulerService>();
            services.AddScoped<ICandidateScreeningService, CandidateScreeningService>();
            services.AddScoped<ICandidateScreeningRepo, CandidateScreeningRepo>();
            services.AddScoped<IUserPermissionValidator, UserPermissionValidator>();

            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IOffboardApprovalRepository, OffboardApprovalRepository>();
            services.AddScoped<IOffboardApprovalService, OffboardApprovalService>();

            services.AddScoped<IdentificationRepo, IdentificationDetailRepo>();
            services.AddScoped<IdentificationDetailsService, IdentificationDetailService>();
            services.AddScoped<IProfileCompletionRepo, ProfileCompletionRepo>();
            services.AddScoped<IProfileCompletionService, ProfileCompletionService>();
            services.AddScoped<IOffboardTaskRepository, OffboardTaskRepository>();
            services.AddScoped<IOffboardTaskService, OffboardTaskService>();
            services.AddScoped<ILeaveEmailService, LeaveEmailService>();

            services.AddScoped<IEventsOptionService, EventsOptionService>();
            services.AddScoped<IEventsOptionRepository, EventsOptionRepository>();
            services.AddScoped<IEventTemplateRepository, EventTemplateRepository>();
            services.AddScoped<IEventTemplateService, EventTemplateService>();

            services.AddScoped<IEventGreetingRepository, EventGreetingRepository>();
            services.AddScoped<IEventGreetingService, EventGreetingService>();
            services.AddScoped<ILeaveEmailService, LeaveEmailService>();
            services.AddScoped<IUserManagementApprovals, UserManagementApprovalServices>();
            services.AddScoped<IUserManagementApprovalRepository, UserManagementApprovalsRepository>();

            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IStatusService, StatusService>();

            services.AddScoped<IEmployeePrefix, EmployeePrefixRepo>();
            services.AddScoped<IEmployeePrefixServices, EmployeePrefixServices>();

            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IUserDeviceRepository, UserDeviceRepository>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ICompOffRepository, CompOffRepository>();
            services.AddScoped<ICompOffService, CompOffService>();

            services.AddScoped<IDocumentTypeMasterServices, DocumentTypeMasterServices>();
            services.AddScoped<IDocumentTypeMaster, DocumentTypeMasterRepo>();
            services.AddScoped<IMaritalStatusMasterRepository, MaritalStatusMasterRepository>();
            services.AddScoped<IMaritalStatusMasterService, MaritalStatusMasterService>();

            services.AddScoped<IDocumentTypeServices, DocumentTypeServices>();
            services.AddScoped<IDocumentType, DocumentTypeRepo>();

            services.AddScoped<IPreofferCompanyDocumentService, PreofferCompanyDocumentService>();
            services.AddScoped<IPreofferCompanyDocument, PreofferCompanyDocumentRepository>();

            services.AddScoped<IWfhTransactionRepository, WfhTransactionRepository>();
            services.AddScoped<IWfhTransactionService, WfhTransactionService>();
            services.AddScoped<IWfhManagerService, WfhManagerService>();
            services.AddScoped<IWfhEmailService, WfhEmailService>();

            services.AddScoped<INotificationConfigurationRepository, NotificationConfigurationRepository>();
            services.AddScoped<INotificationConfigurationService, NotificationConfigurationService>();

            services.AddScoped<IEmailConfigurationRepository, EmailConfigurationRepository>();
            services.AddScoped<IEmailConfigurationService, EmailConfigurationService>();


            services.AddScoped<IEmailConfigurationService, EmailConfigurationService>();
            services.AddScoped<IPreofferApproval, PreofferApprovalRepo>();
            services.AddScoped<IPreofferEmployeeDocument, PreofferEmployeeDocumentsRepo>();
            services.AddScoped<IPreofferEmployeeDocumentService, PreofferEmployeeDocumentService>();

            services.AddScoped<IEmployeeGradeRepository, EmployeeGradeRepository>();
            services.AddScoped<IEmployeeGradeService, EmployeeGradeService>();

            services.AddScoped<ILeaveNotificationService, LeaveNotificationService>();
            services.AddScoped<IWfhNotificationService, WfhNotificationService>();

            services.AddScoped<IPreofferApprovalService, PreofferApprovalService>();

            services.AddScoped<IWfhPolicyRepository, WfhPolicyRepository>();
            services.AddScoped<IWfhPolicyService, WfhPolicyService>();

            services.AddScoped<IWfhBalanceRepository, WfhBalanceRepository>();
            services.AddScoped<IWfhBalanceService, WfhBalanceService>();

            services.AddScoped<IDashboardRepository, DashboardRepository>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IAadharApprovalService, AadharApprovalService>();
            services.AddScoped<IPreOfferMasterService, PreOfferMasterService>();
            services.AddScoped<IPreOfferMasterRepo, PreOfferMasterRepo>();
            services.AddScoped<INotificationPendingCount, NotificationPendingCountRepo>();
            services.AddScoped<INotificationPendngCountServices, NotificationPendingCountService>();

            services.AddScoped<IBiometricRepository, BiometricRepository>();
            services.AddScoped<IPermissionV2Repository, PermissionV2Repository>();
            services.AddScoped<IPermissionV2Service, PermissionV2Service>();
            services.AddScoped<IPermissionModuleRepository, PermissionModuleRepository>();
            services.AddScoped<IPermissionModuleService, PermissionModuleService>();
            services.AddScoped<IAadharApproval, AadharApprovalRepo>();

            services.AddScoped<ICostCenterRepository, CostCenterRepository>();
            services.AddScoped<ICostCenterService, CostCenterService>();

            // Configure cache settings from appsettings.json
            services.Configure<CacheConfiguration>(
                services.BuildServiceProvider()
                    .GetRequiredService<IConfiguration>()
                    .GetSection(CacheConfiguration.SectionName));

            // Added memory cache with optional size limit
            services.AddMemoryCache(options =>
            {
                var config = services.BuildServiceProvider()
                    .GetRequiredService<IOptions<CacheConfiguration>>().Value;

                if (config.SizeLimit.HasValue)
                {
                    options.SizeLimit = config.SizeLimit.Value;
                }
            });

            services.AddSingleton<ICacheService, MemoryCacheService>();

            services.AddScoped<ITemplateTypeService, TemplateTypeService>();
            services.AddScoped<ITemplateTypeRepository, TemplateTypeRepository>();
            services.AddScoped<ITemplateRepository, TemplateRepository>();
            services.AddScoped<ITemplateService, TemplateService>();
            services.AddScoped<IPreofferEmployeeDetail, PreofferEmployeeDetailRepo>();
            services.AddScoped<IPreofferEmployeeDetailService, PreofferEmployeeDetailService>();
            services.AddScoped<IOnboardingManagerService, OnboardingManagerService>();
            services.AddScoped<IOnboardingManagerRepository, OnboardingManagerRepository>();

            services.AddScoped<IEmployeeBandRepository, EmployeeBandRepository>();
            services.AddScoped<IEmployeeBandService, EmployeeBandService>();

            services.AddScoped<IOnboardingEmailService, OnboardingEmailService>();
            services.AddScoped<ILeaveBackgroundJobService, LeaveBackgroundJobService>();

            services.AddScoped<IPostofferEmployeeDocument, PostofferEmployeeDocumentRepo>();
            services.AddScoped<IPostofferEmployeeDocumentService, PostofferEmployeeDocumentService>();
            services.AddScoped<IPostofferApproval, PostofferApprovalRepo>();
            services.AddScoped<IPostofferApprovalService, PostofferApprovalService>();


            services.AddScoped<ISchedulerService, SchedulerService>();
            services.AddScoped<DailyRegularizationReminderServiceInvoker>();
            services.AddScoped<AttendanceRecalculationFilteredInvoker>();
            services.AddSingleton<DailyRegularizationReminderService>();
            services.AddSingleton<AttendanceUnifiedScheduler>();
            services.AddScoped<RegularizationPeriodReminderInvoker>();
            services.AddScoped<IConflictResolutionService, ConflictResolutionService>();
            services.AddScoped<IReportService, ReportsService>();

            services.AddScoped<IKnowledgeBaseRepo,KnowledgeBaseRepo>();
            services.AddScoped<IKnowledgeBaseMasterService, KnowledgeBaseMasterService>();
            services.AddScoped<IKnowledgeBaseConfigRepo, KnowledgeBaseConfigRepo>();
            services.AddScoped<IKnowledgeBaseConfigService, KnowledgeBaseConfigService>();
            services.AddScoped<IKnowledgeBaseDataRepo, KnowledgeBaseDataRepo>();
            services.AddScoped<IKnowledgeBaseDataService, KnowledgeBaseDataService>();

            services.AddScoped<ITalentAcquisitionCountRepo, TalentAcquisitionCountRepo>();
            services.AddScoped<ITalentAcquisitionCountService, TalentAcquisitionCountService>();

            services.AddScoped<ICompanyConfigRepository, CompanyConfigRepository>();
            services.AddScoped<ICompanyConfigService, CompanyConfigService>();
            services.AddScoped<IBiometricContextResolver, BiometricContextResolver>();

            #region Offboarding
            services.AddScoped<INoticePeriodRepository, NoticePeriodRepository>();
            services.AddScoped<INoticePeriodService, NoticePeriodService>();

            services.AddScoped<IOffboardExitTypeRepository, OffboardExitTypeRepository>();
            services.AddScoped<IOffboardExitTypeService, OffboardExitTypeService>();
            services.AddScoped<IOffboardExitReasonRepository, OffboardExitReasonRepository>();
            services.AddScoped<IOffboardExitReasonService, OffboardExitReasonService>();
            services.AddScoped<IOffboardRepository, OffboardRepository>();
            services.AddScoped<IOffboardService, OffboardService>();
            services.AddScoped<IOffboardApprovalRepository, OffboardApprovalRepository>();
            services.AddScoped<IOffboardApprovalService, OffboardApprovalService>();
            services.AddScoped<IEmployeeOffboardingClearanceRepository, EmployeeOffboardingClearanceRepository>();
            services.AddScoped<IEmployeeOffboardingClearanceService, EmployeeOffboardingClearanceService>();
            services.AddScoped<IEmployeeOffboardingChecklistRepository, EmployeeOffboardingChecklistRepository>();
            services.AddScoped<IEmployeeOffboardingChecklistService, EmployeeOffboardingChecklistService>();
            services.AddScoped<IExitInterviewQuestionRepository, ExitInterviewQuestionRepository>();
            services.AddScoped<IExitInterviewQuestionService, ExitInterviewQuestionService>();
            services.AddScoped<IClearanceTypeRepository, ClearanceTypeRepository>();
            services.AddScoped<IClearanceTypeService, ClearanceTypeService>();
            services.AddScoped<IExitInterviewResponseRepository, ExitInterviewResponseRepository>();
            services.AddScoped<IExitInterviewResponseService, ExitInterviewResponseService>();
			services.AddScoped<IOffboardingDocRepository, OffboardingDocRepository>();
			services.AddScoped<IOffboardingDocService, OffboardingDocService>();
			services.AddScoped<IOffboardingEmailService, OffboardingEmailService>();
            services.AddScoped<IOffboardingStatusRepository, OffboardingStatusRepository>();
            services.AddScoped<IEmployeeOffboardStateHistoryRepository, EmployeeOffboardStateHistoryRepository>();
            services.AddScoped<IOffboardStateService, OffboardStateService>();
            #endregion

            services.AddScoped<IStatutoryReportRepo, StatutoryReportRepo>();
            services.AddScoped<IStatutoryReportService, StatutoryReportService>();
            services.AddScoped<ISalaryBreakUpRepo, SalaryBreakUpRepo>();
            services.AddScoped<ISalaryBreakUpService, SalaryBreakUpService>();
            services.AddScoped<IPayrollProcessRepo, PayrollProcessRepo>();
            services.AddScoped<IPayrollProcessService, PayrollProcessService>();

            // Annual Review Masters
            services.AddScoped<IGlobalAnnualMasterRepository, GlobalAnnualMasterRepository>();
            services.AddScoped<IGlobalAnnualMasterService, GlobalAnnualMasterService>();
            services.AddScoped<IAnnualAttributeMasterRepository, AnnualAttributeMasterRepository>();
            services.AddScoped<IAnnualAttributeMasterService, AnnualAttributeMasterService>();
            services.AddScoped<IAnnualReflectionQuestionRepository, AnnualReflectionQuestionRepository>();
            services.AddScoped<IAnnualReflectionQuestionService, AnnualReflectionQuestionService>();
            services.AddScoped<ITrainingProgramMasterRepository, TrainingProgramMasterRepository>();
            services.AddScoped<ITrainingProgramMasterService, TrainingProgramMasterService>();
            services.AddScoped<IAnnualReviewRepository, AnnualReviewRepository>();
            services.AddScoped<IAnnualReviewService, HRMS_Application.Services.AnnualReview.AnnualReviewService>();

            services.AddScoped<IEmployeeProbationRepository, EmployeeProbationRepository>();
            services.AddScoped<IEmployeeProbationService, EmployeeProbationService>();


            return services;
        }

    }
}
