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
using Microsoft.Extensions.DependencyInjection;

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
            services.AddScoped<IPersonalData, PersonalDataRepo>();
            services.AddScoped<IPersonalDataService, PersonalDataService>();
            services.AddScoped<IMaritalData, MaritalDataRepo>();
            services.AddScoped<IMaritalDataService, MaritalDataServices>();
            services.AddScoped<ICompanyBranchAddressRepository, CompanyBranchAddressRepository>();
            services.AddScoped<ICompanyBranchAddressService, CompanyBranchAddressService>();
            services.AddScoped<IDrivingData, DrivingDataRepo>();
            services.AddScoped<IDrivingDataService, DrivingDataServices>();
            services.AddScoped<IMedicalData, MedicalDataRepo>();
            services.AddScoped<IMedicalDataService, MedicalDataServices>();
            services.AddScoped<IPassportData, PassportDataRepo>();
            services.AddScoped<IPassportDataService, PassportDataServices>();
            services.AddScoped<ILanguageData, LanguageDataRepo>();
            services.AddScoped<ILanguageDataService, LanguageDataServices>();
            services.AddScoped<ICertificationCourseRepository, CertificationCourseRepository>();
            services.AddScoped<ICertificationCourseService, CertificationCourseService>();
            services.AddScoped<IEmployeeReferenceRepository, EmployeeReferenceRepository>();
            services.AddScoped<IEmployeeReferenceService, EmployeeReferenceService>();
            services.AddScoped<IAttendancePunchService, AttendancePunchService>();
            services.AddScoped<IAttendancePunchRepository, AttendancePunchRepository>();
            services.AddScoped<IReasonRepository, ReasonRepository>();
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
            return services;
        }
    }
}
