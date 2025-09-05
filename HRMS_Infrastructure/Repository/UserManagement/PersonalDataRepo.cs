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
        public async Task<IEnumerable<PersonalDataDto>> GetPersonalDataListAsync(int? userId = null, int? personalId = null)
        {
            var query = from p in _hRMSDbContext.PersonalData
                        join addedByUser in _hRMSDbContext.Users on p.CreatedBy equals addedByUser.UserId into addedByGroup
                        from addedByUser in addedByGroup.DefaultIfEmpty()

                        join editedByUser in _hRMSDbContext.Users on p.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()

                        join reason in _hRMSDbContext.Reasons on p.ReasonId equals reason.ReasonId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()

                        where (!userId.HasValue || p.UserId == userId)
                           && (!personalId.HasValue || p.PersonalId == personalId)

                        select new PersonalDataDto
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

                            AddedBy = p.CreatedBy,
                            AddedByName = addedByUser.UserName,
                            EditedBy = p.EditedBy,
                            EditedByName = editedByUser.UserName,

                            CreatedAt = (DateTime)p.CreatedAt,
                            EditedAt = p.EditedAt,

                            ReasonId = p.ReasonId,
                            ReasonName = reason.ReasonText
                        };

            return await query.ToListAsync();
        }

        public async Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (!dto.AddedBy.HasValue || dto.AddedBy <= 0)
                throw new ArgumentException("AddedBy is required for creating personal data.");

            var entity = new PersonalDatum
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.AddedBy,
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
                Religion = dto.Religion
            };

            _hRMSDbContext.PersonalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync();

            var reason = new Reason
            {
                TableName = "PersonalData",
                RecordId = entity.PersonalId,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = "Created new personal data",
                EditBy = dto.AddedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync();

            entity.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdatePersonalDataAsync(PersonalDatumInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.PersonalId <= 0)
                throw new ArgumentException("PersonalId is required for updating personal data.");

            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required for updating personal data.");

            var entity = await _hRMSDbContext.PersonalData.FindAsync(dto.PersonalId);
            if (entity == null)
                throw new KeyNotFoundException($"Personal record with ID {dto.PersonalId} not found.");

            var oldDataSnapshot = JsonSerializer.Serialize(entity);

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
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = dto.EditedBy;

            await _hRMSDbContext.SaveChangesAsync();

            var newDataSnapshot = JsonSerializer.Serialize(entity);

            var reason = new Reason
            {
                TableName = "PersonalData",
                RecordId = entity.PersonalId,
                OldValue = oldDataSnapshot,
                NewValue = newDataSnapshot,
                ReasonText = dto.ReasonToEdit ?? "Updated personal data",
                EditBy = dto.EditedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync();

            entity.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync();

            return true;
        }


    }
}
