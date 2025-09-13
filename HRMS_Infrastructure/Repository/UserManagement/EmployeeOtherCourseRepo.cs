using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class EmployeeOtherCourseRepo : IEmployeeOtherCourseData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public EmployeeOtherCourseRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<EmployeeOtherCourseDto>> GetEmployeeOtherCoursesAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from c in _hRMSDbContext.EmployeeOtherCourses
                        join createdByUser in _hRMSDbContext.Users on c.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on c.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        where (!userId.HasValue || c.UserId == userId)
                           && (!isActive.HasValue || c.IsActive == isActive)
                        select new EmployeeOtherCourseDto
                        {
                            CourseId = c.CourseId,
                            UserId = c.UserId,
                            Qualification = c.Qualification,
                            Institute = c.Institute,
                            YearOfPassing = c.YearOfPassing,
                            CourseAppraisal = c.CourseAppraisal,
                            StatusId = c.StatusId,
                            IsActive = c.IsActive,
                            CreatedBy = c.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = c.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = c.CreatedAt,
                            EditedAt = c.EditedAt,
                            ReasonId = c.ReasonId,
                            IsOtherCourse = c.IsOtherCourse
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateEmployeeOtherCourseAsync(EmployeeOtherCourseInDto dto, int userId, CancellationToken ct = default)
        {
            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            
            var status = await _hRMSDbContext.Statuses
                 .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct);

            if (status == null)
                throw new Exception("Pending status not found in the database.");

            var entity = new EmployeeOtherCourse
            {
                UserId = userId,
                Qualification = dto.Qualification,
                Institute = dto.Institute,
                YearOfPassing = dto.YearOfPassing,
                CourseAppraisal = dto.CourseAppraisal,
                StatusId = status.StatusId,   
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsOtherCourse = dto.IsOtherCourse
            };

            _hRMSDbContext.EmployeeOtherCourses.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "EmployeeOtherCourse",
                RecordId = entity.CourseId.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = "Created new employee other course",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.AuditLogs.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _hRMSDbContext.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            return true;
        }


        public async Task<bool> UpdateEmployeeOtherCourseAsync(EmployeeOtherCourseUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.EmployeeOtherCourses.FindAsync(dto.CourseId);
            if (entity == null) throw new KeyNotFoundException($"Course {dto.CourseId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.Qualification = dto.Qualification;
            entity.Institute = dto.Institute;
            entity.YearOfPassing = dto.YearOfPassing;
            entity.CourseAppraisal = dto.CourseAppraisal;
            entity.IsOtherCourse = dto.IsOtherCourse;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = "EmployeeOtherCourse",
                RecordId = entity.CourseId.ToString(),
                OldValue = oldSnapshot,
                NewValue = newSnapshot,
                AuditInfo = dto.ReasonToEdit ?? "Updated employee other course",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.AuditLogs.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }

        public async Task<bool> DeleteEmployeeOtherCourseAsync(int courseId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.EmployeeOtherCourses.FindAsync(courseId);
            if (entity == null) throw new KeyNotFoundException($"Course {courseId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "EmployeeOtherCourse",
                RecordId = entity.CourseId.ToString(),
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = reasonText ?? "Soft deleted employee other course",
                EditBy = deletedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.AuditLogs.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }
    }
}
