using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Repository.Masters;
using Microsoft.Extensions.DependencyInjection;


namespace HRMS_Infrastructure.Configuration.Masters
{
    public static class MasterRepositoryDependencyInjection
    {
        public static IServiceCollection AddMasterRepository(this IServiceCollection services)
        {
          
            services.AddTransient<IMasterRepo, MasterRepo>();
            
            return services;
        }
    }
}
