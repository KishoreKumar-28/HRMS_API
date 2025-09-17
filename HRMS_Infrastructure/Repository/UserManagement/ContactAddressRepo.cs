using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.UserManagement;

public class ContactAddressRepo : IContactAddress
{
    private readonly HRMSDbContext _dbContext;
    public ContactAddressRepo(HRMSDbContext dbContext) => _dbContext = dbContext;

    public async Task<IEnumerable<ContactAddress>> GetContactAddressListAsync(
     int? userId = null,
     int? addressId = null,
     bool? isActive = null,
     CancellationToken ct = default)
    {
        var query = _dbContext.ContactAddresses
            .Include(ca => ca.CreatedByNavigation)
            .Include(ca => ca.EditedByNavigation)
            .AsQueryable();

        if (userId.HasValue)
            query = query.Where(ca => ca.UserId == userId);

        if (addressId.HasValue)
            query = query.Where(ca => ca.AddressId == addressId);

        if (isActive.HasValue)
            query = query.Where(ca => ca.IsActive == isActive);

        return await query.ToListAsync(ct);
    }



    public async Task<ContactAddress?> GetByIdAsync(int addressId, CancellationToken ct = default)
    {
        return await _dbContext.ContactAddresses.FindAsync(new object[] { addressId }, ct);
    }

    public async Task SaveAsync(ContactAddress entity, CancellationToken ct = default)
    {
        await _dbContext.ContactAddresses.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ContactAddress entity, CancellationToken ct = default)
    {
        _dbContext.ContactAddresses.Update(entity);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(ContactAddress entity, CancellationToken ct = default)
    {
        _dbContext.ContactAddresses.Update(entity);  
        await _dbContext.SaveChangesAsync(ct);
    }
}
