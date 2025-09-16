using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeFamilyService: IEmployeeFamilyService
    {
        private readonly IEmployeeFamilyData _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly HRMSDbContext _context;
        public EmployeeFamilyService(IEmployeeFamilyData employeeFamilyRepo, IAuditRepository auditRepository, HRMSDbContext context)
        {
            _repo = employeeFamilyRepo;
            _auditRepository = auditRepository;
            _context = context;
        }

        public async Task<IEnumerable<EmployeeFamilyDto>> GetEmployeeFamiliesAsync(
             int? userId = null,
             bool? isActive = null,
             CancellationToken ct = default)
        {
            var query = from f in _context.EmployeeFamilies
                        join createdByUser in _context.Users on f.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _context.Users on f.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        where (!userId.HasValue || f.UserId == userId)
                           && (!isActive.HasValue || f.IsActive == isActive)
                        select new EmployeeFamilyDto
                        {
                            FamilyId = f.FamilyId,
                            UserId = f.UserId,
                            MemberName = f.MemberName,
                            Relationship = f.Relationship,
                            DateOfBirth = f.DateOfBirth,
                            Occupation = f.Occupation,
                            IncomePerAnnum = f.IncomePerAnnum,
                            NomineeForPf = f.NomineeForPf,
                            PfsharePercentage = f.PfsharePercentage,
                            NomineeForGratuity = f.NomineeForGratuity,
                            GratuitySharePercentage = f.GratuitySharePercentage,
                            StatusId = f.StatusId,
                            IsActive = f.IsActive,
                            CreatedBy = f.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = f.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = f.CreatedAt,
                            EditedAt = f.EditedAt,
                            ReasonId = f.ReasonId
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateEmployeeFamilyAsync(EmployeeFamilyInDto dto, int userId, CancellationToken ct = default)
        {
            // 1. Fetch the default status (Pending)
            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found.");

            // 2. Create the EmployeeFamily entity
            var entity = new EmployeeFamily
            {
                UserId = userId,
                MemberName = dto.MemberName,
                Relationship = dto.Relationship,
                DateOfBirth = dto.DateOfBirth,
                Occupation = dto.Occupation,
                IncomePerAnnum = dto.IncomePerAnnum,
                NomineeForPf = dto.NomineeForPf,
                PfsharePercentage = dto.PfsharePercentage,
                NomineeForGratuity = dto.NomineeForGratuity,
                GratuitySharePercentage = dto.GratuitySharePercentage,
                StatusId = status.StatusId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            // 3. Save entity to DB
            await _repo.AddAsync(entity, ct);

            // 4. Prepare audit log data (serialize only relevant properties)
            var auditData = new
            {
                entity.FamilyId,
                entity.UserId,
                entity.MemberName,
                entity.Relationship,
                entity.DateOfBirth,
                entity.Occupation,
                entity.IncomePerAnnum,
                entity.NomineeForPf,
                entity.PfsharePercentage,
                entity.NomineeForGratuity,
                entity.GratuitySharePercentage,
                entity.StatusId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt
            };
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeFamily),
                entity.FamilyId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(auditData),
                reasonText: "Created new employee family record",
                userId,
                ct
            );
            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> UpdateEmployeeFamilyAsync(EmployeeFamilyUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(dto.FamilyId, ct);
            if (entity == null) throw new KeyNotFoundException($"Family record {dto.FamilyId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.MemberName = dto.MemberName;
            entity.Relationship = dto.Relationship;
            entity.DateOfBirth = dto.DateOfBirth;
            entity.Occupation = dto.Occupation;
            entity.IncomePerAnnum = dto.IncomePerAnnum;
            entity.NomineeForPf = dto.NomineeForPf;
            entity.PfsharePercentage = dto.PfsharePercentage;
            entity.NomineeForGratuity = dto.NomineeForGratuity;
            entity.GratuitySharePercentage = dto.GratuitySharePercentage;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            // Audit log
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeFamily),
                entity.FamilyId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(entity),
               reasonText: "Updated employee family record",
                userId,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteEmployeeFamilyAsync(int familyId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(familyId, ct);
            if (entity == null) throw new KeyNotFoundException($"Family record {familyId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(entity, ct);

            // Audit log
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeFamily),
                entity.FamilyId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(entity),
                reasonText ?? "Soft deleted employee family record",
                deletedBy,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
    }
}
