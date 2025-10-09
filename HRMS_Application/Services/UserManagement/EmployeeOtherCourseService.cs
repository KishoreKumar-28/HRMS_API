using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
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
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching EmployeeOtherCourses. LoggedInUserId={loggedInUserId}, " +
                            $"UserId={userId}, CompanyId={companyId}, BranchId={branchId}, EmployeeOtherCourseId={employeeOtherCourseId}, " +
                            $"IsActive={isActive}, SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            var (entities, totalCount) = await _employeeOtherCourseRepo.GetEmployeeOtherCoursesAsync(
                userId, isActive, pageNo, pageSize, companyId, branchId, ct);

            // (keep your existing filters)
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

            if (employeeOtherCourseId.HasValue)
            {
                entities = entities.Where(c => c.CourseId == employeeOtherCourseId.Value).ToList();
                totalCount = entities.Count();
            }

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

            var result = entities.Select(c => new EmployeeOtherCourseDto
            {
                CourseId = c.CourseId,
                UserId = c.UserId,
                Qualification = c.Qualification,
                Institute = c.Institute,
                YearOfPassing = c.YearOfPassing,
                CourseAppraisal = c.CourseAppraisal,
                StatusId = c.StatusId,
                StatusName = c.StatusNavigation?.StatusAction,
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
                UserId = dto.UserId,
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

           
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeOtherCourse),
                entity.CourseId.ToString(),
                oldValue: null,
                newValue: auditData,
                reasonText: "Created new employee other course",
                userId,
                ct);

           
            entity.ReasonId = reasonId;
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

           
            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> UpdateEmployeeOtherCourseAsync(
      EmployeeOtherCourseUpdateDto dto,
      int userId,
      CancellationToken ct = default)
        {
            // 1️⃣ Fetch existing entity
            var entity = await _employeeOtherCourseRepo.GetByIdAsync(dto.CourseId, ct)
                ?? throw new KeyNotFoundException($"Course {dto.CourseId} not found.");

            // Take a snapshot for audit logging (without navigation properties)
            var oldSnapshot = new
            {
                entity.CourseId,
                entity.Qualification,
                entity.Institute,
                entity.YearOfPassing,
                entity.CourseAppraisal,
                entity.IsOtherCourse,
                entity.StatusId,
                entity.ReasonId,
                entity.EditedBy,
                entity.EditedAt
            };

            // 2️⃣ Update entity fields
            entity.Qualification = dto.Qualification;
            entity.Institute = dto.Institute;
            entity.YearOfPassing = dto.YearOfPassing;
            entity.CourseAppraisal = dto.CourseAppraisal;
            entity.IsOtherCourse = dto.IsOtherCourse;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            // 3️⃣ Set status to Pending
            var pendingStatus = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found.");

            entity.StatusId = pendingStatus.StatusId;

            // 4️⃣ Save updated entity
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            // 5️⃣ Log audit entry
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeOtherCourse),
                entity.CourseId.ToString(),
                oldSnapshot,  // safe snapshot
                new
                {
                    entity.CourseId,
                    entity.Qualification,
                    entity.Institute,
                    entity.YearOfPassing,
                    entity.CourseAppraisal,
                    entity.IsOtherCourse,
                    entity.StatusId,
                    entity.ReasonId,
                    entity.EditedBy,
                    entity.EditedAt
                },
                dto.ReasonToEdit ?? "Employee Other Course Updated",
                userId,
                ct
            );

            // 6️⃣ Update ReasonId after logging
            entity.ReasonId = reasonId;
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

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
        public async Task UpdateEmployeeOtherCourseStatus(
    int courseId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default)
        {
            if (courseId <= 0)
                throw new ArgumentException("Invalid course ID.", nameof(courseId));

            if (statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            var course = await _employeeOtherCourseRepo.GetByIdAsync(courseId, cancellationToken);

            if (course == null)
                throw new KeyNotFoundException("Employee other course record not found.");

            var newStatus = await _employeeOtherCourseRepo.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _employeeOtherCourseRepo.GetStatusByAction("Pending", cancellationToken);
            var approvedStatus = await _employeeOtherCourseRepo.GetStatusByAction("Approved", cancellationToken);
            var rejectedStatus = await _employeeOtherCourseRepo.GetStatusByAction("Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");

            // Validate allowed transitions
            if (course.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // Pending → Approved / Rejected
            }
            else if (course.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // Rejected → Approved
            }
            else if (course.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The record is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {course.StatusId} to {newStatus.StatusId}.");
            }

            // Create a lightweight object for audit logging (no navigation properties → no cycles)
            var oldValue = JsonSerializer.Serialize(new
            {
                course.CourseId,
                course.UserId,
                course.Qualification,
                course.Institute,
                course.YearOfPassing,
                course.StatusId,
                course.CreatedAt,
                course.EditedAt,
                course.EditedBy
            });

            // Update entity
            course.StatusId = newStatus.StatusId;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(new
            {
                course.CourseId,
                course.UserId,
                course.Qualification,
                course.Institute,
                course.YearOfPassing,
                course.StatusId,
                course.CreatedAt,
                course.EditedAt,
                course.EditedBy
            });

            // Audit log
            await _auditRepository.AddAsync(
                TableConstants.EmployeeOtherCourse,
                course.CourseId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Employee Other Course Record",
                userId);

            // Save status update
            await _employeeOtherCourseRepo.UpdateEmployeeOtherCourseStatus(courseId, statusId, userId, cancellationToken);
        }

    }
}
