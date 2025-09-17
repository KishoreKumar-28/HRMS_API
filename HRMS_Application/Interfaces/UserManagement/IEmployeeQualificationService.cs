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
     int? userId = null,
     bool? isActive = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default);
        Task<bool> CreateEmployeeQualificationAsync(EmployeeQualificationInDto dto, int userId, CancellationToken ct = default);
        Task<bool> UpdateEmployeeQualificationAsync(EmployeeQualificationUpdateDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
