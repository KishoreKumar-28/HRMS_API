using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IEmployeeOtherCourseService
    {
        Task<IEnumerable<EmployeeOtherCourseDto>> GetEmployeeOtherCoursesAsync(
        int? userId = null,
        bool? isActive = null,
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
    }
}
