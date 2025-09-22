using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement.CertificationCourse
{
    public interface ICertificationCourseService
    {
        Task AddCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default);

        Task UpdateCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default);
        Task DeleteCertificationCourse(int courseId, int userId, CancellationToken cancellationToken = default);
        Task<PagedResult<CertificationCourseGetDto>> GetCertificationCourses(
    int userId,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default);
        Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse>> GetCertificationCoursesByStatus(int? courseId, int statusId, int userId, CancellationToken cancellationToken = default);

        Task<PagedResult<CertificationCourseGetDto>> GetCertificationCoursesCombined(
    int? userId = null,
    int? statusId = null,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default);
    }
}
