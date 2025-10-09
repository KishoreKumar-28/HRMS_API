using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IEmployeeQualificationData
    {
        Task<(IEnumerable<EmployeeQualification> Qualifications, int TotalCount)> GetAsync(
       int? userId = null,
       bool? isActive = null,
       int pageNo = 1,
       int pageSize = 10,
       Guid? companyId = null,
       short? branchId = null,
       CancellationToken ct = default);
        Task<EmployeeQualification?> GetByIdAsync(int qualificationId, CancellationToken ct = default);
        Task AddAsync(EmployeeQualification entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeQualification entity, CancellationToken ct = default);
        Task DeleteAsync(EmployeeQualification entity, CancellationToken ct = default);
        Task UpdateEmployeeQualificationStatus(
    int qualificationId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
    }
}
