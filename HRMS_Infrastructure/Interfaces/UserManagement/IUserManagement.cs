using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IUserManagement
    {
        //Task<IEnumerable<UserDto>> GetUserListAsync(int? branchId = null, int? userId = null, string? userName = null,int? departmentId=null,int? teamId=null,int? reportingToId=null, bool? IsActive = null, CancellationToken ct = default);
        //Task<bool> CreateUserAsync(UserInDto dto, CancellationToken ct = default);
        //Task<bool> UpdateUserAsync(UserInDto dto, CancellationToken ct = default);
        //Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText, CancellationToken ct = default);

        Task<IEnumerable<User>> GetUserListAsync(Guid? companyId = null,
 int? branchId = null,
 int? userId = null,
 string? userName = null,
 int? departmentId = null,
 int? teamId = null,
 int? reportingToId = null,
 bool? isActive = null,
 CancellationToken ct = default);
        Task<User?> GetByIdAsync(int userId, CancellationToken ct);
        Task<bool> ExistsAsync(string email, string userName, string? employeeCode, CancellationToken ct);
        Task<int> AddAsync(User entity, CancellationToken ct);
        Task UpdateAsync(User entity, CancellationToken ct);
    }
    
}
