using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Audit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class MaritalDataServices:IMaritalDataService
    {
        private readonly IMaritalData _maritalData;
        private readonly IAuditRepository _audit;

        public MaritalDataServices(IMaritalData maritalData, IAuditRepository audit)
        {
            _maritalData = maritalData;
            _audit = audit;
        }

        public async Task<IEnumerable<MaritalDataDto>> GetMaritalDataListAsync(int? userId = null, int? maritalInfoId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var entities = await _maritalData.GetListAsync(userId, maritalInfoId, isActive, ct);

            return entities.Select(m => new MaritalDataDto
            {
                MaritalInfoId = m.MaritalInfoId,
                UserId = m.UserId,
                MaritalStatus = m.MaritalStatus?.MaritalStatusName ?? "",
                WeddingDate = m.WeddingDate,
                CreatedBy = m.CreatedBy,
                EditedBy = m.EditedBy,
                CreatedAt = m.CreatedAt.Value,
                EditedAt = m.EditedAt,
                ReasonId = m.ReasonId,
                IsActive = m.IsActive
            });
        }

        public async Task<bool> CreateMaritalDataAsync(MaritalDatumInDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.UserId, nameof(dto.UserId));            
            var hasDuplicate = await _maritalData.MaritalDuplicateExistsAsync(dto.UserId,ct);
            if (hasDuplicate)
                throw new InvalidOperationException("Duplicate active marital record found for this user.");
           
            var entity = new MaritalDatum
            {
                UserId = dto.UserId,
                MaritalStatus = new(),
                WeddingDate = dto.MaritalStatus?.Trim().Equals("Married", StringComparison.OrdinalIgnoreCase) == true
        ? dto.WeddingDate.HasValue? DateTime.SpecifyKind(dto.WeddingDate.Value, DateTimeKind.Utc):null
        : null,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _maritalData.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.MaritalData,
                entity.MaritalInfoId.ToString(),
                null,
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true }),
                "Created new marital data",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _maritalData.UpdateAsync(entity, ct);

            AppLogger.Info($"MaritalDataServices.CreateMaritalDataAsync | User={userId}");

            return true;
        }

        public async Task<bool> UpdateMaritalDataAsync(MaritalDatumInDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.MaritalInfoId, nameof(dto.MaritalInfoId));
            Guard.Positive(userId, nameof(userId));

            var entity = await _maritalData.GetByIdAsync(dto.MaritalInfoId, ct)
                         ?? throw new KeyNotFoundException($"Marital record with ID {dto.MaritalInfoId} not found.");

            var oldValue = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });
            entity.UserId = dto.UserId;
            entity.MaritalStatus = new();
            entity.WeddingDate = dto.MaritalStatus?.Trim().Equals("Married", StringComparison.OrdinalIgnoreCase) == true
    ? dto.WeddingDate.HasValue ? DateTime.SpecifyKind(dto.WeddingDate.Value, DateTimeKind.Utc) : null
    : null;
            entity.EditedBy = userId;
            
            entity.EditedAt = DateTime.UtcNow;

            await _maritalData.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.MaritalData,
                entity.MaritalInfoId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true }),
                dto.ReasonToEdit ?? "Updated marital data",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _maritalData.UpdateAsync(entity, ct);

            AppLogger.Info($"MaritalDataServices.UpdateMaritalDataAsync | Id={dto.MaritalInfoId}");

            return true;
        }

        public async Task<bool> DeleteMaritalDataAsync(int maritalInfoId, int deletedBy, CancellationToken ct = default)
        {
            Guard.Positive(maritalInfoId, nameof(maritalInfoId));
            Guard.Positive(deletedBy, nameof(deletedBy));

            var entity = await _maritalData.GetByIdAsync(maritalInfoId, ct)
                         ?? throw new KeyNotFoundException($"Marital record with ID {maritalInfoId} not found.");

            var oldValue = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            entity.IsActive = false;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = deletedBy;

            await _maritalData.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.MaritalData,
                entity.MaritalInfoId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true }),
                "Soft deleted marital data",
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _maritalData.UpdateAsync(entity, ct);

            AppLogger.Warn($"MaritalDataServices.DeleteMaritalDataAsync | Id={maritalInfoId} User={deletedBy}");

            return true;
        }

        public async Task<PagedResult<MaritalDataDto>> GetMaritalDataListPagedAsync(
    string? searchText,
    int? userId,
    int? maritalInfoId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _maritalData.GetMaritalDataQueryable(searchText, userId, maritalInfoId, isActive);

            var totalCount = await query.CountAsync(ct);

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                query = query
                    .OrderByDescending(m => m.MaritalInfoId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value);
            }
            else
            {
                query = query.OrderByDescending(m => m.MaritalInfoId);
            }

            var entities = await query.ToListAsync(ct);

            // collect reasonIds for audit logs
            var reasonIds = entities
                .Where(m => m.ReasonId.HasValue)
                .Select(m => m.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _audit.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = entities.Select(m => new MaritalDataDto
            {
                MaritalInfoId = m.MaritalInfoId,
                UserId = m.UserId,
                MaritalStatus = m.MaritalStatus?.MaritalStatusName ?? "",
                WeddingDate = m.WeddingDate,

                CreatedBy = m.CreatedBy,
                CreatedByName = m.CreatedByNavigation?.UserName,

                EditedBy = m.EditedBy,
                EditedByName = m.EditedByNavigation?.UserName,

                CreatedAt = m.CreatedAt ?? DateTime.MinValue, // safeguard if null
                EditedAt = m.EditedAt,

                ReasonId = m.ReasonId,
                ReasonName = m.ReasonId.HasValue && reasonDict.TryGetValue(m.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null,

                IsActive = m.IsActive
            });

            return new PagedResult<MaritalDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

    }
}
