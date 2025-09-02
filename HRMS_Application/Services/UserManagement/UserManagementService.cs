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

        public async Task<bool> CreateOrUpdateUserAsync(UserInDto dto)
        {
            return await _userManagement.CreateOrUpdateUserAsync(dto);
        }
    }
}
