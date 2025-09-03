using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.Auth;
using HRMS_Application.Services.UserManagement;
using HRMS_Infrastructure.Interfaces.Auth;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Auth;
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
            return services;
        }
    }
}
