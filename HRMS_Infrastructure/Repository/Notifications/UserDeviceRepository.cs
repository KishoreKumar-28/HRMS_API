using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Notifications;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Notifications
{
    /// <summary>
    /// Repository for user device registration and token management with audit logging.
    /// </summary>
    public sealed class UserDeviceRepository : IUserDeviceRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;
        private readonly CurrentUserAccessor _me;

        public UserDeviceRepository(HRMSDbContext db, IAuditRepository auditRepo, CurrentUserAccessor me)
        {
            _db = db;
            _auditRepo = auditRepo;
            _me = me;
        }

        #region Upsert (Register or Update)
        public async Task UpsertAsync(UserDevice entity, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            // SAFETY CHECKS — validate foreign keys BEFORE hitting SaveChanges

            bool userExists = await _db.Users.AnyAsync(u => u.UserId == entity.UserId, ct);
            if (!userExists)
                throw new InvalidOperationException("Invalid UserId provided.");

            bool companyExists = await _db.Companies.AnyAsync(c => c.CompanyId == entity.CompanyId, ct);
            bool branchExists = await _db.Branches.AnyAsync(b => b.BranchId == entity.BranchId, ct);

            if (!companyExists || !branchExists)
                throw new InvalidOperationException("Invalid CompanyId or BranchId provided.");

            // CHECK: Is this FCM token already registered previously?

            var existingTokenGlobal = await _db.UserDevices
                .FirstOrDefaultAsync(x => x.FcmToken == entity.FcmToken, ct);

            // CASE 1: TOKEN EXISTS IN SYSTEM BUT BELONGS TO ANOTHER USER
            // Reassign token to new user & purge duplicates safely

            if (existingTokenGlobal != null && existingTokenGlobal.UserId != entity.UserId)
            {
                // STEP 1: reassign to new user
                var old = new
                {
                    existingTokenGlobal.UserId,
                    existingTokenGlobal.CompanyId,
                    existingTokenGlobal.BranchId,
                    existingTokenGlobal.DeviceTypeId,
                    existingTokenGlobal.UpdatedAt
                };

                existingTokenGlobal.UserId = entity.UserId;
                existingTokenGlobal.CompanyId = entity.CompanyId;
                existingTokenGlobal.BranchId = entity.BranchId;
                existingTokenGlobal.DeviceTypeId = entity.DeviceTypeId;
                existingTokenGlobal.IsActive = true;
                existingTokenGlobal.UpdatedAt = DateTime.UtcNow;

                await _db.SaveChangesAsync(ct);

                // STEP 2: remove duplicates SAFELY AFTER successful update
                var duplicates = await _db.UserDevices
                    .Where(x => x.FcmToken == entity.FcmToken &&
                                x.UserDeviceId != existingTokenGlobal.UserDeviceId)
                    .ToListAsync(ct);

                if (duplicates.Count > 0)
                {
                    _db.UserDevices.RemoveRange(duplicates);
                    await _db.SaveChangesAsync(ct);
                }

                // STEP 3: Audit log
                await _auditRepo.AddAsync(
                    "UserDevice",
                    existingTokenGlobal.UserDeviceId.ToString(),
                    old,
                    new
                    {
                        existingTokenGlobal.UserId,
                        existingTokenGlobal.CompanyId,
                        existingTokenGlobal.BranchId,
                        existingTokenGlobal.DeviceTypeId,
                        existingTokenGlobal.IsActive,
                        existingTokenGlobal.UpdatedAt
                    },
                    "FCM token reassigned to new user",
                    _me.UserIdInt(),
                    ct);

                await tx.CommitAsync(ct);
                return;
            }

            // CASE 2: TOKEN DOES NOT EXIST FOR THIS USER → CREATE NEW DEVICE

            var existingDevices = await _db.UserDevices
                .Where(x =>
                    x.UserId == entity.UserId &&
                    x.CompanyId == entity.CompanyId &&
                    x.BranchId == entity.BranchId &&
                    x.DeviceTypeId == entity.DeviceTypeId)
                .OrderByDescending(x => x.UpdatedAt)
                .ToListAsync(ct);

            var existingToken = existingDevices.FirstOrDefault(x => x.FcmToken == entity.FcmToken);

            // NEW TOKEN REGISTRATION
            
            if (existingToken is null)
            {
                entity.IsActive = true;
                entity.UpdatedAt = DateTime.UtcNow;

                _db.UserDevices.Add(entity);
                await _db.SaveChangesAsync(ct);

                // Audit
                await _auditRepo.AddAsync(
                    "UserDevice",
                    entity.UserDeviceId.ToString(),
                    null,
                    entity,
                    "New FCM token registered",
                    _me.UserIdInt(),
                    ct);

                // Keep latest 2 entries — delete older ones
                var extraDevices = existingDevices
                    .OrderByDescending(x => x.UpdatedAt)
                    .Skip(2)
                    .ToList();

                if (extraDevices.Count > 0)
                {
                    _db.UserDevices.RemoveRange(extraDevices);
                    await _db.SaveChangesAsync(ct);
                }

                await tx.CommitAsync(ct);
                return;
            }

            // CASE 3: TOKEN ALREADY EXISTS FOR SAME USER → JUST REFRESH

            var oldToken = new
            {
                existingToken.FcmToken,
                existingToken.UpdatedAt,
                existingToken.IsActive
            };

            existingToken.IsActive = true;
            existingToken.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                "UserDevice",
                existingToken.UserDeviceId.ToString(),
                oldToken,
                existingToken,
                "Existing FCM token refreshed",
                _me.UserIdInt(),
                ct);

            await tx.CommitAsync(ct);
        }
        #endregion

        #region Get Active Tokens
        public async Task<List<string>> GetActiveTokensAsync(int userId, Guid companyId, short? branchId, CancellationToken ct = default)
        {
            return await _db.UserDevices
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.CompanyId == companyId && x.BranchId == branchId && x.IsActive)
                .Select(x => x.FcmToken)
                .ToListAsync(ct);
        }
        #endregion

        #region Deactivate Invalid Token
        public async Task DeactivateTokenAsync(string token, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            var device = await _db.UserDevices.FirstOrDefaultAsync(x => x.FcmToken == token, ct);
            if (device is null)
                return;

            var old = new { device.IsActive };
            device.IsActive = false;
            device.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                "UserDevice",
                device.UserDeviceId.ToString(),
                old,
                device,
                "Invalid FCM token deactivated",
                _me.UserIdInt(),
                ct);

            await tx.CommitAsync(ct);
        }
        #endregion
    }
}
