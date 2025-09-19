using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Logging;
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

        public async Task<PagedResult<EmployeeFamilyDto>> GetEmployeeFamiliesAsync(
     int loggedInUserId,
     int? userId = null,
     int? employeeFamilyId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching EmployeeFamilies. LoggedInUserId={loggedInUserId}, " +
                            $"UserId={userId}, EmployeeFamilyId={employeeFamilyId}, IsActive={isActive}, " +
                            $"SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            var (entities, totalCount) = await _repo.GetAsync(userId, isActive, pageNo, pageSize, ct);

            // 🔹 Filter by UserId (instead of CreatedBy)
            if (userId.HasValue)
            {
                entities = entities.Where(f => f.UserId == userId.Value).ToList();
                totalCount = entities.Count();
            }

            // 🔹 Otherwise default to loggedInUserId
            else
            {
                entities = entities.Where(f => f.UserId == loggedInUserId).ToList();
                totalCount = entities.Count();
            }

            // Filter by EmployeeFamilyId if provided
            if (employeeFamilyId.HasValue)
            {
                entities = entities.Where(f => f.FamilyId == employeeFamilyId.Value).ToList();
                totalCount = entities.Count();
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                entities = entities.Where(f =>
                    (f.MemberName != null && f.MemberName.ToLower().Contains(lowerSearch)) ||
                    (f.Relationship != null && f.Relationship.ToLower().Contains(lowerSearch)) ||
                    (f.Occupation != null && f.Occupation.ToLower().Contains(lowerSearch)) ||
                    (f.CreatedByNavigation?.UserName != null && f.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                    (f.EditedByNavigation?.UserName != null && f.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
                ).ToList();

                totalCount = entities.Count();
            }

            // Map to DTO
            var result = entities.Select(f => new EmployeeFamilyDto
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
                CreatedByName = f.CreatedByNavigation?.UserName,
                EditedBy = f.EditedBy,
                EditedByName = f.EditedByNavigation?.UserName,
                CreatedAt = f.CreatedAt,
                EditedAt = f.EditedAt,
                ReasonId = f.ReasonId
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} employee families. TotalCount={totalCount}");

            return new PagedResult<EmployeeFamilyDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }




        public async Task<bool> CreateEmployeeFamilyAsync(EmployeeFamilyInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

          
            var effectiveUserId = dto.UserId > 0
                ? dto.UserId
                : loggedInUserId;

            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found.");

            var entity = new EmployeeFamily
            {
                UserId = effectiveUserId,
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
                CreatedBy = loggedInUserId, // always track who created
                CreatedAt = DateTime.UtcNow
            };

            // Save entity
            await _repo.AddAsync(entity, ct);

            // Prepare audit log data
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
                loggedInUserId,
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

            var oldSnapshot = entity;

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
                entity,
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

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(entity, ct);

            // Audit log
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeFamily),
                entity.FamilyId.ToString(),
                oldSnapshot,
                entity,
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
