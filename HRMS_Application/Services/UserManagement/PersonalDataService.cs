using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;

namespace HRMS_Application.Services.UserManagement
{
    public class PersonalDataService : IPersonalDataService
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IPersonalData _personalDataRepo;
        private readonly IAuditRepository _auditRepository;

        public PersonalDataService(
            IPersonalData personalDataRepo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser)
        {
            _personalDataRepo = personalDataRepo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
        }

        #region Validation
        private static void ValidatePersonalInputDto(PersonalDatumInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid personal data.");

            if (dto.UserId <= 0)
                throw new ArgumentException("UserId must be greater than zero.", nameof(dto.UserId));
        }
        #endregion

        public async Task<IEnumerable<PersonalDataDto>> GetPersonalDataListAsync(
            int? userId,
            int? personalId,
            bool? isActive,
            CancellationToken ct)
        {
            var personals = await _personalDataRepo.GetPersonalDataListAsync(userId, personalId, isActive, ct);

            var reasonIds = personals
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

            var result = personals.Select(p => new PersonalDataDto
            {
                PersonalId = p.PersonalId,
                UserId = p.UserId,
                Name = p.Name,
                ShortName = p.ShortName,
                DOB = p.Dob,
                OfficialEmail = p.OfficialEmail,
                PersonalEmail = p.PersonalEmail,
                CountryOfBirth = p.CountryOfBirth,
                DomicileState = p.DomicileState,
                PlaceOfBirth = p.PlaceOfBirth,
                HighQualification = p.HighQualification,
                IsSpeciallyAbled = p.IsSpeciallyAbled,
                Religion = p.Religion,
                IsActive = p.IsActive,
                AlternateContactNumber = p.AlternateContactNumber,
                ContactNumber = p.ContactNumber,
                EmergencyContactName = p.EmergencyContactName,
                EmergencyContactNumber=p.EmergencyContactNumber,
                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName,

                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName,

                CreatedAt = p.CreatedAt?? throw new InvalidOperationException("CreatedAt cannot be null."),
                EditedAt = p.EditedAt,

                ReasonId = p.ReasonId,
                ReasonName = p.ReasonId.HasValue && reasonDict.TryGetValue(p.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null
            });

            return result;
        }

        public async Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct)
        {
            ValidatePersonalInputDto(dto);
            int loggedUserId = _currentUser.UserIdInt();
            Guid companyId=_currentUser.CompanyId();
            var exists= await _personalDataRepo.GetByUserIdAsync(dto.UserId, ct);
            if (exists != null && exists.Count()>0)
                throw new ValidationException("Personal data for this user already exists.");
            if (loggedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");
            if(dto.Dob==null)
                throw new ValidationException("Date of Birth is required.");
            if (dto.Dob.HasValue && !IsValidAge((DateTime)dto.Dob))
                throw new ValidationException("Employee must be at least 18 years old.");
            if(!string.IsNullOrWhiteSpace(dto.ContactNumber))
            {
                if(await _personalDataRepo.ExistsContactNumberAsync(dto.ContactNumber, companyId))
                {
                    throw new ValidationException("Contact number already exists.");
                }
            }

            var entity = new PersonalDatum
            {
                UserId = dto.UserId,
                Name = dto.Name,
                ShortName = dto.ShortName,
                Dob = dto.Dob.HasValue
            ? DateTime.SpecifyKind(dto.Dob.Value, DateTimeKind.Utc)
            : (DateTime?)null,
                OfficialEmail = dto.OfficialEmail,
                PersonalEmail = dto.PersonalEmail,
                CountryOfBirth = dto.CountryOfBirth,
                DomicileState = dto.DomicileState,
                PlaceOfBirth = dto.PlaceOfBirth,
                HighQualification = dto.HighQualification,
                IsSpeciallyAbled = dto.IsSpeciallyAbled,
                ContactNumber = dto.ContactNumber,
                AlternateContactNumber= dto.AlternateContactNumber,
                EmergencyContactName= dto.EmergencyContactName,
                EmergencyContactNumber= dto.EmergencyContactNumber,
                Religion = dto.Religion,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = loggedUserId,
                IsActive = true
            };

            var personalId = await _personalDataRepo.AddAsync(entity, ct);
            
            var auditId = await _auditRepository.AddAsync(
                nameof(PersonalDatum),
                personalId.ToString(),
                null,
                ToAuditObject(entity),
                "Created new personal data",
                loggedUserId,
                ct);

            entity.ReasonId = auditId;
            await _personalDataRepo.UpdateAsync(entity, ct);
            AppLogger.Info($"Personal data created with ID: {personalId} by User ID: {loggedUserId}");
            return true;
        }

        public async Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto, int createdBy, Guid companyId, CancellationToken ct)
        {
            ValidatePersonalInputDto(dto);
            
            if (createdBy <= 0)
                throw new ArgumentException("CreatedBy must be greater than zero.", nameof(createdBy));

            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId must be a valid GUID.", nameof(companyId));
            
            var exists = await _personalDataRepo.GetByUserIdAsync(dto.UserId, ct);
            if (exists != null && exists.Count() > 0)
                throw new ValidationException("Personal data for this user already exists.");

            if (dto.Dob == null)
                throw new ValidationException("Date of Birth is required.");
            
            if (dto.Dob.HasValue && !IsValidAge((DateTime)dto.Dob))
                throw new ValidationException("Employee must be at least 18 years old.");
            
            if (!string.IsNullOrWhiteSpace(dto.ContactNumber))
            {
                if (await _personalDataRepo.ExistsContactNumberAsync(dto.ContactNumber, companyId))
                {
                    throw new ValidationException("Contact number already exists.");
                }
            }

            var entity = new PersonalDatum
            {
                UserId = dto.UserId,
                Name = dto.Name,
                ShortName = dto.ShortName,
                Dob = dto.Dob.HasValue
                    ? DateTime.SpecifyKind(dto.Dob.Value, DateTimeKind.Utc)
                    : (DateTime?)null,
                OfficialEmail = dto.OfficialEmail,
                PersonalEmail = dto.PersonalEmail,
                CountryOfBirth = dto.CountryOfBirth,
                DomicileState = dto.DomicileState,
                PlaceOfBirth = dto.PlaceOfBirth,
                HighQualification = dto.HighQualification,
                IsSpeciallyAbled = dto.IsSpeciallyAbled,
                ContactNumber = dto.ContactNumber,
                AlternateContactNumber = dto.AlternateContactNumber,
                EmergencyContactName = dto.EmergencyContactName,
                EmergencyContactNumber = dto.EmergencyContactNumber,
                Religion = dto.Religion,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy,
                IsActive = true
            };

            var personalId = await _personalDataRepo.AddAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PersonalDatum),
                personalId.ToString(),
                null,
                ToAuditObject(entity),
                dto.ReasonToEdit ?? "Created personal data from candidate onboarding",
                createdBy,
                ct);

            entity.ReasonId = auditId;
            await _personalDataRepo.UpdateAsync(entity, ct);
            AppLogger.Info($"Personal data created with ID: {personalId} by User ID: {createdBy}");
            return true;
        }
        public static bool IsValidAge(DateTime dob)
        {
            var today = DateTime.Today;
            var age = today.Year - dob.Year;

            // Adjust if birthday hasn't occurred yet this year
            if (today.Month < dob.Month || (today.Month == dob.Month && today.Day < dob.Day))
                age--;

            return age >= 18;
        }
        public async Task<bool> UpdatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct)
        {
            ValidatePersonalInputDto(dto);

            if (dto.PersonalId <= 0)
                throw new ArgumentException("PersonalId is required.", nameof(dto.PersonalId));

            int loggedUserId = _currentUser.UserIdInt();
            Guid companyId=_currentUser.CompanyId();
            if (loggedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");
            if (dto.Dob == null)
                throw new ValidationException("Date of Birth is required.");
            if (dto.Dob.HasValue && !IsValidAge((DateTime)dto.Dob))
                throw new ValidationException("Employee must be at least 18 years old.");

            if (!string.IsNullOrWhiteSpace(dto.ContactNumber))
            {
                if (await _personalDataRepo.ExcludeContactNumberAsync(dto.ContactNumber, companyId,dto.UserId))
                {
                    throw new ValidationException("Contact number already exists.");
                }
            }

            var entity = await _personalDataRepo.GetByIdAsync(dto.PersonalId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Personal record with ID {dto.PersonalId} not found.");

            var oldSnapshot = entity;

            entity.Name = dto.Name;
            entity.ShortName = dto.ShortName;
            entity.Dob = dto.Dob.HasValue
            ? DateTime.SpecifyKind(dto.Dob.Value, DateTimeKind.Utc)
            : (DateTime?)null;
            entity.OfficialEmail = dto.OfficialEmail;
            entity.PersonalEmail = dto.PersonalEmail;
            entity.CountryOfBirth = dto.CountryOfBirth;
            entity.DomicileState = dto.DomicileState;
            entity.PlaceOfBirth = dto.PlaceOfBirth;
            entity.HighQualification = dto.HighQualification;
            entity.IsSpeciallyAbled = dto.IsSpeciallyAbled;
            entity.Religion = dto.Religion;
            entity.ContactNumber = dto.ContactNumber;
            entity.AlternateContactNumber = dto.AlternateContactNumber;
            entity.EmergencyContactName = dto.EmergencyContactName;
            entity.EmergencyContactNumber = dto.EmergencyContactNumber;
            entity.EditedBy = loggedUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _personalDataRepo.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PersonalDatum),
                entity.PersonalId.ToString(),
                ToAuditObject(oldSnapshot),
                ToAuditObject(entity),
                dto.ReasonToEdit ?? "Updated personal data",
                loggedUserId,
                ct);

            entity.ReasonId = auditId;
            await _personalDataRepo.UpdateAsync(entity, ct);
            AppLogger.Info($"Personal data with ID: {entity.PersonalId} updated by User ID: {loggedUserId}");
            return true;
        }
        public PersonalDataDto ToAuditObject(PersonalDatum entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new PersonalDataDto
            {
                PersonalId = entity.PersonalId,
                UserId = entity.UserId,
                Name = entity.Name,
                ShortName = entity.ShortName,
                DOB = entity.Dob.HasValue
                    ? DateTime.SpecifyKind(entity.Dob.Value, DateTimeKind.Utc) // Convert to UTC if not already
                    : null,
                OfficialEmail = entity.OfficialEmail,
                PersonalEmail = entity.PersonalEmail,
                CountryOfBirth = entity.CountryOfBirth,
                DomicileState = entity.DomicileState,
                PlaceOfBirth = entity.PlaceOfBirth,
                HighQualification = entity.HighQualification,
                IsSpeciallyAbled = entity.IsSpeciallyAbled,
                 AlternateContactNumber = entity.AlternateContactNumber,
                 ContactNumber= entity.ContactNumber,
                 EmergencyContactName= entity.EmergencyContactName,
                    EmergencyContactNumber= entity.EmergencyContactNumber,
                Religion = entity.Religion,
                IsActive = entity.IsActive,
                CreatedBy= entity.CreatedBy,
                EditedBy= entity.EditedBy,
                CreatedAt = entity.CreatedAt?? throw new InvalidOperationException("CreatedAt cannot be null."),
                EditedAt = entity.EditedAt,
                // Optionally, you can use `ReasonId` to form a more detailed reason text
                ReasonName = entity.ReasonId.HasValue
                    ? $"Audit Reason ID: {entity.ReasonId}"
                    : string.Empty
            };
        }

        public async Task<bool> DeletePersonalDataAsync(int personalId, int deletedBy, string reasonText, CancellationToken ct)
        {
            if (deletedBy <= 0)
                throw new ArgumentException("DeletedBy is required.");

            var entity = await _personalDataRepo.GetByIdAsync(personalId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Personal record with ID {personalId} not found.");

            var oldSnapshot = entity;

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _personalDataRepo.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PersonalDatum),
                entity.PersonalId.ToString(),
                ToAuditObject(oldSnapshot),
                ToAuditObject(entity),
                string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted personal data" : reasonText,
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _personalDataRepo.UpdateAsync(entity, ct);
            AppLogger.Info($"Personal data with ID: {entity.PersonalId} soft deleted by User ID: {deletedBy}");
            return true;
        }

        public async Task<PagedResult<PersonalDataDto>> GetPersonalDataListPagedAsync(
    string? searchText,
    int? userId,
    int? personalId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _personalDataRepo.GetPersonalDataQueryable(searchText, userId, personalId, isActive);

            var totalCount = await query.CountAsync(ct);

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                query = query
                    .OrderByDescending(p => p.PersonalId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value);
            }
            else
            {
                query = query.OrderByDescending(p => p.PersonalId);
            }

            var personals = await query.ToListAsync(ct);

            // collect reasonIds for audit logs
            var reasonIds = personals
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

            var result = personals.Select(p => new PersonalDataDto
            {
                PersonalId = p.PersonalId,
                UserId = p.UserId,
                Name = p.Name,
                ShortName = p.ShortName,
                DOB = p.Dob,
                OfficialEmail = p.OfficialEmail,
                PersonalEmail = p.PersonalEmail,
                CountryOfBirth = p.CountryOfBirth,
                DomicileState = p.DomicileState,
                PlaceOfBirth = p.PlaceOfBirth,
                HighQualification = p.HighQualification,
                IsSpeciallyAbled = p.IsSpeciallyAbled,
                Religion = p.Religion,
                IsActive = p.IsActive,
                ContactNumber=p.ContactNumber,
                AlternateContactNumber=p.AlternateContactNumber,
                EmergencyContactName=p.EmergencyContactName,
                EmergencyContactNumber=p.EmergencyContactNumber,
                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName,

                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName,

                CreatedAt = p.CreatedAt?? throw new InvalidOperationException("CreatedAt cannot be null."),  
                EditedAt = p.EditedAt,

                ReasonId = p.ReasonId,
                ReasonName = p.ReasonId.HasValue && reasonDict.TryGetValue(p.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null
            });

            return new PagedResult<PersonalDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

    }
}
