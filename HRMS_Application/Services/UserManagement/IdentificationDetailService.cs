using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.IdentificationDetail;
using HRMS_Domain.Constants;

using HRMS_Domain.Models.DTOs.IdentificationDetail;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;

using HRMS_Infrastructure.Interfaces.UserManagement.IdentificationDetail;
using System.Text.Json;
using System.Xml;

namespace HRMS_Application.Services.UserManagement.Identification
{
    public class IdentificationDetailService : IdentificationDetailsService
    {
        private readonly IdentificationRepo _repo;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _user;

        public IdentificationDetailService(IdentificationRepo repo, IAuditRepository audit, CurrentUserAccessor user)
        {
            _repo = repo;
            _audit = audit;
            _user = user;
        }

        public async Task AddIdentificationDetail(IdentificationDetailDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var entity = new IdentificationDetail
            {
                UserId = dto.UserId,
                PanNo = dto.PanNo,
                PanFileUrl=dto.PanFileUrl,
                NameAsPerPanNo = dto.NameAsPerPanNo,
                PanFileName = dto.PanFileName,
                AadharNo = dto.AadharNo,
                AadharFileUrl=dto.AadharFileUrl,
                NameAsPerAadhar = dto.NameAsPerAadhar,
                AadharFileName = dto.AadharFileName,
                Pfno = dto.Pfno,
                Esino = dto.Esino,
                ElectionCardNo = dto.ElectionCardNo,
                RationCardNo = dto.RationCardNo,
                NationalPopulationRegister = dto.NationalPopulationRegister,
                IsAdharVerified=dto.IsAdharVerified,
                Uan=dto.UAN,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var newValue = JsonSerializer.Serialize(entity);
            var auditId = await _audit.AddAsync(TableConstants.IdentificationDetails, entity.IdentificationId.ToString(), null, newValue, "New Identification Details Added", userId);
            entity.ReasonId = auditId;

            await _repo.AddIdentificationDetail(entity, userId, cancellationToken);
        }

        public async Task<bool> UpdateIdentificationDetailAsync(UpdateIdentificationDetailDto dto, int userId, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var entity = await _repo.GetIdentificationDetailById(dto.IdentificationId, ct)
                         ?? throw new KeyNotFoundException($"Identification detail record {dto.IdentificationId} not found.");

            // Serialize old snapshot for audit
            var oldValue = JsonSerializer.Serialize(new
            {
                entity.IdentificationId,
                entity.UserId,
                entity.PanNo,
                entity.NameAsPerPanNo,
                entity.PanFileName,
                entity.AadharNo,
                entity.NameAsPerAadhar,
                entity.AadharFileName,
                entity.Pfno,
                entity.PanFileUrl,
                entity.AadharFileUrl,
                entity.Esino,
                entity.ElectionCardNo,
                entity.RationCardNo,
                entity.NationalPopulationRegister,
                entity.IsAdharVerified,
                entity.Uan,
                entity.CreatedAt,
                entity.EditedAt,
                entity.EditedBy,
                entity.ReasonId
            });

            // Update entity
            entity.PanNo = dto.PanNo;
            entity.NameAsPerPanNo = dto.NameAsPerPanNo;
            entity.PanFileName = dto.PanFileName;
            entity.AadharNo = dto.AadharNo;
            entity.AadharFileUrl = dto.AadharFileUrl;
            entity.PanFileUrl = dto.PanFileUrl;
            entity.NameAsPerAadhar = dto.NameAsPerAadhar;
            entity.AadharFileName = dto.AadharFileName;
            entity.Pfno = dto.Pfno;
            entity.Esino = dto.Esino;
            entity.ElectionCardNo = dto.ElectionCardNo;
            entity.RationCardNo = dto.RationCardNo;
            entity.NationalPopulationRegister = dto.NationalPopulationRegister;
            entity.IsAdharVerified = dto.IsAdharVerified;
            entity.Uan = dto.UAN;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateIdentificationDetail(entity, userId, ct);

            // Serialize new snapshot for audit
            var newValue = JsonSerializer.Serialize(new
            {
                entity.IdentificationId,
                entity.UserId,
                entity.PanNo,
                entity.NameAsPerPanNo,
                entity.PanFileName,
                entity.AadharNo,
                entity.NameAsPerAadhar,
                entity.AadharFileName,
                entity.PanFileUrl,
                entity.AadharFileUrl,
                entity.Pfno,
                entity.Esino,
                entity.ElectionCardNo,
                entity.RationCardNo,
                entity.NationalPopulationRegister,
                entity.IsAdharVerified,
                entity.Uan,
                entity.CreatedAt,
                entity.EditedAt,
                entity.EditedBy,
                entity.ReasonId
            });

            // Add audit record
            var reasonId = await _audit.AddAsync(
                nameof(IdentificationDetail),
                entity.IdentificationId.ToString(),
                oldValue,
                newValue,
                dto.ReasonToEdit ?? "Identification Detail Updated",
                userId,
                ct
            );

            // Update ReasonId after audit
            entity.ReasonId = reasonId;
            await _repo.UpdateIdentificationDetail(entity, userId, ct);

            return true;
        }


        public async Task<bool> DeleteIdentificationDetailAsync(int identificationId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetIdentificationDetailById(identificationId, ct)
                         ?? throw new KeyNotFoundException($"Identification detail {identificationId} not found.");

            // Create lightweight snapshot to avoid circular references
            var oldSnapshot = new
            {
                entity.IdentificationId,
                entity.UserId,
                entity.PanNo,
                entity.NameAsPerPanNo,
                entity.PanFileName,
                entity.AadharNo,
                entity.NameAsPerAadhar,
                entity.AadharFileName,
                entity.Pfno,
                entity.Esino,
                entity.PanFileUrl,
                entity.AadharFileUrl,
                entity.ElectionCardNo,
                entity.RationCardNo,
                entity.NationalPopulationRegister,
                entity.IsAdharVerified,
                entity.Uan,
                entity.IsActive,
                entity.CreatedAt,
                entity.EditedAt,
                entity.EditedBy,
                entity.ReasonId
            };

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateIdentificationDetail(entity, deletedBy, ct);

            var newSnapshot = new
            {
                entity.IdentificationId,
                entity.UserId,
                entity.PanNo,
                entity.NameAsPerPanNo,
                entity.PanFileName,
                entity.AadharNo,
                entity.NameAsPerAadhar,
                entity.AadharFileName,
                entity.Pfno,
                entity.Esino,
                entity.PanFileUrl,
                entity.AadharFileUrl,
                entity.ElectionCardNo,
                entity.RationCardNo,
                entity.NationalPopulationRegister,
                entity.IsAdharVerified,
                entity.Uan,
                entity.IsActive,
                entity.CreatedAt,
                entity.EditedAt,
                entity.EditedBy,
                entity.ReasonId
            };

            // Add audit record
            var reasonId = await _audit.AddAsync(
                nameof(IdentificationDetail),
                entity.IdentificationId.ToString(),
                oldValue: oldSnapshot,
                newValue: newSnapshot,
                reasonText: reasonText ?? "Soft deleted identification detail",
                deletedBy,
                ct
            );

            // Update ReasonId after audit
            entity.ReasonId = reasonId;
            await _repo.UpdateIdentificationDetail(entity, deletedBy, ct);

            return true;
        }


        public async Task<IEnumerable<IdentificationDetailGetDto>> GetIdentificationDetailsAsync(
     int callerUserId,
     int? identificationId,
     int? targetUserId,
     string? searchText,
     int? pageNo = 1,
     int? pageSize = 10,
     CancellationToken cancellationToken = default)
        {
            var details = await _repo.GetIdentificationDetailsAsync(callerUserId, identificationId, targetUserId, cancellationToken);

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                details = details.Where(d =>
                    (!string.IsNullOrEmpty(d.PanNo) && d.PanNo.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(d.AadharNo) && d.AadharNo.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(d.User?.UserName) && d.User.UserName.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                );
            }

            // Apply pagination
            int skip = ((pageNo ?? 1) - 1) * (pageSize ?? 10);
            details = details.Skip(skip).Take(pageSize ?? 10);

            return details.Select(d => new IdentificationDetailGetDto
            {
                IdentificationId = d.IdentificationId,
                UserId = d.UserId,
                PanNo = d.PanNo,
                PanFileUrl=d.PanFileUrl,
                AadharFileUrl=d.AadharFileUrl,
                NameAsPerPanNo = d.NameAsPerPanNo,
                PanFileName = d.PanFileName,
                AadharNo = d.AadharNo,
                NameAsPerAadhar = d.NameAsPerAadhar,
                AadharFileName = d.AadharFileName,
                Pfno = d.Pfno,
                Esino = d.Esino,
                ElectionCardNo = d.ElectionCardNo,
                RationCardNo = d.RationCardNo,
                NationalPopulationRegister = d.NationalPopulationRegister,
                IsAdharVerified = d.IsAdharVerified,
                UAN = d.Uan,
                CreatedAt = d.CreatedAt,
                EditedAt = d.EditedAt,
                CreatedByName = d.CreatedByNavigation?.UserName,
                EditedByName = d.EditedByNavigation?.UserName,
                UserName = d.User?.UserName,
                IsActive = d.IsActive
            });
        }

    }
}
