using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

namespace HRMS_Application.Services.Masters
{
    public class EmployeePrefixServices  : IEmployeePrefixServices
    {
        private readonly IEmployeePrefix _prefixRepo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;

        public EmployeePrefixServices(
            IEmployeePrefix prefixRepo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser)
        {
            _prefixRepo = prefixRepo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
        }

        #region Create
        public async Task<bool> CreatePrefixAsync(EmployeePrefixInDto dto, CancellationToken ct)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if(string.IsNullOrWhiteSpace(dto.Prefix))
                throw new ArgumentException("Prefix is required.", nameof(dto.Prefix));
            var existPrefixVal = await _prefixRepo.ExistsPrefixAsync(dto.Prefix, ct);
            if (existPrefixVal)
                throw new ArgumentException($"This prefix name '{dto.Prefix}' already exists. Please enter a unique prefix name.");
            var existPrefix = await _prefixRepo.GetPrefixesAsync(dto.CompanyId, dto.EmpTypeId,true);
            if (existPrefix.Any())
                throw new ArgumentException($"Prefix name already exists for this company and employee type.");
            int logUserId = _currentUser.UserIdInt();

            var entity = new EmployeePrefixMaster
            {
                Prefix = dto.Prefix.Trim().ToUpper(),
                CompanyId = dto.CompanyId,
                EmpTypeId = dto.EmpTypeId,
                Sequence = 0,
                IsActive = dto.IsActive ?? true,
                CreatedBy = logUserId,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _prefixRepo.CreatePrefixAsync(entity,ct);

            // Add audit
            var auditId = await _auditRepository.AddAsync(
                nameof(EmployeePrefixMaster),
                created.ToString(),
                null,
                System.Text.Json.JsonSerializer.Serialize(entity),
                dto.ReasonToEdit??"Created new employee prefix",
                logUserId,
                ct
            );

            entity.ReasonId = auditId;
            await _prefixRepo.UpdatePrefixAsync(entity, ct);
            return true;
        }
      
        #endregion

        #region Update
        public async Task<bool> UpdatePrefixAsync(EmployeePrefixInDto dto, CancellationToken ct)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.PrefixId <= 0) throw new ArgumentException("PrefixId is required.");

            int logUserId = _currentUser.UserIdInt();
            if (string.IsNullOrWhiteSpace(dto.Prefix))
                throw new ArgumentException("Prefix is required.", nameof(dto.Prefix));
            var existPrefixVal = await _prefixRepo.ExcludePrefixExistAsync(dto.Prefix,dto.PrefixId,ct);
            if (existPrefixVal)
                throw new ArgumentException($"This prefix name '{dto.Prefix}' already exists. Please enter a unique prefix name.");
            // Get current entity
            var entity = await _prefixRepo.GetPrefixByIdAsync(dto.PrefixId, ct);
            if (entity == null) throw new KeyNotFoundException($"PrefixId {dto.PrefixId} not found.");

            var oldSnapshot = new EmployeePrefixMaster
            {
                PrefixId = entity.PrefixId,
                Prefix = entity.Prefix,
                CompanyId = entity.CompanyId,
                EmpTypeId = entity.EmpTypeId,
                Sequence = entity.Sequence,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt,
                ReasonId = entity.ReasonId
            };

            entity.Prefix = dto.Prefix.Trim().ToUpper();
            entity.IsActive = dto.IsActive ?? entity.IsActive;
            entity.EditedBy = logUserId;
            entity.EditedAt = DateTime.UtcNow;
        

            await _prefixRepo.UpdatePrefixAsync(entity,  ct);

            // Add audit
            var auditId = await _auditRepository.AddAsync(
                nameof(EmployeePrefixMaster),
                entity.PrefixId.ToString(),
                System.Text.Json.JsonSerializer.Serialize(oldSnapshot),
                System.Text.Json.JsonSerializer.Serialize(entity),
                dto.ReasonToEdit??"Updated employee prefix",
                logUserId,
                ct
            );
            entity.ReasonId = auditId;
            await _prefixRepo.UpdatePrefixAsync(entity, ct);

            return true;
        }
        #endregion

        #region Delete
        public async Task<bool> DeletePrefixAsync(int prefixId, string? reason, CancellationToken ct)
        {
            if (prefixId <= 0) throw new ArgumentException("PrefixId is required.");

            int logUserId = _currentUser.UserIdInt();
           
            var entity = await _prefixRepo.GetPrefixByIdAsync(prefixId, ct);
            if (entity == null) throw new KeyNotFoundException($"PrefixId {prefixId} not found.");

            if (await _prefixRepo.IsEmployeePrefixInUseAsync(entity.Prefix, ct))
            {
                AppLogger.Warn($"[Service] Prefix Id={prefixId} cannot be deleted because it is referenced in EmployeePrefix.");
                throw new InvalidOperationException($"Cannot delete employee type that is currently in use.");
            }

            var oldSnapshot = new EmployeePrefixMaster
            {
                PrefixId = entity.PrefixId,
                Prefix = entity.Prefix,
                CompanyId = entity.CompanyId,
                EmpTypeId = entity.EmpTypeId,
                Sequence = entity.Sequence,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt,
                ReasonId = entity.ReasonId
            };

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = logUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _prefixRepo.DeletePrefixAsync(prefixId, logUserId, ct);

            await _auditRepository.AddAsync(
                nameof(EmployeePrefixMaster),
                entity.PrefixId.ToString(),
                System.Text.Json.JsonSerializer.Serialize(oldSnapshot),
                System.Text.Json.JsonSerializer.Serialize(entity),
                string.IsNullOrWhiteSpace(reason) ? "Deleted employee prefix" : reason,
                logUserId,
                ct
            );

            return true;
        }
        #endregion

        #region Get
        public async Task<IEnumerable<EmployeePrefixLoadDto>> GetPrefixesAsync(
            Guid? companyId = null,
            int? empTypeId = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            return await _prefixRepo.GetPrefixesAsync(companyId, empTypeId, isActive, sortOrder, ct);
        }

        public async Task<EmployeePrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct = default)
        {
            return await _prefixRepo.GetPrefixByIdAsync(prefixId, ct);
        }

        public async Task<PagedResult<EmployeePrefixLoadDto>> GetPrefixesPagedAsync(
    string? searchText,
       Guid? companyId = null,
        int? empTypeId = null,
        bool? isActive = true,
   int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _prefixRepo.GetPrefixesQueryable(searchText, companyId, empTypeId, isActive, "desc", ct);

            var totalCount = await query.CountAsync(ct);
            List<EmployeePrefixMaster> prefixMasters;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {

                prefixMasters = await query
                    .OrderByDescending(p => p.PrefixId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {

                prefixMasters = await query
                    .OrderByDescending(p => p.PrefixId)
                    .ToListAsync(ct);
            }

            var reasonIds = prefixMasters
                .Where(p => p.ReasonId.HasValue)
                .Select(p => p.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = prefixMasters.Select(p => new EmployeePrefixLoadDto
            {
                PrefixId = p.PrefixId,
                CompanyId = p.CompanyId,
                EmpTypeId = p.EmpTypeId,
                Prefix = p.Prefix,
                Sequence = p.Sequence,
                CompanyName = p.Company?.Name,
                EmployeeTypeName = p.EmpType?.EmpTypeName,
          
                IsActive = p.IsActive,
                CreatedBy = p.CreatedBy ?? 0,
                CreatedByName = p.CreatedByNavigation?.UserName,
                EditedBy = p.EditedBy??0,
                EditedByName = p.EditedByNavigation?.UserName,
                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,
                ReasonId = p.ReasonId,
                ReasonName = p.ReasonId.HasValue && reasonDict.TryGetValue(p.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null
            });

            return new PagedResult<EmployeePrefixLoadDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> ExistsPrefixAsync(string prefix, CancellationToken ct = default)
        {
            return await _prefixRepo.ExistsPrefixAsync(prefix, ct);
        }

        #endregion
    }
}
