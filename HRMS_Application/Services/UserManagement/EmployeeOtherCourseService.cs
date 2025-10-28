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

            var (entities, _) = await _employeeOtherCourseRepo.GetEmployeeOtherCoursesAsync(
                userId, isActive, pageNo, pageSize, companyId, branchId, ct);

            
            entities = entities.Where(c => c.IsActive==true).ToList();


          
            entities = entities.Where(c =>
                (!string.IsNullOrWhiteSpace(c.Qualification)) ||
                (!string.IsNullOrWhiteSpace(c.Institute)) ||
                (c.YearOfPassing.HasValue) ||
                (!string.IsNullOrWhiteSpace(c.CourseAppraisal))
            ).ToList();


            
            if (userId.HasValue)
                entities = entities.Where(c => c.UserId == userId.Value).ToList();
            else
                entities = entities.Where(c => c.UserId == loggedInUserId).ToList();

           
            if (employeeOtherCourseId.HasValue)
                entities = entities.Where(c => c.CourseId == employeeOtherCourseId.Value).ToList();

           
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lower = searchText.Trim().ToLower();
                entities = entities.Where(c =>
                    (!string.IsNullOrWhiteSpace(c.Qualification) && c.Qualification.ToLower().Contains(lower)) ||
                    (!string.IsNullOrWhiteSpace(c.Institute) && c.Institute.ToLower().Contains(lower)) ||
                    (!string.IsNullOrWhiteSpace(c.CreatedByNavigation?.UserName) && c.CreatedByNavigation.UserName.ToLower().Contains(lower)) ||
                    (!string.IsNullOrWhiteSpace(c.EditedByNavigation?.UserName) && c.EditedByNavigation.UserName.ToLower().Contains(lower))
                ).ToList();
            }

            int totalCount = entities.Count();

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

            AppLogger.Debug($"[Service] Returned {result.Count()} active valid records.");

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
     int loggedInUserId,
     CancellationToken ct = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var effectiveUserId = dto.UserId > 0 ? dto.UserId : loggedInUserId;

            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found.");

            
            var existingRecords = await _context.EmployeeOtherCourses
                .Where(c => c.UserId == effectiveUserId)
                .ToListAsync(ct);

           
            foreach (var record in existingRecords)
            {
                record.IsActive = false;
                record.EditedBy = loggedInUserId;
                record.EditedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(ct);

            
            var entity = new EmployeeOtherCourse
            {
                UserId = effectiveUserId,
                Qualification = dto.IsEmployeeOtherCourse ? dto.Qualification : null,
                Institute = dto.IsEmployeeOtherCourse ? dto.Institute : null,
                YearOfPassing = dto.IsEmployeeOtherCourse ? dto.YearOfPassing : null,
                CourseAppraisal = dto.IsEmployeeOtherCourse ? dto.CourseAppraisal : null,
                StatusId = status.StatusId,
                IsActive = true,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsOtherCourse = dto.IsEmployeeOtherCourse
            };

            await _employeeOtherCourseRepo.AddAsync(entity, ct);

            // ✅ Audit log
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
                newValue: JsonSerializer.Serialize(auditData),
                reasonText: dto.IsEmployeeOtherCourse
                    ? "Employee other course details provided"
                    : "User marked 'No' for other courses",
                loggedInUserId,
                ct);

            entity.ReasonId = reasonId;
            await _employeeOtherCourseRepo.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> UpdateEmployeeOtherCourseAsync(
      EmployeeOtherCourseUpdateDto dto,
      int loggedInUserId,
      CancellationToken ct = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found.");

            
            var existingRecords = await _context.EmployeeOtherCourses
                .Where(x => x.UserId == dto.UserId && x.IsActive == true)
                .ToListAsync(ct);

            foreach (var record in existingRecords)
            {
                record.IsActive = false;
                record.EditedBy = loggedInUserId;
                record.EditedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(ct);

            
            var entity = new EmployeeOtherCourse
            {
                UserId = dto.UserId,
                Qualification = dto.IsEmployeeOtherCourse ? dto.Qualification : null,
                Institute = dto.IsEmployeeOtherCourse ? dto.Institute : null,
                YearOfPassing = dto.IsEmployeeOtherCourse ? dto.YearOfPassing : null,
                CourseAppraisal = dto.IsEmployeeOtherCourse ? dto.CourseAppraisal : null,
                StatusId = status.StatusId,
                IsActive = true,
                IsOtherCourse = dto.IsEmployeeOtherCourse,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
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
                entity.IsOtherCourse,
                entity.CreatedBy,
                entity.CreatedAt
            };

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeOtherCourse),
                entity.CourseId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(auditData),
                reasonText: dto.IsEmployeeOtherCourse
                    ? "Employee other course details updated"
                    : "User updated - No other course",
                loggedInUserId,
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
