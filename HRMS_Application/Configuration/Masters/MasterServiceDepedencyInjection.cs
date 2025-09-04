using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Services.Masters;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Configuration.NewFolder
{
    public static class MasterServiceDependencyInjection
    {
        public static IServiceCollection AddMasterServices(this IServiceCollection services)
        {
           
            services.AddTransient<IMasterService, MasterService>();
           

            return services;
        }
    }
}
