using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceLocationRepository : IAttendanceLocationRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public AttendanceLocationRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<IReadOnlyList<AttendanceLocation>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.AttendanceLocations.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                qry = qry.Where(x => EF.Functions.ILike(x.LocationName, $"%{term}%"));
            }

            return await qry.OrderBy(x => x.LocationName).ToListAsync(ct);
        }

        public Task<AttendanceLocation?> GetAsync(int id, CancellationToken ct = default)
            => _db.AttendanceLocations.AsNoTracking().FirstOrDefaultAsync(x => x.LocationId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            name = name.Trim().ToUpperInvariant();

            return await _db.AttendanceLocations
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    x.LocationName.ToUpper() == name &&
                    (!excludeId.HasValue || x.LocationId != excludeId.Value),
                    ct);
        }

        public async Task<AttendanceLocation> CreateAsync(AttendanceLocation entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceLocations.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceLocations", entity.LocationId.ToString(), null, entity,
                $"[CREATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
            return entity;
        }

        // ✅ FIXED UpdateAsync
        public async Task<AttendanceLocation> UpdateAsync(AttendanceLocation oldEntity, AttendanceLocation newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // 🔹 Detach any existing tracked entity
            var local = _db.AttendanceLocations.Local.FirstOrDefault(x => x.LocationId == newEntity.LocationId);
            if (local != null)
                _db.Entry(local).State = EntityState.Detached;

            // 🔹 Attach and mark as modified
            _db.Attach(newEntity);
            _db.Entry(newEntity).State = EntityState.Modified;

            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync(
                "AttendanceLocations",
                newEntity.LocationId.ToString(),
                oldEntity,
                newEntity,
                $"[UPDATE] {reason.Trim()}",
                userId,
                ct);

            await tx.CommitAsync(ct);
            return newEntity;
        }

        // ✅ FIXED ActivateAsync
        public async Task ActivateAsync(AttendanceLocation oldEntity, AttendanceLocation newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var local = _db.AttendanceLocations.Local.FirstOrDefault(x => x.LocationId == newEntity.LocationId);
            if (local != null)
                _db.Entry(local).State = EntityState.Detached;

            _db.Attach(newEntity);
            _db.Entry(newEntity).Property(x => x.IsActive).IsModified = true;
            _db.Entry(newEntity).Property(x => x.EditedBy).IsModified = true;
            _db.Entry(newEntity).Property(x => x.EditedAt).IsModified = true;

            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync(
                "AttendanceLocations",
                newEntity.LocationId.ToString(),
                oldEntity,
                new { newEntity.LocationId, newEntity.IsActive },
                $"[ACTIVATE] {reason.Trim()}",
                userId,
                ct);

            await tx.CommitAsync(ct);
        }

        // ✅ FIXED DeleteAsync
        public async Task DeleteAsync(AttendanceLocation oldEntity, AttendanceLocation newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var local = _db.AttendanceLocations.Local.FirstOrDefault(x => x.LocationId == newEntity.LocationId);
            if (local != null)
                _db.Entry(local).State = EntityState.Detached;

            _db.Attach(newEntity);
            _db.Entry(newEntity).Property(x => x.IsActive).IsModified = true;
            _db.Entry(newEntity).Property(x => x.EditedBy).IsModified = true;
            _db.Entry(newEntity).Property(x => x.EditedAt).IsModified = true;

            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync(
                "AttendanceLocations",
                newEntity.LocationId.ToString(),
                oldEntity,
                new { newEntity.LocationId, newEntity.IsActive },
                $"[DELETE] {reason.Trim()}",
                userId,
                ct);

            await tx.CommitAsync(ct);
        }
    }
}
