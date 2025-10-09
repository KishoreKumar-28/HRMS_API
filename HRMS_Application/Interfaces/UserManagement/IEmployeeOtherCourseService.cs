using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IEmployeeOtherCourseService
    {
        Task<PagedResult<EmployeeOtherCourseDto>> GetEmployeeOtherCoursesAsync(
     int loggedInUserId,
     int? userId = null,
     int? employeeOtherCourseId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken ct = default);

        Task<bool> CreateEmployeeOtherCourseAsync(
            EmployeeOtherCourseInDto dto,
            int userId,
            CancellationToken ct = default);

        Task<bool> UpdateEmployeeOtherCourseAsync(
            EmployeeOtherCourseUpdateDto dto,
            int userId,
            CancellationToken ct = default);

        Task<bool> DeleteEmployeeOtherCourseAsync(
            int courseId,
            int deletedBy,
            string reasonText,
            CancellationToken ct = default);

    Task UpdateEmployeeOtherCourseStatus(
     int courseId,
     int statusId,
     int userId,
     CancellationToken cancellationToken = default);
    }
}
