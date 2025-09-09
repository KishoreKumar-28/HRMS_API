using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.CertificationCourse;
using HRMS_Application.Interfaces.CompanyBranch;
using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Application.Interfaces.EmployeeReferenceService;
using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.Attendance;
using HRMS_Application.Services.Auth;
using HRMS_Application.Services.CertificationCourse;
using HRMS_Application.Services.CompanyBranch;
using HRMS_Application.Services.CompanyBranchAddressService;
using HRMS_Application.Services.CompanyService;
using HRMS_Application.Services.EmployeeReferenceService;
using HRMS_Application.Services.UserManagement;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Auth;
using HRMS_Infrastructure.Interfaces.CertificationCourse;
using HRMS_Infrastructure.Interfaces.CompanyBranchAddressRepository;
using HRMS_Infrastructure.Interfaces.CompanyBranchRepository;
using HRMS_Infrastructure.Interfaces.EmployeeReferenceRepository;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Auth;
using HRMS_Infrastructure.Repository.CertificationCourseRepository;
using HRMS_Infrastructure.Repository.CompanyBranchAddressRepository;
using HRMS_Infrastructure.Repository.CompanyBranchRepository;
using HRMS_Infrastructure.Repository.CompanyRepo;
using HRMS_Infrastructure.Repository.EmployeeReferenceRepository;
using HRMS_Infrastructure.Repository.UserManagement;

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
            services.AddTransient<IAttendancePunchService, AttendancePunchService>();
            services.AddTransient<IAttendancePunchRepository, AttendancePunchRepository>();
            services.AddTransient<IReasonRepository, ReasonRepository>();
            services.AddTransient<IStatusRepository, StatusRepository>();
            services.AddTransient<IStatusService, StatusService>();
            services.AddTransient<IRegTypeRepository, RegTypeRepository>();
            services.AddTransient<IRegTypeService, RegTypeService>();
            services.AddTransient<IPunchModeRepository, PunchModeRepository>();
            services.AddTransient<IPunchModeService, PunchModeService>();
            services.AddTransient<IPunchTypeRepository, PunchTypeRepository>();
            services.AddTransient<IPunchTypeService, PunchTypeService>();
            services.AddTransient<IDeviceTypeRepository, DeviceTypeRepository>();
            services.AddTransient<IDeviceTypeService, DeviceTypeService>();
            services.AddTransient<IAttendanceLocationRepository, AttendanceLocationRepository>();
            services.AddTransient<IAttendanceLocationService, AttendanceLocationService>();
            return services;
        }
    }
}
