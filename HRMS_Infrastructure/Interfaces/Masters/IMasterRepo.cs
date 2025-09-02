using HRMS_Domain.Models.Entity;


namespace HRMS_Infrastructure.Interfaces.Masters
{
    public interface IMasterRepo
    {
        Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name);
        Task AddRoleAsync(string roleName);
        Task<bool> UpdateRoleAsync(short id, string roleName);
        Task<bool> DeleteRoleAsync(short id);
    }
}
