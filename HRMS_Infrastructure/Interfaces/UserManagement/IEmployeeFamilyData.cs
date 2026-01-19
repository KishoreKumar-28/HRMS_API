using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IEmployeeFamilyData
    {
        Task<(IEnumerable<EmployeeFamily> EmployeeFamilies, int TotalCount)> GetEmployeeFamiliesAsync(
     int userId,
     int? targetUserId = null,
     int? employeeFamilyId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken ct = default);
        Task<EmployeeFamily> AddAsync(EmployeeFamily entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeFamily entity, CancellationToken ct = default);
        Task DeleteAsync(EmployeeFamily entity, CancellationToken ct = default);
        Task<EmployeeFamily?> GetByIdAsync(int familyId, CancellationToken ct = default);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);

        Task UpdateEmployeeFamilyStatus(int familyId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        Task<int> GetEmployeePFShare(int userId, CancellationToken ct = default);
        Task<int> GetEmployeeGratuityShare(int userId, CancellationToken ct = default);
        Task<int> GetEmployeePFShareExceptFamilyId(int userId, int familyId, CancellationToken ct = default);
        
        Task<int> GetEmployeeGratuityShareExceptFamilyId(int userId, int familyId, CancellationToken ct = default);
    }
}
