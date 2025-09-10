using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class PersonalDataRepo : IPersonalData
    {
        private readonly HRMSDbContext _hRMSDbContext;
        public PersonalDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;

        }
        public async Task<IEnumerable<PersonalDataDto>> GetPersonalDataListAsync(
           int? userId = null,
           int? personalId = null,
           bool? isActive = null,
           CancellationToken ct = default)
        {
            var query = _hRMSDbContext.PersonalData
                .AsNoTracking()
               // .Include(p => p.CreatedByUser)   
                //.Include(p => p.EditedByUser)    // navigation: User EditedBy
                //.Include(p => p.Reason)          // navigation: Reason
                .Where(p =>
                    (!userId.HasValue || p.UserId == userId) &&
                    (!personalId.HasValue || p.PersonalId == personalId) &&
                    (!isActive.HasValue || p.IsActive == isActive)
                )
                .Select(p => new PersonalDataDto
                {
                    PersonalId = p.PersonalId,
                    UserId = p.UserId,
                    Name = p.Name != null ? p.Name.Trim() : null,
                    ShortName = p.ShortName != null ? p.ShortName.Trim() : null,
                    DOB = p.Dob,
                    OfficialEmail = p.OfficialEmail != null ? p.OfficialEmail.Trim() : null,
                    PersonalEmail = p.PersonalEmail != null ? p.PersonalEmail.Trim() : null,
                    CountryOfBirth = p.CountryOfBirth != null ? p.CountryOfBirth.Trim() : null,
                    DomicileState = p.DomicileState != null ? p.DomicileState.Trim() : null,
                    PlaceOfBirth = p.PlaceOfBirth != null ? p.PlaceOfBirth.Trim() : null,
                    HighQualification = p.HighQualification != null ? p.HighQualification.Trim() : null,
                    IsSpeciallyAbled = p.IsSpeciallyAbled,
                    Religion = p.Religion != null ? p.Religion.Trim() : null,

                    CreatedBy = p.CreatedBy,
                   // CreatedByName = p.CreatedByUser != null ? p.CreatedByUser.UserName : null,
                    EditedBy = p.EditedBy,
                 //   EditedByName = p.EditedByUser != null ? p.EditedByUser.UserName : null,

                    CreatedAt = p.CreatedAt ?? DateTime.UtcNow,
                    EditedAt = p.EditedAt,
                    IsActive = p.IsActive,
                    ReasonId = p.ReasonId,
                 //   ReasonName = p.Reason != null ? p.Reason.ReasonText : null
                });

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required for creating personal data.");

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Step 1: Create personal data entity
                var entity = new PersonalDatum
                {
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = dto.CreatedBy,
                    UserId = dto.UserId,
                    Name = dto.Name,
                    ShortName = dto.ShortName,
                    Dob = dto.Dob,
                    OfficialEmail = dto.OfficialEmail,
                    PersonalEmail = dto.PersonalEmail,
                    CountryOfBirth = dto.CountryOfBirth,
                    DomicileState = dto.DomicileState,
                    PlaceOfBirth = dto.PlaceOfBirth,
                    HighQualification = dto.HighQualification,
                    IsSpeciallyAbled = dto.IsSpeciallyAbled,
                    Religion = dto.Religion,
                    IsActive = dto.IsActive
                };

                // Step 2: Prepare reason log
                var reason = new Reason
                {
                    TableName = nameof(PersonalDatum),
                    RecordId = entity.PersonalId, // Will be set after SaveChanges
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(entity, new JsonSerializerOptions { IgnoreNullValues = true }),
                    ReasonText = "Created new personal data",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Add both to change tracker
                _hRMSDbContext.PersonalData.Add(entity);
                _hRMSDbContext.Reasons.Add(reason);

                // Step 3: Save both in one call
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Step 4: Link ReasonId back to PersonalDatum
                entity.ReasonId = reason.ReasonId;

                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<bool> UpdatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.PersonalId <= 0)
                throw new ArgumentException("PersonalId is required for updating personal data.");

            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required for updating personal data.");

            var entity = await _hRMSDbContext.PersonalData.FindAsync(new object[] { dto.PersonalId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Personal record with ID {dto.PersonalId} not found.");

            var oldDataSnapshot = JsonSerializer.Serialize(entity, new JsonSerializerOptions { IgnoreNullValues = true });

            // Update fields
            entity.UserId = dto.UserId;
            entity.Name = dto.Name;
            entity.ShortName = dto.ShortName;
            entity.Dob = dto.Dob;
            entity.OfficialEmail = dto.OfficialEmail;
            entity.PersonalEmail = dto.PersonalEmail;
            entity.CountryOfBirth = dto.CountryOfBirth;
            entity.DomicileState = dto.DomicileState;
            entity.PlaceOfBirth = dto.PlaceOfBirth;
            entity.HighQualification = dto.HighQualification;
            entity.IsSpeciallyAbled = dto.IsSpeciallyAbled;
            entity.Religion = dto.Religion;
            entity.IsActive = dto.IsActive;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = dto.EditedBy;

            var newDataSnapshot = JsonSerializer.Serialize(entity, new JsonSerializerOptions { IgnoreNullValues = true });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Add reason log in the same unit of work
                var reason = new Reason
                {
                    TableName = nameof(PersonalDatum),
                    RecordId = entity.PersonalId,
                    OldValue = oldDataSnapshot,
                    NewValue = newDataSnapshot,
                    ReasonText = dto.ReasonToEdit ?? "Updated personal data",
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save entity update + reason together
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Link back the ReasonId
                entity.ReasonId = reason.ReasonId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<bool> DeletePersonalDataAsync(int personalId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var personalDatum = await _hRMSDbContext.PersonalData.FindAsync(new object[] { personalId }, ct);
            if (personalDatum == null)
                throw new KeyNotFoundException($"Personal data with ID {personalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                personalDatum.PersonalId,
                personalDatum.UserId,
                personalDatum.Name,
                personalDatum.OfficialEmail,
                personalDatum.PersonalEmail,
                personalDatum.IsActive
            });

            // Soft delete
            personalDatum.IsActive = false;
            personalDatum.EditedAt = DateTime.UtcNow;
            personalDatum.EditedBy = deletedBy;

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Reason log
                var reason = new Reason
                {
                    TableName = nameof(PersonalDatum),
                    RecordId = personalDatum.PersonalId,
                    OldValue = oldSnapshot,
                    NewValue = JsonSerializer.Serialize(new
                    {
                        personalDatum.PersonalId,
                        personalDatum.UserId,
                        personalDatum.Name,
                        personalDatum.OfficialEmail,
                        personalDatum.PersonalEmail,
                        personalDatum.IsActive
                    }),
                    ReasonText = string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted personal data." : reasonText,
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save entity + reason together
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Link reason back
                personalDatum.ReasonId = reason.ReasonId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }


    }
}
