using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Logging;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeQualificationService : IEmployeeQualificationService
    {
        private readonly IEmployeeQualificationData _repo;
        private readonly HRMSDbContext _context;
        private readonly IAuditRepository _auditRepository;
        public EmployeeQualificationService(IEmployeeQualificationData employeeQualificationRepo, HRMSDbContext hRMSDbContext, IAuditRepository auditRepository)
        {
            _repo = employeeQualificationRepo;
            _context = hRMSDbContext;
            _auditRepository = auditRepository;
        }

        public async Task<PagedResult<EmployeeQualificationDto>> GetEmployeeQualificationsAsync(
    int? userId = null,
    bool? isActive = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching EmployeeQualifications. UserId={userId}, IsActive={isActive}, PageNo={pageNo}, PageSize={pageSize}");

            var (entities, totalCount) = await _repo.GetAsync(userId, isActive, pageNo, pageSize, ct);

            var result = entities.Select(q => new EmployeeQualificationDto
            {
                QualificationId = q.QualificationId,
                UserId = q.UserId,
                Qualification = q.Qualification,
                Specialization = q.Specialization,
                University = q.University,
                Institute = q.Institute,
                MediumOfInstruction = q.MediumOfInstruction,
                YearOfPassing = q.YearOfPassing,
                CourseType = q.CourseType,
                StatusId = q.StatusId,
                CourseAppraisal = q.CourseAppraisal,
                IsActive = q.IsActive,
                CreatedBy = q.CreatedBy,
                CreatedByName = q.CreatedByNavigation?.UserName,
                EditedBy = q.EditedBy,
                EditedByName = q.EditedByNavigation?.UserName,
                CreatedAt = q.CreatedAt,
                EditedAt = q.EditedAt,
                ReasonId = q.ReasonId
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} employee qualifications. TotalCount={totalCount}");

            return new PagedResult<EmployeeQualificationDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> CreateEmployeeQualificationAsync(EmployeeQualificationInDto dto, int userId, CancellationToken ct = default)
        {
          

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                         ?? throw new Exception("Pending status not found.");

            var entity = new EmployeeQualification
            {
                UserId = userId,
                Qualification = dto.Qualification,
                Specialization = dto.Specialization,
                University = dto.University,
                Institute = dto.Institute,
                MediumOfInstruction = dto.MediumOfInstruction,
                YearOfPassing = dto.YearOfPassing,
                CourseType = dto.CourseType,
                CourseAppraisal = dto.CourseAppraisal,
                StatusId = status.StatusId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

           
            await _repo.AddAsync(entity, ct);

           
            var auditData = new
            {
                entity.QualificationId,
                entity.UserId,
                entity.Qualification,
                entity.Specialization,
                entity.University,
                entity.Institute,
                entity.MediumOfInstruction,
                entity.YearOfPassing,
                entity.CourseType,
                entity.CourseAppraisal,
                entity.StatusId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt
            };

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeQualification),
                entity.QualificationId.ToString(),
                oldValue: null,
                newValue: auditData,
                reasonText: "Created new employee qualification",
                userId,
                ct
            );

           
            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }


        public async Task<bool> UpdateEmployeeQualificationAsync(EmployeeQualificationUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(dto.QualificationId, ct)
                         ?? throw new KeyNotFoundException($"Qualification {dto.QualificationId} not found.");

            var oldSnapshot = entity;

            entity.Qualification = dto.Qualification;
            entity.Specialization = dto.Specialization;
            entity.University = dto.University;
            entity.Institute = dto.Institute;
            entity.MediumOfInstruction = dto.MediumOfInstruction;
            entity.YearOfPassing = dto.YearOfPassing;
            entity.CourseType = dto.CourseType;
            entity.CourseAppraisal = dto.CourseAppraisal;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);


            var reasonId = await _auditRepository.AddAsync(nameof(EmployeeQualification),
                entity.QualificationId.ToString(),
                oldValue: null,
                newValue: entity,
                reasonText: "Created new employee other course",
                userId,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(qualificationId, ct)
                         ?? throw new KeyNotFoundException($"Qualification {qualificationId} not found.");

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            

            var reasonId = await _auditRepository.AddAsync(nameof(EmployeeOtherCourse),
                entity.QualificationId.ToString(),
                oldValue: oldSnapshot,
                newValue: entity,
                reasonText: reasonText ?? "Soft deleted employee other course",
                deletedBy,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
    }
}
