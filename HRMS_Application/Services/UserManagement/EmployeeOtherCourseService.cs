using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeOtherCourseService : IEmployeeOtherCourseService
    {
        private readonly IEmployeeOtherCourseData _employeeOtherCourseRepo;
        private readonly IAuditRepository _auditRepository;
        private readonly HRMSDbContext _context;
        public EmployeeOtherCourseService(IEmployeeOtherCourseData employeeOtherCourseRepo, IAuditRepository auditRepository, HRMSDbContext context)
        {
            _auditRepository = auditRepository;
            _employeeOtherCourseRepo = employeeOtherCourseRepo;
            _context = context;
        }

        public async Task<IEnumerable<EmployeeOtherCourseDto>> GetEmployeeOtherCoursesAsync(
        int? userId = null,
        bool? isActive = null,
        CancellationToken ct = default)
        {
            var entities = await _employeeOtherCourseRepo.GetEmployeeOtherCoursesAsync(userId, isActive, ct);

            // map to DTO with user names
            var result = from c in entities
                         join createdByUser in _context.Users on c.CreatedBy equals createdByUser.UserId into createdByGroup
                         from createdByUser in createdByGroup.DefaultIfEmpty()
                         join editedByUser in _context.Users on c.EditedBy equals editedByUser.UserId into editedByGroup
                         from editedByUser in editedByGroup.DefaultIfEmpty()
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
                             CreatedByName = createdByUser?.UserName,
                             EditedBy = c.EditedBy,
                             EditedByName = editedByUser?.UserName,
                             CreatedAt = c.CreatedAt,
                             EditedAt = c.EditedAt,
                             ReasonId = c.ReasonId,
                             IsOtherCourse = c.IsOtherCourse
                         };

            return result.ToList();
        }

        public async Task<bool> CreateEmployeeOtherCourseAsync(
            EmployeeOtherCourseInDto dto,
            int userId,
            CancellationToken ct = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            // 1️⃣ Get status
            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found in the database.");

            // 2️⃣ Create entity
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

          
            await _employeeOtherCourseRepo.AddAsync(entity, ct);

            
            var auditData = new
            {
                entity.CourseId,
                entity.UserId,
                entity.Qualification,
                entity.Institute,
                entity.YearOfPassing,
                entity.CourseAppraisal,
                entity.StatusId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.IsOtherCourse
            };

            // 5️⃣ Save audit log
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeOtherCourse),
                entity.CourseId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(auditData),
                reasonText: "Created new employee other course",
                userId,
                ct);

            // 6️⃣ Update entity with ReasonId
            entity.ReasonId = reasonId;
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            // 7️⃣ Commit transaction
            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> UpdateEmployeeOtherCourseAsync(
            EmployeeOtherCourseUpdateDto dto,
            int userId,
            CancellationToken ct = default)
        {
            var entity = await _employeeOtherCourseRepo.GetByIdAsync(dto.CourseId, ct)
                ?? throw new KeyNotFoundException($"Course {dto.CourseId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.Qualification = dto.Qualification;
            entity.Institute = dto.Institute;
            entity.YearOfPassing = dto.YearOfPassing;
            entity.CourseAppraisal = dto.CourseAppraisal;
            entity.IsOtherCourse = dto.IsOtherCourse;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeOtherCourse),
                entity.CourseId.ToString(),
                oldValue: oldSnapshot,
                newValue: JsonSerializer.Serialize(entity),
                reasonText: "Updated employee other course",
                userId,
                ct);

            entity.ReasonId = reasonId;
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> DeleteEmployeeOtherCourseAsync(
            int courseId,
            int deletedBy,
            string reasonText,
            CancellationToken ct = default)
        {
            var entity = await _employeeOtherCourseRepo.GetByIdAsync(courseId, ct)
                ?? throw new KeyNotFoundException($"Course {courseId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeOtherCourse),
                entity.CourseId.ToString(),
                oldValue: oldSnapshot,
                newValue: JsonSerializer.Serialize(entity),
                reasonText: reasonText ?? "Soft deleted employee other course",
                deletedBy,
                ct);

            entity.ReasonId = reasonId;
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }
    }
}
