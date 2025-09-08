using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CertificationCourse;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.CertificationCourseRepository
{
    public class CertificationCourseRepository : ICertificationCourseRepository
    {
        private readonly HRMSDbContext _context;

        public CertificationCourseRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            
            var course = new CertificationCourse
            {
                IsCertification = dto.IsCertification,
                CertificationCourseName = dto.CertificationCourseName,
                Institute = dto.Institute,
                InstituteName = dto.InstituteName,
                ValidUpto = dto.ValidUpto,
                YearOfPassing = dto.YearOfPassing,
                CourseAppraisal = dto.CourseAppraisal,
                StatusId = 1,
                UserId = userId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.CertificationCourses.Add(course);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(course);

            var reason = new Reason
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId,
                OldValue = null,
                NewValue = newValueJson,
                ReasonText = "New Certification Course Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.ReasonId;
            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var course = await _context.CertificationCourses
                .FirstOrDefaultAsync(c => c.CourseId == dto.CourseId && c.IsActive == true, cancellationToken);

            if (course == null)
            {
                throw new KeyNotFoundException("Certification course not found.");
            }

            if (course.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own certification courses.");
            }

            var oldValue = JsonSerializer.Serialize(course);
            
            course.IsCertification = dto.IsCertification;
            course.CertificationCourseName = dto.CertificationCourseName;
            course.Institute = dto.Institute;
            course.InstituteName = dto.InstituteName;
            course.ValidUpto = dto.ValidUpto;
            course.YearOfPassing = dto.YearOfPassing;
            course.CourseAppraisal = dto.CourseAppraisal;
            course.StatusId = 1;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(course);

            var reason = new Reason
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId,
                OldValue = oldValue,
                NewValue = newValue,
                ReasonText = "Certification Course Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.ReasonId;
            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<IEnumerable<CertificationCourse>> GetCertificationCourses(int userId, int? courseId = null, CancellationToken cancellationToken = default)
        {
            IQueryable<CertificationCourse> query = _context.CertificationCourses
                .Where(c => c.IsActive == true && c.UserId == userId);

            if (courseId.HasValue)
            {
                query = query.Where(c => c.CourseId == courseId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task DeleteCertificationCourse(int courseId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var course = await _context.CertificationCourses
                .FirstOrDefaultAsync(c => c.CourseId == courseId && c.IsActive == true, cancellationToken);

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

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(course);

            var reason = new Reason
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId,
                OldValue = oldValue,
                NewValue = newValue,
                ReasonText = "Certification Course Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.ReasonId;
            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var course = await _context.CertificationCourses
                .FirstOrDefaultAsync(c => c.CourseId == courseId && c.IsActive == true, cancellationToken);

            if (course == null)
            {
                throw new KeyNotFoundException("Certification course not found.");
            }

            if (statusId < 1 || statusId > 3)
            {
                throw new ArgumentException("Invalid status ID. Allowed values are: 1 (Pending), 2 (Approved), 3 (Rejected).");
            }

            if (course.StatusId == 1 && (statusId == 2 || statusId == 3))
            {
                // pending to approve or reject
            }
            else if (course.StatusId == 3 && statusId == 2)
            {
                // reject to approve                
            }
            else if (course.StatusId == statusId)
            {
                throw new InvalidOperationException("The course is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException($"Invalid status transition from {course.StatusId} to {statusId}.");
            }

            var oldValue = JsonSerializer.Serialize(course);
            
            course.StatusId = statusId;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(course);

            var reason = new Reason
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId,
                OldValue = oldValue,
                NewValue = newValue,
                ReasonText = statusId == 2 ? "Certification Course Approved" :
                     statusId == 3 ? "Certification Course Rejected" :
                     "Certification Course Status Changed",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.ReasonId;
            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<CertificationCourse>>GetCertificationCoursesByStatus(int? courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {            
            if (statusId < 1 || statusId > 3)
            {
                throw new ArgumentException("Invalid status ID. Allowed values are: 1 (Pending), 2 (Approved), 3 (Rejected).");
            }

            IQueryable<CertificationCourse> query = _context.CertificationCourses
                .Where(c => c.IsActive == true && c.StatusId == statusId);

            if (courseId.HasValue && courseId.Value > 0)
            {
                query = query.Where(c => c.CourseId == courseId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }
    }
}
