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

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            var course = new CertificationCourse
            {
                IsCertification = dto.IsCertification,
                CertificationCourseName = dto.CertificationCourseName,
                Institute = dto.Institute,
                InstituteName = dto.InstituteName,
                ValidUpto = dto.ValidUpto,
                YearOfPassing = dto.YearOfPassing,
                CourseAppraisal = dto.CourseAppraisal,
                StatusId = status.StatusId,
                UserId = userId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.CertificationCourses.Add(course);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(course);

            var reason = new AuditLog
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "New Certification Course Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.AuditId;
            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var course = await _context.CertificationCourses
                .FirstOrDefaultAsync(c => c.CourseId == dto.CourseId && c.IsActive == true, cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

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
            course.StatusId = status.StatusId;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(course);

            var reason = new AuditLog
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Certification Course Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.AuditId;
            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<IEnumerable<CertificationCourseGetDto>> GetCertificationCourses(int userId, int? courseId = null, CancellationToken cancellationToken = default)
        {
            var query = from course in _context.CertificationCourses
                        join createdBy in _context.Users on course.CreatedBy equals createdBy.UserId
                        join user in _context.Users on course.UserId equals user.UserId
                        join status in _context.Statuses on course.StatusId equals status.StatusId
                        join editedBy in _context.Users on course.EditedBy equals editedBy.UserId into editedByGroup
                        from editedBy in editedByGroup.DefaultIfEmpty()

                        where course.IsActive == true && course.UserId == userId
                        select new CertificationCourseGetDto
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
                            StatusName = status.StatusAction,
                            CreatedAt = course.CreatedAt,
                            EditedAt = course.EditedAt,
                            IsActive = course.IsActive,
                            CreatedByName = createdBy.UserName,
                            EditedByName = editedBy != null ? editedBy.UserName : null,
                            UserName = user.UserName
                        };

            if (courseId.HasValue && courseId.Value > 0)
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

            var reason = new AuditLog
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId.ToString(), 
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Certification Course Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.AuditId;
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

            var newStatus = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusId == statusId, cancellationToken);

            if (newStatus == null)
            {
                throw new ArgumentException($"Status ID '{statusId}' not found in the database.");
            }

            var pendingStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            var approvedStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Approved", cancellationToken);
            var rejectedStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
            {
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            }

            if (course.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // pending → approve or reject
            }
            else if (course.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // reject → approve                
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

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(course);

            var reason = new AuditLog
            {
                TableName = TableConstants.CertificationCourse,
                RecordId = course.CourseId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = $"{newStatus.StatusAction} Certification Course",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            course.ReasonId = reason.AuditId;
            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<CertificationCourse>>GetCertificationCoursesByStatus(int? courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive == true, cancellationToken);

            if (status == null)
            {
                throw new ArgumentException($"Invalid StatusId: {statusId}. Allowed values must exist in Statuses table.");
            }

            if (status.StatusAction == "Pending")
            {
                // custom logic for pending if required
            }
            else if (status.StatusAction == "Approved")
            {
                // custom logic for approved if required
            }

            else if (status.StatusAction == "Rejected")
            {
                // custom logic for rejected if required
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
