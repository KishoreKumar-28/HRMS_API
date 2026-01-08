using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

namespace HRMS_Infrastructure.Repository.UserManagement;

public class ContactAddressRepo : IContactAddress
{
    private readonly HRMSDbContext _dbContext;
    public ContactAddressRepo(HRMSDbContext dbContext) => _dbContext = dbContext;

    public async Task<(IEnumerable<ContactAddress> ContactAddresses, int TotalCount)> GetContactAddressListAsync(
     int loggedInUserId,
     int? userId = null,
     int? addressId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken ct = default)
    {
        var query = _dbContext.ContactAddresses
            .Include(ca => ca.CreatedByNavigation)
            .Include(ca => ca.EditedByNavigation)
            .Include(ca => ca.City)
            .Include(ca => ca.Country)
            .Include(ca => ca.State)
            .Include(ca => ca.User)
            .Include(ca => ca.PermanentCity)
            .Include(ca => ca.PermanentCountry)
            .Include(ca => ca.PermanentState)
            .AsQueryable();

        if (companyId.HasValue)
            query = query.Where(ca => ca.User.CompanyId == companyId.Value);

        if (branchId.HasValue)
            query = query.Where(ca => ca.User.BranchId == branchId.Value);

        if (userId.HasValue)
            query = query.Where(ca => ca.UserId == userId.Value);

        if (addressId.HasValue)
            query = query.Where(ca => ca.AddressId == addressId.Value);

        if (isActive.HasValue)
            query = query.Where(ca => ca.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(ca =>
                (!string.IsNullOrEmpty(ca.Address) && ca.Address.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                (ca.City != null && !string.IsNullOrEmpty(ca.City.CityName) && ca.City.CityName.Contains(searchText, StringComparison.OrdinalIgnoreCase)));
        }

        var totalCount = await query.CountAsync(ct);

        var addresses = await query
            .OrderByDescending(ca => ca.CreatedAt)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (addresses, totalCount);
    }

    public async Task<bool> IsActiveUserExists(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users
            .AnyAsync(u => u.UserId == userId && u.IsActive == true, cancellationToken);
    }

    public async Task<ContactAddress?> GetByIdAsync(int addressId, CancellationToken ct = default)
    {
        return await _dbContext.ContactAddresses.FindAsync(new object[] { addressId }, ct);
    }

    public async Task SaveAsync(ContactAddress entity, CancellationToken ct = default)
    {
        var pendingStatus = await _dbContext.Statuses
               .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
               ?? throw new Exception("Pending status not found.");
            entity.StatusId = pendingStatus.StatusId;
        await _dbContext.ContactAddresses.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ContactAddress entity, CancellationToken ct = default)
    {
        var pendingStatus = await _dbContext.Statuses
               .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
               ?? throw new Exception("Pending status not found.");
        entity.StatusId = pendingStatus.StatusId;
        _dbContext.ContactAddresses.Update(entity);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(ContactAddress entity, CancellationToken ct = default)
    {
        _dbContext.ContactAddresses.Update(entity);  
        await _dbContext.SaveChangesAsync(ct);
    }
}
