using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IUserManagementService
    {
        Task<IEnumerable<UserDto>> GetUserListAsync(int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null);
        Task<bool> CreateUserAsync(UserInDto dto);
        Task<bool> UpdateUserAsync(UserInDto dto);
        Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText);
    }
}
