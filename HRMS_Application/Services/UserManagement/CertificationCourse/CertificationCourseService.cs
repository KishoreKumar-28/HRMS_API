using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement.CertificationCourse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement.CertificationCourse
{
    public class CertificationCourseService : ICertificationCourseService
    {
        private readonly ICertificationCourseRepository _repo;
        private readonly IAuditRepository _audit;

        public CertificationCourseService(ICertificationCourseRepository repository, IAuditRepository audit)
        {
            _repo = repository;
            _audit = audit;
        }

        public async Task AddCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            int user = dto.UserId.HasValue && dto.UserId.Value > 0 ? dto.UserId.Value : userId;

            if (dto.UserId.HasValue && dto.UserId.Value > 0)
            {
                bool exists = await _repo.IsActiveUserExists(user, cancellationToken);
                if (!exists)
                {
                    throw new InvalidOperationException(
                        $"User with ID {user} does not exist or is inactive.");
                }
            }

            if (string.IsNullOrWhiteSpace(dto.CertificationCourseName))
                throw new ArgumentException("Certification course name cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.InstituteName))
                throw new ArgumentException("Institute name cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.ValidUpto))
                throw new ArgumentException("Valid Upto cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.YearOfPassing))
                throw new ArgumentException("Year of Passing cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.CourseAppraisal))
                throw new ArgumentException("Course Appraisal cannot be empty or whitespace.");


            var course = new HRMS_Domain.Models.Entity.CertificationCourse
            {
                IsCertification = dto.IsCertification,
                CertificationCourseName = dto.CertificationCourseName,               
                InstituteName = dto.InstituteName,
                ValidUpto = dto.ValidUpto,
                YearOfPassing = dto.YearOfPassing,
                CourseAppraisal = dto.CourseAppraisal,
                Status = true,
                UserId = user,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var newValueJson = JsonSerializer.Serialize(course);

            var auditId = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), null, newValueJson, "New Certification Course Added", userId);

            course.ReasonId = auditId;

            await _repo.AddCertificationCourse(course, userId, cancellationToken);
        }

        public async Task UpdateCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            var course = await _repo.GetCertificationCourseById(dto.CourseId.Value);

            var oldValue = JsonSerializer.Serialize(course);

            course.IsCertification = dto.IsCertification;
            course.CertificationCourseName = dto.CertificationCourseName;
            course.InstituteName = dto.InstituteName;
            course.ValidUpto = dto.ValidUpto;
            course.YearOfPassing = dto.YearOfPassing;
            course.CourseAppraisal = dto.CourseAppraisal;            
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(course);

            var auditlog = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), oldValue, newValue, "Certification Course Updated", userId);
            course.ReasonId = auditlog;

            await _repo.UpdateCertificationCourse(course, userId, cancellationToken);
        }

        public async Task<PagedResult<CertificationCourseGetDto>> GetCertificationCourses(
    int userId,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            var (courses, totalCount) = await _repo.GetCertificationCourses(
                userId, courseId, pageNo, pageSize, cancellationToken);

            var result = courses.Select(course => new CertificationCourseGetDto
            {
                CourseId = course.CourseId,
                CertificationCourseName = course.CertificationCourseName,
                IsCertification = course.IsCertification,
                Institute = course.Institute,
                InstituteName = course.InstituteName,
                ValidUpto = course.ValidUpto,
                YearOfPassing = course.YearOfPassing,
                CourseAppraisal = course.CourseAppraisal,
                StatusId = course.StatusId,
                StatusName = course.StatusNavigation?.StatusAction,
                CreatedAt = course.CreatedAt,
                EditedAt = course.EditedAt,
                IsActive = course.IsActive,
                CreatedByName = course.CreatedByNavigation?.UserName,
                EditedByName = course.EditedByNavigation?.UserName,
                UserName = course.User?.UserName
            });

            return new PagedResult<CertificationCourseGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };

        }

        public async Task DeleteCertificationCourse(int courseId, int userId, CancellationToken cancellationToken = default)
        {
            if(courseId == 0)
            {
                throw new ArgumentNullException(nameof(courseId));
            }

            var course = await _repo.GetCertificationCourseById(courseId);

            if (course == null)
            {
                throw new KeyNotFoundException("Certification course not found.");
            }

            if (course.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own certification courses.");
            }

            var oldValue = JsonSerializer.Serialize(course);

            course.IsActive = false;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(course);

            var auditlog = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), oldValue, newValue, "Certification Course Deleted (Soft Delete)", userId);

            await _repo.DeleteCertificationCourse(course, userId, cancellationToken);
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

            var course = await _repo.GetCertificationCourseById(courseId);

            if (course == null)
                throw new KeyNotFoundException("Certification course not found.");

            var newStatus = await _repo.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByAction("Pending", cancellationToken);
            var approvedStatus = await _repo.GetStatusByAction("Approved", cancellationToken);
            var rejectedStatus = await _repo.GetStatusByAction("Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
            {
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            }

            if (course.StatusId == pendingStatus.StatusId &&
               (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                
            }
            else if (course.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                            
            }
            else if (course.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The course is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {course.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(course);

            course.StatusId = newStatus.StatusId;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(course);

            var auditLog = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), oldValue, newValue, $"{newStatus.StatusAction} Certification Course", userId);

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

        public async Task<PagedResult<CertificationCourseGetDto>> GetCertificationCoursesCombined(
    int? userId = null,
    int? statusId = null,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            var (courses, totalCount) = await _repo.GetCertificationCoursesCombined(
                userId, statusId, courseId, pageNo, pageSize, cancellationToken);

            var result = courses.Select(course => new CertificationCourseGetDto
            {
                CourseId = course.CourseId,
                CertificationCourseName = course.CertificationCourseName,
                IsCertification = course.IsCertification,
                Institute = course.Institute,
                InstituteName = course.InstituteName,
                ValidUpto = course.ValidUpto,
                YearOfPassing = course.YearOfPassing,
                CourseAppraisal = course.CourseAppraisal,
                StatusId = course.StatusId,
                StatusName = course.StatusNavigation?.StatusAction,
                CreatedAt = course.CreatedAt,
                EditedAt = course.EditedAt,
                IsActive = course.IsActive,
                CreatedByName = course.CreatedByNavigation?.UserName,
                EditedByName = course.EditedByNavigation?.UserName,
                UserName = course.User?.UserName
            });

            return new PagedResult<CertificationCourseGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

    }
}
