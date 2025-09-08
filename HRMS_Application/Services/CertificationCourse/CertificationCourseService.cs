using HRMS_Application.Interfaces.CertificationCourse;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Infrastructure.Interfaces.CertificationCourse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CertificationCourse
{
    public class CertificationCourseService : ICertificationCourseService
    {
        private readonly ICertificationCourseRepository _repo;

        public CertificationCourseService(ICertificationCourseRepository repository)
        {
            _repo = repository;
        }

        public async Task AddCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
            await _repo.AddCertificationCourse(dto, userId, cancellationToken);
        }

        public async Task UpdateCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            await _repo.UpdateCertificationCourse(dto, userId, cancellationToken);
        }

        public async Task<IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse>> GetCertificationCourses(int userId, int? courseId = null, CancellationToken cancellationToken = default)
        {
            return await _repo.GetCertificationCourses(userId, courseId, cancellationToken);
        }

        public async Task DeleteCertificationCourse(int courseId, int userId, CancellationToken cancellationToken = default)
        {
            if(courseId == 0)
            {
                throw new ArgumentNullException(nameof(courseId));
            }
            await _repo.DeleteCertificationCourse(courseId, userId, cancellationToken);
        }

        // HR use
        public async Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if(courseId <= 0)
            {
                throw new ArgumentException("Invalid course ID.", nameof(courseId));
            }
            if(statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            await _repo.UpdateCertificationCourseStatus(courseId, statusId, userId, cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<HRMS_Domain.Models.Entity.CertificationCourse>> GetCertificationCoursesByStatus(int? courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if(statusId <= 0)
            {
                throw new ArgumentException("Invalid status ID.", nameof(statusId));
            }

            return await _repo.GetCertificationCoursesByStatus(courseId, statusId, userId, cancellationToken);
        }
    }
}
