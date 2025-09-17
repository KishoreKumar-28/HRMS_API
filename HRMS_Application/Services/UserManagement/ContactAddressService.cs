using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using HRMS_Domain.Utilities.Pagination;
using System.Text.Json;

namespace HRMS_Application.Services.UserManagement;

public class ContactAddressService : IContactAddressService
{
    private readonly IContactAddress _contactAddressRepo;
    private readonly IAuditRepository _auditRepository;

    public ContactAddressService(IContactAddress contactAddressRepo, IAuditRepository auditRepository)
    {
        _contactAddressRepo = contactAddressRepo;
        _auditRepository = auditRepository;
    }

    public async Task<PagedResult<ContactAddressDto>> GetContactAddressListAsync(
    int? userId = null,
    int? addressId = null,
    bool? isActive = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken ct = default)
    {
        AppLogger.Debug($"[Service] Fetching ContactAddresses. UserId={userId}, AddressId={addressId}, " +
                        $"IsActive={isActive}, PageNo={pageNo}, PageSize={pageSize}");

        var (addresses, totalCount) = await _contactAddressRepo.GetContactAddressListAsync(
            userId, addressId, isActive, pageNo, pageSize, ct);

        var result = addresses.Select(a => new ContactAddressDto
        {
            AddressId = a.AddressId,
            UserId = a.UserId,
            Address = a.Address,
            CreatedBy = a.CreatedBy,
            CreatedByName = a.CreatedByNavigation?.UserName,
            EditedBy = a.EditedBy,
            EditedByName = a.EditedByNavigation?.UserName,
            CreatedAt = a.CreatedAt,
            EditedAt = a.EditedAt,
            IsActive = a.IsActive
        });

        AppLogger.Debug($"[Service] Retrieved {result.Count()} contact addresses. TotalCount={totalCount}");

        return new PagedResult<ContactAddressDto>
        {
            Items = result,
            TotalCount = totalCount,
            PageNo = pageNo,
            PageSize = pageSize
        };
    }



    public async Task<bool> CreateContactAddressAsync(ContactAddressInDto dto, int loggedInUserId, CancellationToken ct = default)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));
       
        AppLogger.Info($"[Service] Creating contact address for UserId={dto.UserId} by UserId={loggedInUserId}");

        var entity = new ContactAddress
        {
            UserId = loggedInUserId,                 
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
            CreatedBy = loggedInUserId,          
            CreatedAt = DateTime.UtcNow,
            IsActive = dto.IsActive
        };

        await _contactAddressRepo.SaveAsync(entity, ct);

        var auditId = await _auditRepository.AddAsync(
            nameof(ContactAddress),
            entity.AddressId.ToString(),
            null,
            JsonSerializer.Serialize(entity),
            "Created new contact address",
            loggedInUserId,                      
            ct);

        entity.ReasonId = auditId;
        await _contactAddressRepo.UpdateAsync(entity, ct);

        AppLogger.Info($"[Service] Contact address created successfully. AddressId={entity.AddressId}");
        return true;
    }

    public async Task<bool> UpdateContactAddressAsync(ContactAddressInDto dto, int loggedInUserId, CancellationToken ct = default)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));
        if (dto.AddressId <= 0) throw new ArgumentException("AddressId is required.", nameof(dto.AddressId));

        AppLogger.Info($"[Service] Updating ContactAddress Id={dto.AddressId} by UserId={loggedInUserId}");

        var entity = await _contactAddressRepo.GetByIdAsync(dto.AddressId, ct);
        if (entity == null) throw new KeyNotFoundException($"ContactAddress record {dto.AddressId} not found.");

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
        entity.EditedBy = loggedInUserId;          
        entity.EditedAt = DateTime.UtcNow;

        await _contactAddressRepo.UpdateAsync(entity, ct);

        var newSnapshot = JsonSerializer.Serialize(entity);
        var auditId = await _auditRepository.AddAsync(
            nameof(ContactAddress),
            entity.AddressId.ToString(),
            oldSnapshot,
            newSnapshot,
            "Updated contact address",
            loggedInUserId,                         
            ct);

        entity.ReasonId = auditId;
        await _contactAddressRepo.UpdateAsync(entity, ct);

        AppLogger.Info($"[Service] ContactAddress updated successfully. AddressId={entity.AddressId}");
        return true;
    }

    public async Task<bool> DeleteContactAddressAsync(int addressId, int loggedInUserId, CancellationToken ct = default)
    {
        AppLogger.Info($"[Service] Deleting (soft) ContactAddress Id={addressId} by UserId={loggedInUserId}");

        var entity = await _contactAddressRepo.GetByIdAsync(addressId, ct);
        if (entity == null) throw new KeyNotFoundException($"ContactAddress record {addressId} not found.");

        var oldSnapshot = JsonSerializer.Serialize(entity);

        entity.IsActive = false;
        entity.EditedBy = loggedInUserId;          
        entity.EditedAt = DateTime.UtcNow;

        await _contactAddressRepo.UpdateAsync(entity, ct);

        var newSnapshot = JsonSerializer.Serialize(entity);
        var auditId = await _auditRepository.AddAsync(
            nameof(ContactAddress),
            entity.AddressId.ToString(),
            oldSnapshot,
            newSnapshot,
            "Soft deleted contact address",
            loggedInUserId,                        
            ct);

        entity.ReasonId = auditId;
        await _contactAddressRepo.UpdateAsync(entity, ct);

        AppLogger.Info($"[Service] ContactAddress soft deleted successfully. AddressId={addressId}");
        return true;
    }

}
