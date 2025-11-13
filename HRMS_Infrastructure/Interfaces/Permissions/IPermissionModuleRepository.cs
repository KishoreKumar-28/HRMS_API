using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Permissions
{
    public interface IPermissionModuleRepository
    {
        Task<List<PermissionModule>> GetAllAsync(CancellationToken ct);
        Task<PermissionModule?> GetByIdAsync(short moduleId, CancellationToken ct);
        Task<PermissionModule> CreateAsync(PermissionModule entity, int userId, CancellationToken ct);
        Task<PermissionModule> UpdateAsync(PermissionModule entity, int userId, CancellationToken ct);
        Task<bool> DeleteAsync(short moduleId, int userId, CancellationToken ct);
    }
}
