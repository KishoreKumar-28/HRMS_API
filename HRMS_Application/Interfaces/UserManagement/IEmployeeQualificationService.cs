using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IEmployeeQualificationService
    {
        Task<PagedResult<EmployeeQualificationDto>> GetEmployeeQualificationsAsync(
      int loggedInUserId,
      int? userId = null,
      int? qualificationId = null,
      bool? isActive = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      Guid? companyId = null,
      short? branchId = null,
      CancellationToken ct = default);
        Task<bool> CreateEmployeeQualificationAsync(EmployeeQualificationInDto dto, int userId, CancellationToken ct = default);
        Task<bool> UpdateEmployeeQualificationAsync(EmployeeQualificationUpdateDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default);
        Task UpdateEmployeeQualificationStatus(
    int qualificationId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default);
        Task<List<PendingApprovalDto>> GetPendingEmployeeQualificationsAsync(CancellationToken ct = default);
    }
}
