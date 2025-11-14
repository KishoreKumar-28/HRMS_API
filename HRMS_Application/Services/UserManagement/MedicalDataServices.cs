using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace HRMS_Application.Services.UserManagement
{
    public class MedicalDataServices : IMedicalDataService
    {
        private readonly IMedicalData _medicalData;
        private readonly IAuditRepository _audit;

        public MedicalDataServices(IMedicalData medicalData, IAuditRepository audit)
        {
            _medicalData = medicalData;
            _audit = audit;
        }

        public async Task<IEnumerable<MedicalDataDto>> GetMedicalDataListAsync(int? userId = null, int? medicalId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var entities = await _medicalData.GetListAsync(userId, medicalId, isActive, ct);

            return entities.Select(m => new MedicalDataDto
            {
                MedicalId = m.MedicalId,
                UserId = m.UserId,
                BloodGroup = m.BloodGroup,
                EyePowerRight = m.EyePowerRight,
                EyePowerLeft = m.EyePowerLeft,
                Height = m.Height,
                Weight = m.Weight,
                Hospitalization = m.Hospitalization,
                History = m.History,
                IsActive = m.IsActive,
                CreatedBy = m.CreatedBy,
                EditedBy = m.EditedBy,
                CreatedAt = m.CreatedAt,
                EditedAt = m.EditedAt,
                ReasonId = m.ReasonId
            });
        }

        public async Task<bool> CreateMedicalDataAsync(MedicalDatumInDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));
            var hasDuplicate = await _medicalData.MedicalDuplicateExistsAsync(dto.UserId, ct);
            if(hasDuplicate)
                throw new InvalidOperationException("Duplicate active medical record found for this user.");
            var entity = new MedicalDatum
            {
                UserId = dto.UserId,
                BloodGroup = dto.BloodGroup,
                EyePowerRight = dto.EyePowerRight,
                EyePowerLeft = dto.EyePowerLeft,
                Height = dto.Height,
                Weight = dto.Weight,
                Hospitalization = dto.Hospitalization,
                History = dto.History,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _medicalData.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.MedicalData,
                entity.MedicalId.ToString(),
                null,
                ToDto(entity),
                dto.ReasonToEdit ?? "Created new medical data",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _medicalData.UpdateAsync(entity, ct);

            AppLogger.Info($"MedicalDataServices.CreateMedicalDataAsync | User={userId}");

            return true;
        }

        public async Task<bool> UpdateMedicalDataAsync(MedicalDatumInDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.MedicalId, nameof(dto.MedicalId));
            Guard.Positive(userId, nameof(userId));

            var entity = await _medicalData.GetByIdAsync(dto.MedicalId, ct)
                         ?? throw new KeyNotFoundException($"Medical record with ID {dto.MedicalId} not found.");

            var oldValue = ToDto(entity);

            entity.BloodGroup = dto.BloodGroup;
            entity.EyePowerRight = dto.EyePowerRight;
            entity.EyePowerLeft = dto.EyePowerLeft;
            entity.Height = dto.Height;
            entity.Weight = dto.Weight;
            entity.Hospitalization = dto.Hospitalization;
            entity.History = dto.History;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _medicalData.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.MedicalData,
                entity.MedicalId.ToString(),
                oldValue,
                ToDto(entity),
                dto.ReasonToEdit ?? "Updated medical data",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _medicalData.UpdateAsync(entity, ct);

            AppLogger.Info($"MedicalDataServices.UpdateMedicalDataAsync | Id={dto.MedicalId}");

            return true;
        }

        public MedicalDatumDto ToDto(MedicalDatum e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e));
            return new MedicalDatumDto
            {
                MedicalId = e.MedicalId,
                UserId = e.UserId,
                BloodGroup = e.BloodGroup?.Trim(),
                EyePowerRight = e.EyePowerRight?.Trim(),
                EyePowerLeft = e.EyePowerLeft?.Trim(),
                Height = e.Height?.Trim(),
                Weight = e.Weight?.Trim(),
                Hospitalization = e.Hospitalization?.Trim(),
                IsActive = e.IsActive ?? true,
                History = e.History?.Trim(),
                CreatedBy = e.CreatedBy,
                EditedBy = e.EditedBy,
                CreatedAt = e.CreatedAt,
                EditedAt = e.EditedAt,
                ReasonId = e.ReasonId
            };
        }

        public async Task<bool> DeleteMedicalDataAsync(int medicalId, int deletedBy, CancellationToken ct = default)
        {
            Guard.Positive(medicalId, nameof(medicalId));
            Guard.Positive(deletedBy, nameof(deletedBy));

            var entity = await _medicalData.GetByIdAsync(medicalId, ct)
                         ?? throw new KeyNotFoundException($"Medical record with ID {medicalId} not found.");

            var oldValue = ToDto(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _medicalData.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.MedicalData,
                entity.MedicalId.ToString(),
                oldValue,
                ToDto(entity),
                "Soft deleted medical data",
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _medicalData.UpdateAsync(entity, ct);

            AppLogger.Warn($"MedicalDataServices.DeleteMedicalDataAsync | Id={medicalId} User={deletedBy}");

            return true;
        }
        public async Task<PagedResult<MedicalDataDto>> GetMedicalDataListPagedAsync(
    string? searchText,
    int? userId,
    int? medicalId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _medicalData.GetMedicalDataQueryable(searchText, userId, medicalId, isActive);

            var totalCount = await query.CountAsync(ct);
            List<MedicalDatum> medicals;

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                medicals = await query
                    .OrderByDescending(m => m.MedicalId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {
                medicals = await query
                    .OrderByDescending(m => m.MedicalId)
                    .ToListAsync(ct);
            }

            // collect reasonIds for audit logs
            var reasonIds = medicals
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

            var result = medicals.Select(m => new MedicalDataDto
            {
                MedicalId = m.MedicalId,
                UserId = m.UserId,
                BloodGroup = m.BloodGroup,
                EyePowerRight = m.EyePowerRight,
                EyePowerLeft = m.EyePowerLeft,
                Height = m.Height,
                Weight = m.Weight,
                Hospitalization = m.Hospitalization,
                History = m.History,
                IsActive = m.IsActive,

                CreatedBy = m.CreatedBy,
                CreatedByName =m.CreatedByNavigation!=null? m.CreatedByNavigation?.UserName??string.Empty:string.Empty,
              
                EditedBy = m.EditedBy,
                EditedByName = m.EditedByNavigation != null ? m.EditedByNavigation?.UserName ?? string.Empty : string.Empty,
     
                CreatedAt = m.CreatedAt,
                EditedAt = m.EditedAt,

                ReasonId = m.ReasonId,
                ReasonName = m.ReasonId.HasValue && reasonDict.TryGetValue(m.ReasonId.Value, out var reasonName)
                    ? reasonName??string.Empty
                    : string.Empty
            });

            return new PagedResult<MedicalDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

    }
}
