using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class DeviceTypeRepository : IDeviceTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public DeviceTypeRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<IReadOnlyList<DeviceTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.DeviceTypeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                qry = qry.Where(x =>
                    EF.Functions.ILike(x.DeviceTypeCode, $"%{term}%") ||
                    EF.Functions.ILike(x.DeviceTypeName, $"%{term}%"));
            }

            return await qry.OrderBy(x => x.DeviceTypeId).ToListAsync(ct);
        }

        public Task<DeviceTypeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.DeviceTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceTypeId == id, ct);

        public async Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default)
        {
            code = code.Trim().ToUpperInvariant();
            name = name.Trim().ToUpperInvariant();

            return await _db.DeviceTypeMasters
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    (x.DeviceTypeCode.ToUpper() == code || x.DeviceTypeName.ToUpper() == name) &&
                    (!excludeId.HasValue || x.DeviceTypeId != excludeId.Value),
                    ct);
        }

        public async Task<DeviceTypeMaster> CreateAsync(DeviceTypeMaster entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.DeviceTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("DeviceTypeMaster", entity.DeviceTypeId.ToString(), null, entity, $"[CREATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<DeviceTypeMaster> UpdateAsync(DeviceTypeMaster oldEntity, DeviceTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.DeviceTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("DeviceTypeMaster", newEntity.DeviceTypeId.ToString(), oldEntity, newEntity, $"[UPDATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(DeviceTypeMaster oldEntity, DeviceTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.DeviceTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("DeviceTypeMaster", newEntity.DeviceTypeId.ToString(), oldEntity,
                new { newEntity.DeviceTypeId, newEntity.IsActive }, $"[ACTIVATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(DeviceTypeMaster oldEntity, DeviceTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.DeviceTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("DeviceTypeMaster", newEntity.DeviceTypeId.ToString(), oldEntity,
                new { newEntity.DeviceTypeId, newEntity.IsActive }, $"[DELETE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
