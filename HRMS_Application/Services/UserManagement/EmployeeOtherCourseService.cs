using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Logging;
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

        public async Task<PagedResult<EmployeeOtherCourseDto>> GetEmployeeOtherCoursesAsync(
     int loggedInUserId,
     int? userId = null,
     int? employeeOtherCourseId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching EmployeeOtherCourses. LoggedInUserId={loggedInUserId}, " +
                            $"UserId={userId}, EmployeeOtherCourseId={employeeOtherCourseId}, IsActive={isActive}, " +
                            $"SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            // Fetch data from repository
            var (entities, totalCount) = await _employeeOtherCourseRepo.GetEmployeeOtherCoursesAsync(
                userId, isActive, pageNo, pageSize, ct);

            // Filter by userId if provided or loggedInUserId matches CreatedBy
            if (userId.HasValue)
            {
                entities = entities.Where(c => c.UserId == userId.Value).ToList();
                totalCount = entities.Count();
            }
            else
            {
                entities = entities.Where(c => c.UserId == loggedInUserId || c.UserId != 0).ToList();
                totalCount = entities.Count();
            }

            // Filter by employeeOtherCourseId if provided
            if (employeeOtherCourseId.HasValue)
            {
                entities = entities.Where(c => c.CourseId == employeeOtherCourseId.Value).ToList();
                totalCount = entities.Count();
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                entities = entities.Where(c =>
                    (c.Qualification != null && c.Qualification.ToLower().Contains(lowerSearch)) ||
                    (c.Institute != null && c.Institute.ToLower().Contains(lowerSearch)) ||
                    (c.CreatedByNavigation?.UserName != null && c.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                    (c.EditedByNavigation?.UserName != null && c.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
                ).ToList();

                totalCount = entities.Count();
            }

            // Map to DTO
            var result = entities.Select(c => new EmployeeOtherCourseDto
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
                CreatedByName = c.CreatedByNavigation?.UserName,
                EditedBy = c.EditedBy,
                EditedByName = c.EditedByNavigation?.UserName,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                ReasonId = c.ReasonId,
                IsOtherCourse = c.IsOtherCourse
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} employee other courses. TotalCount={totalCount}");

            return new PagedResult<EmployeeOtherCourseDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }


        public async Task<bool> CreateEmployeeOtherCourseAsync(
            EmployeeOtherCourseInDto dto,
            int userId,
            CancellationToken ct = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

           
            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found in the database.");

            var effectiveUserId = dto.UserId > 0
               ? dto.UserId
               : userId;

            var entity = new EmployeeOtherCourse
            {
                UserId = effectiveUserId,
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
                newValue: auditData,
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

            var oldSnapshot = entity;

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
                newValue: entity,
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

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeOtherCourse),
                entity.CourseId.ToString(),
                oldValue: oldSnapshot,
                newValue: entity,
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
