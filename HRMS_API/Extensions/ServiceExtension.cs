using HRMS_Application.Interfaces.AssignShift;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.CompanyBranch;
using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.AssignShift;
using HRMS_Application.Services.Attendance;
using HRMS_Application.Services.Auth;
using HRMS_Application.Services.CompanyBranch;
using HRMS_Application.Services.CompanyBranchAddressService;
using HRMS_Application.Services.CompanyService;
using HRMS_Application.Services.Events;
using HRMS_Application.Services.FileUploadService;
using HRMS_Application.Services.HolidayService;
using HRMS_Application.Services.LeaveManagement;
using HRMS_Application.Services.Masters;
using HRMS_Application.Services.UserManagement;
using HRMS_Infrastructure.Interfaces.AssignShift;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Auth;
using HRMS_Infrastructure.Interfaces.CompanyBranchAddressRepository;
using HRMS_Infrastructure.Interfaces.CompanyBranchRepository;
using HRMS_Infrastructure.Interfaces.Event;
using HRMS_Infrastructure.Interfaces.FileUploadRepository;
using HRMS_Infrastructure.Interfaces.HolidayRepository;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.AssignShiftRepository;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Auth;
using HRMS_Infrastructure.Repository.CompanyBranchAddressRepository;
using HRMS_Infrastructure.Repository.CompanyBranchRepository;
using HRMS_Infrastructure.Repository.CompanyRepo;
using HRMS_Infrastructure.Repository.Event;
using HRMS_Infrastructure.Repository.FileUploadRepository;
using HRMS_Infrastructure.Repository.HolidaysRepository;
using HRMS_Infrastructure.Repository.LeaveManagement;
using HRMS_Infrastructure.Repository.Masters;
using HRMS_Infrastructure.Repository.UserManagement;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Utilities.Email;
using Microsoft.Extensions.Options;
using HRMS_Infrastructure.Repository.UserManagement.CertificationCourseRepository;
using HRMS_Infrastructure.Repository.UserManagement.CoreSkillsRepository;
using HRMS_Infrastructure.Repository.UserManagement.EmployeeAchievementRepository;
using HRMS_Infrastructure.Repository.UserManagement.EmployeeBankInfoRepository;
using HRMS_Infrastructure.Repository.UserManagement.EmployeeReferenceRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.CertificationCourse;
using HRMS_Infrastructure.Interfaces.UserManagement.CoreSkillsRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeReferenceRepository;
using HRMS_Infrastructure.Interfaces.UserManagement.EmploymentAchievementRepository;
using HRMS_Application.Services.UserManagement.CertificationCourse;
using HRMS_Application.Services.UserManagement.CoreSkillsService;
using HRMS_Application.Services.UserManagement.EmployeeAchievementService;
using HRMS_Application.Services.UserManagement.EmployeeBankInfoService;
using HRMS_Application.Services.UserManagement.EmployeeReferenceService;
using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Application.Interfaces.UserManagement.CoreSkillsService;
using HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService;
using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;
using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;
using HRMS_Infrastructure.Interfaces.QuarterMasterRepository;
using HRMS_Infrastructure.Repository.QuarterMasterRepository;
using HRMS_Application.Interfaces.QuarterMasterService;
using HRMS_Application.Services.QuarterMasterService;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Repository.QuarterlyGoalsReviewsRepository;
using HRMS_Application.Services.QuarterlySchedulerService;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Repository.MRF;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Services.MRF;
using HRMS_Infrastructure.Interfaces.HierarchyChart;
using HRMS_Infrastructure.Repository.HierarchyChart;
using HRMS_Application.Interfaces.HierarchyChart;
using HRMS_Application.Services.HierarchyChart;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;

namespace HRMS_API.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped<IUserManagement, UserManagementRepo>();
            services.AddScoped<IUserManagementService, UserManagementService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAuthRepo, AuthRepo>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<ICompanyBranchRepository, CompanyBranchRepository>();
            services.AddScoped<ICompanyBranchService, CompanyBranchService>();
            services.AddScoped<ICompanyBranchAddressRepository, CompanyBranchAddressRepository>();
            services.AddScoped<ICompanyBranchAddressService, CompanyBranchAddressService>();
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
            services.AddScoped<IMembership, MembershipRepo>();
            services.AddScoped<IMembershipService, MembershipService>();
            services.AddScoped<IContactAddress, ContactAddressRepo>();
            services.AddScoped<IContactAddressService, ContactAddressService>();
            services.AddScoped<IAttendancePunchRepository, AttendancePunchRepository>();
            services.AddScoped<IAttendancePunchService, AttendancePunchService>();
            services.AddScoped<IAuditRepository, AuditRepository>();
            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IStatusService, StatusService>();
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
                var opt = sp.GetRequiredService<IOptions<SendGridOptions>>().Value;
                return new EmailSender(opt.ApiKey, opt.FromEmail, opt.FromName);
            });
            services.AddScoped<ILeavePolicyRepository, LeavePolicyRepository>();
            services.AddScoped<ILeavePolicyService, LeavePolicyService>();
            services.AddScoped<ILeaveEntitlementRepository, LeaveEntitlementRepository>();
            services.AddScoped<ILeaveEntitlementService, LeaveEntitlementService>();
            services.AddScoped<IEventService, EventService>();
            services.AddScoped<IEventRepo, EventRepository>();
            services.AddScoped<IEventTypeRepo, EventTypeRepository>();
            services.AddScoped<IEventTypeService, EventTypeService>();
            services.AddScoped<IFeedbackRepo, EventFeedbackRepository>();
            services.AddScoped<IFeedbackService, EventFeedbackService>();
            services.AddScoped<IEventAuditLogRepo, EventAuditLogRepository>();


            services.AddScoped<ILeaveManagerService, LeaveManagerService>();
            services.AddScoped<IMRFRepo, MrfMasterRepository>();
            services.AddScoped<IMRFService, MRFService>();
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

            services.AddScoped<IQuarterMasterRepository, QuarterMasterRepository>();
            services.AddScoped<IQuarterMasterService, QuarterMasterService>();
            services.AddScoped<IQuarterlyGoalsReviewsRepository, QuarterlyGoalsReviewsRepository>();

            services.AddHostedService<QuarterlySchedulerService>();
            return services;
        }

    }
}
