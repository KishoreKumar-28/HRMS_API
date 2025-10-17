using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Notifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Notifications
{
    public sealed class UserDeviceRepository : IUserDeviceRepository
    {
        private readonly HRMSDbContext _db;
        public UserDeviceRepository(HRMSDbContext db) => _db = db;

        public async Task UpsertAsync(UserDevice entity, CancellationToken ct)
        {
            var existing = await _db.UserDevices.FirstOrDefaultAsync(x => x.FcmToken == entity.FcmToken, ct);
            if (existing is null)
                _db.UserDevices.Add(entity);
            else
            {
                existing.UserId = entity.UserId;
                existing.CompanyId = entity.CompanyId;
                existing.BranchId = entity.BranchId;
                existing.DeviceTypeId = entity.DeviceTypeId;
                existing.IsActive = true;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            await _db.SaveChangesAsync(ct);
        }

        public Task<List<string>> GetActiveTokensAsync(int userId, Guid companyId, short branchId, CancellationToken ct) =>
            _db.UserDevices
                .Where(x => x.UserId == userId && x.CompanyId == companyId && x.BranchId == branchId && x.IsActive)
                .Select(x => x.FcmToken)
                .ToListAsync(ct);

        public async Task DeactivateTokenAsync(string token, CancellationToken ct)
        {
            var d = await _db.UserDevices.FirstOrDefaultAsync(x => x.FcmToken == token, ct);
            if (d is null) return;
            d.IsActive = false;
            d.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }
}
