using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class ContactAddressRepo : IContactAddress
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public ContactAddressRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<ContactAddressDto>> GetContactAddressListAsync(
            int? userId = null,
            int? addressId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from a in _hRMSDbContext.ContactAddresses
                        join createdByUser in _hRMSDbContext.Users on a.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on a.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        join reason in _hRMSDbContext.AuditLogs on a.ReasonId equals reason.AuditId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()
                        where (!userId.HasValue || a.UserId == userId)
                           && (!addressId.HasValue || a.AddressId == addressId)
                           && (!isActive.HasValue || a.IsActive == isActive)
                        select new ContactAddressDto
                        {
                            AddressId = a.AddressId,
                            UserId = a.UserId,
                            Address = a.Address,
                            CountryId = a.CountryId,
                            StateId = a.StateId,
                            CityId = a.CityId,
                            CityOthers = a.CityOthers,
                            PinCode = a.PinCode,
                            MobileNo = a.MobileNo,
                            IsSameAsPermanent = a.IsSameAsPermanent,
                            PermanentAddress = a.PermanentAddress,
                            PermanentCountryId = a.PermanentCountryId,
                            PermanentStateId = a.PermanentStateId,
                            PermanentCityId = a.PermanentCityId,
                            PermanentCityOthers = a.PermanentCityOthers,
                            PermanentPinCode = a.PermanentPinCode,
                            IsActive = a.IsActive,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = a.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = a.CreatedAt,
                            EditedAt = a.EditedAt,
                            ReasonId = a.ReasonId,
                            ReasonName = reason.AuditInfo
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateContactAddressAsync(ContactAddressInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.", nameof(dto.CreatedBy));

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

          
                var entity = new ContactAddress
                {
                    UserId = dto.UserId,
                    Address = dto.Address,
                    CountryId = dto.CountryId,
                    StateId = dto.StateId,
                    CityId = dto.CityId,
                    CityOthers = dto.CityOthers,
                    PinCode = dto.PinCode,
                    MobileNo = dto.MobileNo,
                    IsSameAsPermanent = dto.IsSameAsPermanent,
                    PermanentAddress = dto.PermanentAddress,
                    PermanentCountryId = dto.PermanentCountryId,
                    PermanentStateId = dto.PermanentStateId,
                    PermanentCityId = dto.PermanentCityId,
                    PermanentCityOthers = dto.PermanentCityOthers,
                    PermanentPinCode = dto.PermanentPinCode,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = dto.IsActive
                };

                _hRMSDbContext.ContactAddresses.Add(entity);
                await _hRMSDbContext.SaveChangesAsync(ct);

                var reason = new AuditLog
                {
                    TableName = nameof(ContactAddress),
                    RecordId = entity.AddressId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(entity),
                    AuditInfo = "Created new contact address",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.AuditLogs.Add(reason);
                await _hRMSDbContext.SaveChangesAsync(ct);

                entity.ReasonId = reason.AuditId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
           
        }

        public async Task<bool> UpdateContactAddressAsync(ContactAddressInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.AddressId <= 0) throw new ArgumentException("AddressId is required.", nameof(dto.AddressId));
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var entity = await _hRMSDbContext.ContactAddresses.FindAsync(new object[] { dto.AddressId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"ContactAddress record {dto.AddressId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.Address = dto.Address;
            entity.CountryId = dto.CountryId;
            entity.StateId = dto.StateId;
            entity.CityId = dto.CityId;
            entity.CityOthers = dto.CityOthers;
            entity.PinCode = dto.PinCode;
            entity.MobileNo = dto.MobileNo;
            entity.IsSameAsPermanent = dto.IsSameAsPermanent;
            entity.PermanentAddress = dto.PermanentAddress;
            entity.PermanentCountryId = dto.PermanentCountryId;
            entity.PermanentStateId = dto.PermanentStateId;
            entity.PermanentCityId = dto.PermanentCityId;
            entity.PermanentCityOthers = dto.PermanentCityOthers;
            entity.PermanentPinCode = dto.PermanentPinCode;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(entity);

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            
                var reason = new AuditLog
                {
                    TableName = nameof(ContactAddress),
                    RecordId = entity.AddressId.ToString(),
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    AuditInfo = dto.ReasonToEdit ?? "Updated contact address",
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.AuditLogs.Add(reason);
                await _hRMSDbContext.SaveChangesAsync(ct);

                entity.ReasonId = reason.AuditId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            
        }

        public async Task<bool> DeleteContactAddressAsync(int addressId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.ContactAddresses.FindAsync(addressId);
            if (entity == null) throw new KeyNotFoundException($"ContactAddress record {addressId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = nameof(ContactAddress),
                RecordId = entity.AddressId.ToString(),
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = reasonText ?? "Soft deleted contact address",
                EditBy = deletedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.AuditLogs.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }
    }
}
