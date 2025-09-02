using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.UserManagement;

namespace HRMS_API.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IUserManagement, UserManagementRepo>();
            services.AddTransient<IUserManagementService, UserManagementService>();
            return services;
        }
    }
}
