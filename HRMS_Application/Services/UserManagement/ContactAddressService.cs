using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
      int loggedInUserId,
      int? userId = null,
      int? addressId = null,
      bool? isActive = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default)
    {
        AppLogger.Debug($"[Service] Fetching ContactAddresses. LoggedInUserId={loggedInUserId}, UserId={userId}, " +
                        $"AddressId={addressId}, IsActive={isActive}, SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

        var (addresses, totalCount) = await _contactAddressRepo.GetContactAddressListAsync(
            userId, addressId, isActive, pageNo, pageSize, ct);

      
        //int effectiveUserId = userId.HasValue && userId > 0
        //    ? userId.Value
        //    : loggedInUserId;

        //addresses = addresses.Where(a => a.UserId == effectiveUserId).ToList();
        totalCount = addresses.Count();

       
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lowerSearch = searchText.Trim().ToLower();
            addresses = addresses.Where(a =>
                (a.Address != null && a.Address.ToLower().Contains(lowerSearch)) ||
                (a.CreatedByNavigation?.UserName != null && a.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                (a.EditedByNavigation?.UserName != null && a.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
            ).ToList();

            totalCount = addresses.Count();
        }
        addresses = addresses.OrderByDescending(a => a.AddressId);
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
            IsActive = a.IsActive,
            IsSameAsPermanent = a.IsSameAsPermanent,
            CountryId = a.CountryId,
            CountryName = a.Country?.CountryName,
            StateId = a.StateId,
            StateName  = a.State?.StateName,
            CityId = a.CityId,
            CityName = a.City?.CityName,
            CityOthers = a.CityOthers,
            PinCode = a.PinCode,
            MobileNo = a.MobileNo,
            PermanentAddress = a.PermanentAddress,
            PermanentCountryId = a.PermanentCountryId,
            PermanentCountryName = a.PermanentCountry?.CountryName,
            PermanentStateId = a.PermanentStateId,
            PermanentStateName = a.PermanentState?.StateName,
            PermanentCityId = a.PermanentCityId,
            PermanentCityName = a.PermanentCity?.CityName,
            PermanentCityOthers = a.PermanentCityOthers,
            PermanentPinCode = a.PermanentPinCode
             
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
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));


        var targetUserId = dto.UserId ?? loggedInUserId;

       
        AppLogger.Info($"[Service] Creating contact address for UserId={targetUserId} by LoggedInUser={loggedInUserId}");

        var entity = new ContactAddress
        {
            UserId = targetUserId,
            Address = dto.Address,
            CountryId = (short?)dto.CountryId,
            StateId = (short?)dto.StateId,
            CityId = (short?)dto.CityId,
            CityOthers = dto.CityOthers,
            PinCode = dto.PinCode,
            MobileNo = dto.MobileNo,
            IsSameAsPermanent = dto.IsSameAsPermanent,
            PermanentAddress = dto.PermanentAddress,
            PermanentCountryId = (short?)dto.PermanentCountryId,
            PermanentStateId = (short?)dto.PermanentStateId,
            PermanentCityId = (short?)dto.PermanentCityId,
            PermanentCityOthers = dto.PermanentCityOthers,
            PermanentPinCode = dto.PermanentPinCode,
            CreatedBy = loggedInUserId, 
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _contactAddressRepo.SaveAsync(entity, ct);

       
        var auditData = new
        {
            entity.AddressId,
            entity.UserId,
            entity.Address,
            entity.CountryId,
            entity.StateId,
            entity.CityId,
            entity.CityOthers,
            entity.PinCode,
            entity.MobileNo,
            entity.IsSameAsPermanent,
            entity.PermanentAddress,
            entity.PermanentCountryId,
            entity.PermanentStateId,
            entity.PermanentCityId,
            entity.PermanentCityOthers,
            entity.PermanentPinCode,
            entity.CreatedBy,
            entity.CreatedAt,
            entity.IsActive
        };

        var auditId = await _auditRepository.AddAsync(
            nameof(ContactAddress),
            entity.AddressId.ToString(),
            null,
            auditData,
            "Created new contact address",
            loggedInUserId,
            ct);

        entity.ReasonId = auditId;
        await _contactAddressRepo.UpdateAsync(entity, ct);

        AppLogger.Info($"[Service] Contact address created successfully. AddressId={entity.AddressId}, UserId={targetUserId}");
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
        entity.CountryId = (short?)dto.CountryId;
        entity.StateId = (short?)dto.StateId;
        entity.CityId = (short?)dto.CityId;
        entity.CityOthers = dto.CityOthers;
        entity.PinCode = dto.PinCode;
        entity.MobileNo = dto.MobileNo;
        entity.IsSameAsPermanent = dto.IsSameAsPermanent;
        entity.PermanentAddress = dto.PermanentAddress;
        entity.PermanentCountryId = (short?)dto.PermanentCountryId;
        entity.PermanentStateId = (short?)dto.PermanentStateId;
        entity.PermanentCityId = (short?)dto.PermanentCityId;
        entity.PermanentCityOthers = dto.PermanentCityOthers;
        entity.PermanentPinCode = dto.PermanentPinCode;
      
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
