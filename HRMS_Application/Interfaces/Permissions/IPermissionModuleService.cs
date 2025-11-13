using HRMS_Domain.Models.DTOs.Permission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Permissions
{
    public interface IPermissionModuleService
    {
        Task<IEnumerable<PermissionModuleDto>> GetAllAsync(int userId, CancellationToken ct);
        Task<PermissionModuleDto?> GetByIdAsync(short moduleId, int userId, CancellationToken ct);
        Task<PermissionModuleDto> CreateAsync(PermissionModuleCreateDto dto, int userId, CancellationToken ct);
        Task<PermissionModuleDto> UpdateAsync(PermissionModuleUpdateDto dto, int userId, CancellationToken ct);
        Task<bool> DeleteAsync(short moduleId, int userId, CancellationToken ct);
    }
}
