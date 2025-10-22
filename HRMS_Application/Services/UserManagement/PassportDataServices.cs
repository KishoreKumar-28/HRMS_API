using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Text.Json;

namespace HRMS_Application.Services.UserManagement
{
    public class PassportDataServices : IPassportDataService
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IPassportData _passportDataRepo;
        private readonly IAuditRepository _auditRepository;

        public PassportDataServices(
            IPassportData passportDataRepo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser)
        {
            _passportDataRepo = passportDataRepo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
        }

        #region Validation
        private static void ValidatePassportInputDto(PassportDatumInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid passport data.");

            if (dto.UserId <= 0)
                throw new ArgumentException("UserId must be greater than zero.", nameof(dto.UserId));
        }
        #endregion

        public async Task<IEnumerable<PassportDataDto>> GetPassportDataListAsync(
    int? userId,
    int? passportId,
    bool? isActive,
    CancellationToken ct)
        {
         
            var passports = await _passportDataRepo.GetPassportDataListAsync(userId, passportId, isActive, ct);

          
            var reasonIds = passports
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

        
            var result = passports.Select(p => new PassportDataDto
            {
                PassportId = p.PassportId,
                UserId = p.UserId,
                HasPassport = p.HasPassport,
                PassportNumber = p.PassportNumber,
                Name = p.Name,
                PlaceOfIssue = p.PlaceOfIssue,
                IssuedOn = p.IssuedOn,
                ValidityExpired = p.ValidityExpired,
                Ecnrstatus = p.Ecnrstatus,
                IsActive = p.IsActive,

                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName ?? string.Empty,

                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName ?? string.Empty,

                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,

                ReasonId = p.ReasonId,
                ReasonName = p.ReasonId.HasValue && reasonDict.TryGetValue(p.ReasonId.Value, out var reasonName)
                    ? reasonName??string.Empty
                    : string.Empty
            });

            return result;
        }


        public async Task<bool> CreatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct)
        {
            ValidatePassportInputDto(dto);
            dto.CreatedBy = _currentUser.UserIdInt();

            if (dto.CreatedBy == null || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.");
            dto.HasPassport ??= false;
            if ((bool)!dto.HasPassport)
            {
                return true;
            }
            if(dto.HasPassport==true &&string.IsNullOrWhiteSpace(dto.PassportNumber))
            {
                throw new ArgumentException("PassportNumber is required when HasPassport is true.");
            }
            if(dto.HasPassport == true && !string.IsNullOrWhiteSpace(dto.PassportNumber))
            {
                if (await _passportDataRepo.ExistsAsync(dto.PassportNumber, dto.UserId, ct))
                {
                    throw new InvalidOperationException("Passport data already exists for the user.");
                }
            }
            
            var entity = new PassportDatum
            {
                UserId = dto.UserId,
                HasPassport = dto.HasPassport,
                PassportNumber = dto.PassportNumber,
                Name = dto.Name,
                PlaceOfIssue = dto.PlaceOfIssue,
                IssuedOn = dto.IssuedOn.HasValue ? DateTime.SpecifyKind(dto.IssuedOn.Value, DateTimeKind.Utc) : null,
                ValidityExpired = dto.ValidityExpired.HasValue ? DateTime.SpecifyKind(dto.ValidityExpired.Value, DateTimeKind.Utc) : null,
                Ecnrstatus = dto.Ecnrstatus,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.CreatedBy.Value,
                IsActive = true
            };

            var passportId = await _passportDataRepo.AddAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PassportDatum),
                passportId.ToString(),
                null,
                System.Text.Json.JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new passport data",
                dto.CreatedBy.Value,
                ct);

            entity.ReasonId = auditId;
            await _passportDataRepo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct)
        {
            ValidatePassportInputDto(dto);

            if (dto.PassportId <= 0)
                throw new ArgumentException("PassportId is required.", nameof(dto.PassportId));

            dto.EditedBy = _currentUser.UserIdInt();
            if (dto.EditedBy is null or <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var entity = await _passportDataRepo.GetByIdAsync(dto.PassportId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Passport record with ID {dto.PassportId} not found.");
            dto.HasPassport ??= false;
            if (dto.HasPassport.HasValue && dto.HasPassport.Value == false)
            {
                var userPassports = await _passportDataRepo.GetByUserIdAsync(dto.UserId, ct);
                if (userPassports == null || !userPassports.Any())
                    return true; // nothing to deactivate

                foreach (var passport in userPassports)
                {
                    var oldSnapshotObj = passport; 

                    passport.IsActive = false;
                    passport.EditedBy = dto.EditedBy.Value;
                    passport.EditedAt = DateTime.UtcNow;

                    //// Update + audit in one go
                    //await _passportDataRepo.UpdateAsync(passport, ct);

                    var auditIdVal = await _auditRepository.AddAsync(
                        nameof(PassportDatum),
                        passport.PassportId.ToString(),
                        System.Text.Json.JsonSerializer.Serialize(ToAuditObject(oldSnapshotObj)),
                        System.Text.Json.JsonSerializer.Serialize(ToAuditObject(passport)),
                        dto.ReasonToEdit ?? "Deactivated passport (HasPassport = false)",
                        dto.EditedBy.Value,
                        ct);

                    passport.ReasonId = auditIdVal;
                   
                }

                await _passportDataRepo.SaveChangesAsync(ct);
                return true;
            }


            var oldSnapshot = entity;

            if(entity.PassportNumber != dto.PassportNumber && !string.IsNullOrWhiteSpace(dto.PassportNumber))
            {
                if (await _passportDataRepo.ExistsAsync(dto.PassportNumber, entity.UserId, ct))
                {
                    throw new InvalidOperationException("Passport data already exists for the user.");
                }
            }
  
            entity.HasPassport = dto.HasPassport;
            entity.PassportNumber = dto.PassportNumber;
            entity.Name = dto.Name;
            entity.PlaceOfIssue = dto.PlaceOfIssue;
            entity.IssuedOn = dto.IssuedOn.HasValue
    ? DateTime.SpecifyKind(dto.IssuedOn.Value, DateTimeKind.Utc)
    : null;
            entity.ValidityExpired = dto.ValidityExpired.HasValue
     ? DateTime.SpecifyKind(dto.ValidityExpired.Value, DateTimeKind.Utc)
     : null;
            entity.Ecnrstatus = dto.Ecnrstatus;
   
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _passportDataRepo.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PassportDatum),
                entity.PassportId.ToString(),
                 System.Text.Json.JsonSerializer.Serialize(ToAuditObject(oldSnapshot)),
                 System.Text.Json.JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit ?? "Updated passport data",
                dto.EditedBy.Value,
                ct);

            entity.ReasonId = auditId;
            await _passportDataRepo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeletePassportDataAsync(int passportId, int deletedBy, string reasonText, CancellationToken ct)
        {
            if (deletedBy <= 0)
                throw new ArgumentException("DeletedBy is required.");

            var entity = await _passportDataRepo.GetByIdAsync(passportId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Passport record with ID {passportId} not found.");

            var oldSnapshot = entity;

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _passportDataRepo.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PassportDatum),
                entity.PassportId.ToString(),
                System.Text.Json.JsonSerializer.Serialize(ToAuditObject(oldSnapshot)),
                 System.Text.Json.JsonSerializer.Serialize(ToAuditObject(entity)),
                string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted passport data" : reasonText,
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _passportDataRepo.UpdateAsync(entity, ct);

            return true;
        }
        public PassportDatumInDto ToAuditObject(PassportDatum entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new PassportDatumInDto
            {
                PassportId = entity.PassportId,
                UserId = entity.UserId,
                HasPassport = entity.HasPassport,
                PassportNumber = entity.PassportNumber,
                Name = entity.Name,
                PlaceOfIssue = entity.PlaceOfIssue,
                IssuedOn = entity.IssuedOn,
                ValidityExpired = entity.ValidityExpired,
                Ecnrstatus = entity.Ecnrstatus,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                EditedBy = entity.EditedBy,
                ReasonToEdit = entity.ReasonId.HasValue ? $"Audit Reason ID: {entity.ReasonId}" : string.Empty
            };
        }

        public async Task<PagedResult<PassportDataDto>> GetPassportDataListPagedAsync(
    string? searchText,
    int? userId,
    int? passportId,
    bool? isActive,
   int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _passportDataRepo.GetPassportDataQueryable(searchText, userId, passportId, isActive);

            var totalCount = await query.CountAsync(ct);
            List<PassportDatum> passports;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                
                passports = await query
                    .OrderByDescending(p => p.PassportId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {
               
                passports = await query
                    .OrderByDescending(p => p.PassportId)
                    .ToListAsync(ct);
            }

            var reasonIds = passports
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

            var result = passports.Select(p => new PassportDataDto
            {
                PassportId = p.PassportId,
                UserId = p.UserId,
                HasPassport = p.HasPassport,
                PassportNumber = p.PassportNumber,
                Name = p.Name,
                PlaceOfIssue = p.PlaceOfIssue,
                IssuedOn = p.IssuedOn,
                ValidityExpired = p.ValidityExpired,
                Ecnrstatus = p.Ecnrstatus,
                IsActive = p.IsActive,
                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName ?? string.Empty,
                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName ?? string.Empty,
                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,
                ReasonId = p.ReasonId,
                ReasonName = p.ReasonId.HasValue && reasonDict.TryGetValue(p.ReasonId.Value, out var reasonName)
    ? reasonName ?? string.Empty
    : string.Empty
            });

            return new PagedResult<PassportDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

    }
}
