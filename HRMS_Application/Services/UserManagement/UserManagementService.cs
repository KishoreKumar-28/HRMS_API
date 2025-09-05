using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class UserManagementService:IUserManagementService
    {
        private readonly IUserManagement _userManagement;
        public UserManagementService(IUserManagement userManagement) {
            _userManagement = userManagement;
        }

       public async Task<IEnumerable<UserDto>> GetUserListAsync(int? branchId, int? userId, string? userName, int? departmentId = null, int? teamId = null, int? reportingToId = null, bool? IsActive = null, CancellationToken ct = default)
        {
           return await  _userManagement.GetUserListAsync(branchId, userId, userName,departmentId,teamId,reportingToId, IsActive, ct);
        }

        public async Task<bool> CreateUserAsync(UserInDto dto, CancellationToken ct = default)
        {
            return await _userManagement.CreateUserAsync(dto,ct);
        }
        public async Task<bool> UpdateUserAsync(UserInDto dto, CancellationToken ct = default)
        {
            return await _userManagement.UpdateUserAsync(dto,ct);
        }
        public async Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _userManagement.DeleteUserAsync(userId, deletedBy, reasonText,ct);
        }
    }
}
