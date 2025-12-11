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
using System.ComponentModel.DataAnnotations;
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
            ValidatePassportDates(dto.IssuedOn, dto.ValidityExpired);
            var loggedUserId= _currentUser.UserIdInt();

            if (loggedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");
            if (dto.HasPassport == true && !string.IsNullOrWhiteSpace(dto.PassportNumber))
            {
                ValidatePassportNumber(dto.PassportNumber);
            }

            if (dto.HasPassport == true && !string.IsNullOrWhiteSpace(dto.PassportNumber))
            {
                if (await _passportDataRepo.ExistsAsync(dto.PassportNumber, dto.UserId, ct))
                {
                    throw new InvalidOperationException("Passport data already exists for the user.");
                }
            }

            dto.HasPassport ??= false;
            if (dto.HasPassport == false)
            {
                dto.Ecnrstatus = null;
                dto.IssuedOn = null;
                dto.PlaceOfIssue = null;
                dto.ValidityExpired = null;
                dto.PassportNumber = null;  
                dto.Name = null;
                dto.HasPassport = false;
                var passportData = await _passportDataRepo.GetByUserIdAsync((int)dto.UserId, ct);

                if (passportData != null && passportData.Any(d => d.IsActive == true && d.HasPassport == false))
                {
                   return true;
                }
                else if (passportData != null && passportData.Any(d => d.IsActive == true && d.HasPassport == true))
                {
                    var activePassportDataList = passportData
                        .Where(d => d.IsActive == true && d.HasPassport == true)
                        .ToList();

                    foreach (var activepassportData in activePassportDataList)
                    {
                        var oldSnapshot = System.Text.Json.JsonSerializer.Serialize(ToAuditObject(activepassportData));

                        activepassportData.IsActive = false;
                        activepassportData.EditedBy = loggedUserId;
                        activepassportData.EditedAt = DateTime.UtcNow;

                        DetachNavigationProperties(activepassportData);
                        await _passportDataRepo.UpdateAsync(activepassportData, ct);

                        var newSnapshot = System.Text.Json.JsonSerializer.Serialize(ToAuditObject(activepassportData));

                        var auditLogId = await _auditRepository.AddAsync(
                            nameof(PassportDatum),
                            activepassportData.PassportId.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            $"Passport Data disabled by {loggedUserId}",
                            loggedUserId,
                            ct
                        );

                        activepassportData.ReasonId = auditLogId;
                        DetachNavigationProperties(activepassportData);
                        await _passportDataRepo.UpdateAsync(activepassportData, ct);
                    }
                }
            }
            else if (dto.HasPassport == true)
            {
                var passportData = await _passportDataRepo.GetByUserIdAsync((int)dto.UserId, ct);

                if (passportData != null && passportData.Any(d => d.IsActive == true && d.HasPassport == false))
                {
                    var activePassportDataList = passportData
                        .Where(d => d.IsActive == true && d.HasPassport == false)
                        .ToList();

                    foreach (var activePassportData in activePassportDataList)
                    {
                        var oldSnapshot = System.Text.Json.JsonSerializer.Serialize(ToAuditObject(activePassportData));

                        activePassportData.IsActive = false;
                        activePassportData.EditedBy = loggedUserId;
                        activePassportData.EditedAt = DateTime.UtcNow;

                        DetachNavigationProperties(activePassportData);
                        await _passportDataRepo.UpdateAsync(activePassportData, ct);

                        var newSnapshot = System.Text.Json.JsonSerializer.Serialize(ToAuditObject(activePassportData));

                        var auditLogId = await _auditRepository.AddAsync(
                            nameof(PassportDatum),
                            activePassportData.PassportId.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            $"New Passport Data added by {loggedUserId}",
                                loggedUserId,
                            ct
                        );

                        activePassportData.ReasonId = auditLogId;
                        DetachNavigationProperties(activePassportData);
                        await _passportDataRepo.UpdateAsync(activePassportData, ct);
                    }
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
                CreatedBy =loggedUserId,
                IsActive = true
            };

            var passportId = await _passportDataRepo.AddAsync(entity, ct);

            if(string.IsNullOrEmpty(dto.ReasonToEdit))
                dto.ReasonToEdit = "Created new passport data";
            var auditId = await _auditRepository.AddAsync(
                nameof(PassportDatum),
                passportId.ToString(),
                null,
                System.Text.Json.JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit??"Created new passport data",
                    loggedUserId,
                ct);

            entity.ReasonId = auditId;
            await _passportDataRepo.UpdateAsync(entity, ct);

            return true;
        }
        private static void DetachNavigationProperties(PassportDatum entity)
        {
            //entity.User = new User();
            entity.CreatedByNavigation = null;
            entity.EditedByNavigation = null;
        }
        public async Task<bool> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct)
        {
            ValidatePassportInputDto(dto);
            ValidatePassportDates(dto.IssuedOn, dto.ValidityExpired);
            if (dto.PassportId <= 0)
                throw new ArgumentException("PassportId is required.", nameof(dto.PassportId));

            var loggedUserId = _currentUser.UserIdInt();

            if (loggedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");

            var entity = await _passportDataRepo.GetByIdAsync(dto.PassportId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Passport record with ID {dto.PassportId} not found.");
            dto.HasPassport ??= false;
            if (dto.HasPassport.HasValue && dto.HasPassport.Value == false)
            {
                var passportData = await _passportDataRepo.GetByUserIdAsync((int)dto.UserId, ct);

                if (passportData != null && passportData.Any(d => d.IsActive == true && d.HasPassport == false))
                {
                    throw new ValidationException("Passport data already exists for this user.");
                }
                else if (passportData != null && passportData.Any(d => d.IsActive == true && d.HasPassport == true))
                {
                    var userPassports = passportData
                        .Where(d => d.IsActive == true && d.HasPassport == true)
                        .ToList();

                    foreach (var passport in userPassports)
                    {
                        var oldSnapshotObj = passport;

                        passport.IsActive = false;
                        passport.EditedBy = loggedUserId;
                        passport.EditedAt = DateTime.UtcNow;


                        var auditIdVal = await _auditRepository.AddAsync(
                            nameof(PassportDatum),
                            passport.PassportId.ToString(),
                            System.Text.Json.JsonSerializer.Serialize(ToAuditObject(oldSnapshotObj)),
                            System.Text.Json.JsonSerializer.Serialize(ToAuditObject(passport)),
                            dto.ReasonToEdit ?? "Deactivated passport (HasPassport = false)",
                            loggedUserId,
                            ct);

                        passport.ReasonId = auditIdVal;

                    }

                    await _passportDataRepo.SaveChangesAsync(ct);

                }
            }
            if (dto.HasPassport == false)
            {
                dto.Ecnrstatus = null;
                dto.IssuedOn = null;
                dto.PlaceOfIssue = null;
                dto.ValidityExpired = null;
                dto.PassportNumber = null;
                dto.Name = null;
                dto.HasPassport = false;
            }


            if (dto.HasPassport == true && !string.IsNullOrWhiteSpace(dto.PassportNumber))
            {
                ValidatePassportNumber(dto.PassportNumber);
            }

            if (dto.HasPassport == true && !string.IsNullOrWhiteSpace(dto.PassportNumber))
            {
                if (await _passportDataRepo.ExcludeExistAsync(dto.PassportNumber, dto.UserId, ct))
                {
                    throw new InvalidOperationException("Passport data already exists for the user.");
                }
            }
            var oldSnapshot = entity;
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
   
            entity.EditedBy = loggedUserId;
            entity.EditedAt = DateTime.UtcNow;
            entity.IsActive = true;
            await _passportDataRepo.UpdateAsync(entity, ct);
            if (string.IsNullOrEmpty(dto.ReasonToEdit))
                dto.ReasonToEdit = "Updated passport data";
            var auditId = await _auditRepository.AddAsync(
                nameof(PassportDatum),
                entity.PassportId.ToString(),
                 System.Text.Json.JsonSerializer.Serialize(ToAuditObject(oldSnapshot)),
                 System.Text.Json.JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit ?? "Updated passport data",
                loggedUserId,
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
        public PassportDataDto ToAuditObject(PassportDatum entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new PassportDataDto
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
                CreatedAt = entity.CreatedAt ?? throw new InvalidOperationException("CreatedAt cannot be null."),
                EditedAt = entity.EditedAt,
                ReasonName = entity.ReasonId.HasValue ? $"Audit Reason ID: {entity.ReasonId}" : string.Empty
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

            if (!pageNo.HasValue || pageNo <= 0)
                pageNo = null;

            if (!pageSize.HasValue || pageSize <= 0)
                pageSize = null;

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

                pageNo = null;
                pageSize = null;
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

        private void ValidatePassportNumber(string? passportNumber)
        {
            if (string.IsNullOrWhiteSpace(passportNumber))
                throw new ArgumentException("Passport number is required.");

            // Convert to uppercase (optional)
            passportNumber = passportNumber.ToUpper().Trim();

            // Regex: 6–9 alphanumeric characters
            var regex = new System.Text.RegularExpressions.Regex("^[A-Z0-9]{6,9}$");

            if (!regex.IsMatch(passportNumber))
                throw new ArgumentException("Invalid Passport Number format. It must be 6–9 characters, letters and digits only.");
        }

        private void ValidatePassportDates(DateTime? issuedOn, DateTime? validityExpired)
        {
            if (issuedOn.HasValue && issuedOn.Value.Date > DateTime.UtcNow.Date)
                throw new ArgumentException("Issued date cannot be in the future.");

            // Issued date must be before validity expiry date
            if( issuedOn.HasValue && validityExpired.HasValue &&
                issuedOn.Value.Date >= validityExpired.Value.Date)
                throw new ArgumentException("Passport issued date must be before validity expiry date.");

            // Issued date and validity expiry date must be consistent
            if(issuedOn.HasValue && validityExpired.HasValue &&
                issuedOn.Value.Date == validityExpired.Value.Date)
                throw new ArgumentException("Passport issued date and validity expiry date cannot be the same.");

            if (issuedOn.HasValue && validityExpired.HasValue &&
                validityExpired.Value.Date <= issuedOn.Value.Date)
                throw new ArgumentException("Passport validity expiry date must be after issued date.");

            if (validityExpired.HasValue && validityExpired.Value.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("Passport validity has already expired.");

            if (issuedOn.HasValue && !validityExpired.HasValue)
                throw new ArgumentException("Validity expiry date is required when issued date is provided.");

            if (!issuedOn.HasValue && validityExpired.HasValue)
                throw new ArgumentException("Issued date is required when validity expiry date is provided.");
        }

    }
}
