using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.CertificationCourse;
using HRMS_Application.Interfaces.CompanyBranch;
using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Application.Interfaces.CoreSkillsService;
using HRMS_Application.Interfaces.EmployeeAchievementService;
using HRMS_Application.Interfaces.EmployeeReferenceService;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.Auth;
using HRMS_Application.Services.CertificationCourse;
using HRMS_Application.Services.CompanyBranch;
using HRMS_Application.Services.CompanyBranchAddressService;
using HRMS_Application.Services.CompanyService;
using HRMS_Application.Services.CoreSkillsService;
using HRMS_Application.Services.EmployeeAchievementService;
using HRMS_Application.Services.EmployeeReferenceService;
using HRMS_Application.Services.LeaveManagement;
using HRMS_Application.Services.HolidayService;
using HRMS_Application.Services.UserManagement;
using HRMS_Infrastructure.Interfaces.Auth;
using HRMS_Infrastructure.Interfaces.CertificationCourse;
using HRMS_Infrastructure.Interfaces.CompanyBranchAddressRepository;
using HRMS_Infrastructure.Interfaces.CompanyBranchRepository;
using HRMS_Infrastructure.Interfaces.CoreSkillsRepository;
using HRMS_Infrastructure.Interfaces.EmployeeReferenceRepository;
using HRMS_Infrastructure.Interfaces.EmploymentAchievementRepository;
using HRMS_Infrastructure.Interfaces.HolidayRepository;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Auth;
using HRMS_Infrastructure.Repository.CertificationCourseRepository;
using HRMS_Infrastructure.Repository.CompanyBranchAddressRepository;
using HRMS_Infrastructure.Repository.CompanyBranchRepository;
using HRMS_Infrastructure.Repository.CompanyRepo;
using HRMS_Infrastructure.Repository.CoreSkillsRepository;
using HRMS_Infrastructure.Repository.EmployeeAchievementRepository;
using HRMS_Infrastructure.Repository.EmployeeReferenceRepository;
using HRMS_Infrastructure.Repository.LeaveManagement;
using HRMS_Infrastructure.Repository.HolidaysRepository;
using HRMS_Infrastructure.Repository.UserManagement;
using HRMS_Infrastructure.Interfaces.EmployeeBankInfoRepository;
using HRMS_Infrastructure.Repository.EmployeeBankInfoRepository;
using HRMS_Application.Interfaces.EmployeeBankInfoService;
using HRMS_Application.Services.EmployeeBankInfoService;

namespace HRMS_API.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IUserManagement, UserManagementRepo>();
            services.AddTransient<IUserManagementService, UserManagementService>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IAuthRepo, AuthRepo>();
            services.AddTransient<ICompanyRepository, CompanyRepository>();
            services.AddTransient<ICompanyService, CompanyService>();
            services.AddTransient<ICompanyBranchRepository, CompanyBranchRepository>();
            services.AddTransient<ICompanyBranchService, CompanyBranchService>();
            services.AddTransient<IPersonalData, PersonalDataRepo>();
            services.AddTransient<IPersonalDataService, PersonalDataService>();
            services.AddTransient<IMaritalData, MaritalDataRepo>();
            services.AddTransient<IMaritalDataService, MaritalDataServices>();
            services.AddTransient<ICompanyBranchAddressRepository, CompanyBranchAddressRepository>();
            services.AddTransient<ICompanyBranchAddressService, CompanyBranchAddressService>();
            services.AddTransient<IDrivingData, DrivingDataRepo>();
            services.AddTransient<IDrivingDataService, DrivingDataServices>();
            services.AddTransient<IMedicalData, MedicalDataRepo>();
            services.AddTransient<IMedicalDataService, MedicalDataServices>();
            services.AddTransient<IPassportData, PassportDataRepo>();
            services.AddTransient<IPassportDataService, PassportDataServices>();
            services.AddTransient<ILanguageData, LanguageDataRepo>();
            services.AddTransient<ILanguageDataService, LanguageDataServices>();
            services.AddTransient<ICertificationCourseRepository, CertificationCourseRepository>();
            services.AddTransient<ICertificationCourseService, CertificationCourseService>();
            services.AddTransient<IEmployeeReferenceRepository, EmployeeReferenceRepository>();
            services.AddTransient<IEmployeeReferenceService, EmployeeReferenceService>();
            services.AddTransient<ICoreSkillsRepository, CoreSkillsRepository>();
            services.AddTransient<ICoreSkillsService, CoreSkillsService>();
            services.AddTransient<IEmployeeAchievementRepository, EmployeeAchievementRepository>();
            services.AddTransient<IEmployeeAchievementService, EmployeeAchievementService>();
            services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
            services.AddScoped<ILeaveTypeService, LeaveTypeService>();

            services.AddTransient<IPreviousEmploymentService, PreviousEmploymentService>();
            services.AddTransient<IPreviousEmployment, PreviousEmploymentRepo>();
            services.AddTransient<IEmployeeOtherCourseData, EmployeeOtherCourseRepo>();
            services.AddTransient<IEmployeeOtherCourseService, EmployeeOtherCourseService>();
            services.AddTransient<IEmployeeFamilyService, EmployeeFamilyService>();
            services.AddTransient<IEmployeeFamilyData, EmployeeFamilyRepo>();
            services.AddTransient<IEmployeeQualificationService, EmployeeQualificationService>();
            services.AddTransient<IEmployeeQualificationData, EmployeeQualificationRepo>();
            services.AddTransient<IHolidayRepository, HolidayRepository>();
            services.AddTransient<IHolidayService, HolidayService>();
            services.AddTransient<IEmployeeBankInfoRepository, EmployeeBankInfoRepository>();
            services.AddTransient<IEmployeeBankInfoService, EmployeeBankInfoService>();
            return services;
        }
    }
}
