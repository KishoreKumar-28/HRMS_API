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
        Task<(IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse> Courses, int TotalCount)> GetCertificationCourses(
   int userId,
   int? courseId = null,
   int pageNo = 1,
   int pageSize = 10,
   CancellationToken cancellationToken = default);
        Task<HRMS_Domain.Models.Entity.CertificationCourse> GetCertificationCourseById(int courseId);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
        Task<bool> IsActiveUserExists(int userId, CancellationToken cancellationToken = default);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse>> GetCertificationCoursesByStatus(int? courseId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse> Courses, int TotalCount)> GetCertificationCoursesCombined(
    int? userId = null,
    int? statusId = null,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default);

    }
}