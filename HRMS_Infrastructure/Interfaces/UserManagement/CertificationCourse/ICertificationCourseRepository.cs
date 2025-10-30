using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement.CertificationCourse
{
    public interface ICertificationCourseRepository
    {
        Task AddCertificationCourse(HRMS_Domain.Models.Entity.CertificationCourse dto, int userId, CancellationToken cancellationToken = default);

        Task UpdateCertificationCourse(HRMS_Domain.Models.Entity.CertificationCourse course, int userId, CancellationToken cancellationToken = default);
        Task DeleteCertificationCourse(HRMS_Domain.Models.Entity.CertificationCourse course, int userId, CancellationToken cancellationToken = default);

        Task<Guid> GetCompanyIdByUserIdAsync(int userId, CancellationToken ct = default);
        Task SoftDeleteUserCourses(int userId, CancellationToken cancellationToken = default);
        Task<HRMS_Domain.Models.Entity.CertificationCourse> GetCertificationCourseById(int courseId);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
        Task<bool> IsActiveUserExists(int userId, CancellationToken cancellationToken = default);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<bool> CertificationCourseExistsAsync(int userId, string certificationCourseName, CancellationToken cancellationToken = default);


        Task<(IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse> Courses, int TotalCount)> GetCertificationCoursesAsync(
     int userId,
     int? courseId = null,
     int? targetUserId = null,
     string? searchText = null,
     int? pageNo = 1,
     int? pageSize = 10,
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken cancellationToken = default);

    }
}