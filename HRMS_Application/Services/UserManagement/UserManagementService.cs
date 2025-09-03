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

       public async Task<IEnumerable<UserDto>> GetUserListAsync(int? branchId, int? userId, string? userName, int? departmentId = null, int? teamId = null, int? reportingToId = null)
        {
           return await  _userManagement.GetUserListAsync(branchId, userId, userName,departmentId,teamId,reportingToId);
        }

        public async Task<bool> CreateUserAsync(UserInDto dto)
        {
            return await _userManagement.CreateUserAsync(dto);
        }
        public async Task<bool> UpdateUserAsync(UserInDto dto)
        {
            return await _userManagement.UpdateUserAsync(dto);
        }
        public async Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText)
        {
            return await _userManagement.DeleteUserAsync(userId, deletedBy, reasonText);
        }
    }
}
