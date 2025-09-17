using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Audit;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;


namespace HRMS_Application.Services.UserManagement
{
    public class PreviousEmploymentService : IPreviousEmploymentService
    {
        private readonly IPreviousEmployment _repo;
        private readonly IAuditRepository _auditRepo;
       private readonly HRMSDbContext _context;

        public PreviousEmploymentService(IPreviousEmployment previousEmploymentRepo, IAuditRepository auditRepository, HRMSDbContext context)
        {
            _repo = previousEmploymentRepo;
            _auditRepo = auditRepository;
           _context = context;
        }

        public async Task<PagedResult<PreviousEmploymentDto>> GetPreviousEmploymentsAsync(
     int? userId = null,
     int? roleId = null,
     int? designationId = null,
     bool? isActive = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching PreviousEmployments. UserId={userId}, RoleId={roleId}, DesignationId={designationId}, IsActive={isActive}, PageNo={pageNo}, PageSize={pageSize}");

            var (entities, totalCount) = await _repo.GetAsync(userId, roleId, designationId, isActive, pageNo, pageSize, ct);

            var result = entities.Select(p => new PreviousEmploymentDto
            {
                Id = p.Id,
                UserId = p.UserId,
                CompanyName = p.CompanyName,
                FromDate = p.FromDate,
                ToDate = p.ToDate,
                RoleId = p.RoleId,
                RoleName = p.Role?.RoleName,
                DesignationId = p.DesignationId,
                DesignationName = p.Designation?.DesignationName,
                Salary = p.Salary,
                FunctionalArea = p.FunctionalArea,
                Location = p.Location,
                Others = p.Others,
                StatusId = p.StatusId,
                IsActive = p.IsActive,
                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName,
                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName,
                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,
                ReasonId = p.ReasonId
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} previous employments. TotalCount={totalCount}");

            return new PagedResult<PreviousEmploymentDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> CreatePreviousEmploymentAsync(PreviousEmploymentInDto dto, int userId, CancellationToken ct = default)
        {
            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                         ?? throw new Exception("Pending status not found.");

            var entity = new PreviousEmployment
            {
                UserId = userId,
                CompanyName = dto.CompanyName,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                RoleId = dto.RoleId,
                DesignationId = dto.DesignationId,
                Salary = dto.Salary,
                FunctionalArea = dto.FunctionalArea,
                Location = dto.Location,
                Others = dto.Others,
                StatusId = status.StatusId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddAsync(entity, ct);

            var jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = false
            };

            var reasonId = await _auditRepo.AddAsync(
                nameof(PreviousEmployment),
                entity.Id.ToString(),
                oldValue: null,
                newValue: entity,
                reasonText: "Created new previous employment",
                userId,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> UpdatePreviousEmploymentAsync(PreviousEmploymentUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(dto.Id, ct)
                         ?? throw new KeyNotFoundException($"Previous employment record {dto.Id} not found.");

            var oldSnapshot = entity;

            entity.CompanyName = dto.CompanyName;
            entity.FromDate = dto.FromDate;
            entity.ToDate = dto.ToDate;
            entity.RoleId = dto.RoleId;
            entity.DesignationId = dto.DesignationId;
            entity.Salary = dto.Salary;
            entity.FunctionalArea = dto.FunctionalArea;
            entity.Location = dto.Location;
            entity.Others = dto.Others;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var reasonId = await _auditRepo.AddAsync(
                nameof(PreviousEmployment),
                entity.Id.ToString(),
                oldSnapshot,
                entity,
                reasonText:"Updated previous employment",
                userId,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeletePreviousEmploymentAsync(int id, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(id, ct)
                         ?? throw new KeyNotFoundException($"Previous employment record {id} not found.");

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var reasonId = await _auditRepo.AddAsync(
                nameof(PreviousEmployment),
                entity.Id.ToString(),
                oldSnapshot,
                entity,
                reasonText ?? "Soft deleted previous employment",
                deletedBy,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
    }
}
