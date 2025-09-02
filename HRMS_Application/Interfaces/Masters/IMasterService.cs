
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Masters
{
    public interface IMasterService
    {

        Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name);


        Task AddRoleAsync(string roleName);

        Task<bool> UpdateRoleAsync(short id, string roleName);

      
        Task<bool> DeleteRoleAsync(short id);
    }
}
