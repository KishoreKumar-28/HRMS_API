using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeOtherCourseService : IEmployeeOtherCourseService
    {
        private readonly IEmployeeOtherCourseData _employeeOtherCourseRepo;

        public EmployeeOtherCourseService(IEmployeeOtherCourseData employeeOtherCourseRepo)
        {
            _employeeOtherCourseRepo = employeeOtherCourseRepo;
        }

        public async Task<IEnumerable<EmployeeOtherCourseDto>> GetEmployeeOtherCoursesAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _employeeOtherCourseRepo.GetEmployeeOtherCoursesAsync(userId, isActive, ct);
        }

        public async Task<bool> CreateEmployeeOtherCourseAsync(EmployeeOtherCourseInDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _employeeOtherCourseRepo.CreateEmployeeOtherCourseAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> UpdateEmployeeOtherCourseAsync(EmployeeOtherCourseUpdateDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _employeeOtherCourseRepo.UpdateEmployeeOtherCourseAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> DeleteEmployeeOtherCourseAsync(int courseId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _employeeOtherCourseRepo.DeleteEmployeeOtherCourseAsync(courseId, deletedBy, reasonText, ct);
        }
    }
}
