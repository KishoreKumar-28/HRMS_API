using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IUserManagement
    {
        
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

 
        IQueryable<User> GetUserListQueryable(string searchText = null,
            int? companyId = null,
            int? branchId = null,
            int? userId = null,
            string? userName = null,
            int? departmentId = null,
            int? teamId = null,
            int? reportingToId = null,
            bool? isActive = null);

        Task<(List<EmployeeReference> References, List<EmployeeBankInfo> BankInfos)> GetEmployeeProfileByUserAsync(int userId, CancellationToken ct = default);

    }
    
}
