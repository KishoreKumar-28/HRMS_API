using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IEmployeeOtherCourseData
    {
        Task<(IEnumerable<EmployeeOtherCourse> Courses, int TotalCount)> GetEmployeeOtherCoursesAsync(
      int? userId = null,
      bool? isActive = null,
      int pageNo = 1,
      int pageSize = 10,
      Guid? companyId = null,
      short? branchId = null,
      CancellationToken ct = default);

        Task<EmployeeOtherCourse?> GetByIdAsync(int courseId, CancellationToken ct = default);

        Task<EmployeeOtherCourse> AddAsync(EmployeeOtherCourse entity, CancellationToken ct = default);

        Task UpdateAsync(EmployeeOtherCourse entity, CancellationToken ct = default);

        Task DeleteAsync(EmployeeOtherCourse entity, CancellationToken ct = default);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
        Task UpdateEmployeeOtherCourseStatus(
    int courseId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default);
    }
}
