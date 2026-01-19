using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceStatusRepository : IAttendanceStatusRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;

        public AttendanceStatusRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<(IReadOnlyList<AttendanceStatusMaster> Items, int TotalCount)> ListAsync(
            bool? isActive, bool? isHalfDayApplicable, string? q, int page, int pageSize, CancellationToken ct = default)
        {
            var query = _db.AttendanceStatusMasters.AsNoTracking();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (isHalfDayApplicable is not null)
                query = query.Where(x => x.IsHalfDayApplicable == isHalfDayApplicable);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x =>
                    EF.Functions.ILike(x.StatusName, $"%{q.Trim()}%") ||
                    EF.Functions.ILike(x.StatusCode, $"%{q.Trim()}%"));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.StatusName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<AttendanceStatusMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.AttendanceStatusMasters.AsNoTracking().FirstOrDefaultAsync(x => x.StatusId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.AttendanceStatusMasters
                .AsNoTracking()
                .AnyAsync(x => x.StatusName.ToUpper() == upper &&
                               (!excludeId.HasValue || x.StatusId != excludeId), ct);
        }

        public async Task<AttendanceStatusMaster> CreateAsync(
            AttendanceStatusMaster entity,
            string reasonText, int createdBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.AttendanceStatusMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(), null, entity, reasonText, createdBy, ct);
            await tx.CommitAsync(ct);

            return entity;
        }

        public async Task<AttendanceStatusMaster> UpdateAsync(
            AttendanceStatusMaster entity,
            object oldSnapshot,
            string reasonText,
            int editedBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            var tracked = _db.ChangeTracker.Entries<AttendanceStatusMaster>()
                .FirstOrDefault(e => e.Entity.StatusId == entity.StatusId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            var dbEntity = await _db.AttendanceStatusMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.StatusId == entity.StatusId, ct)
                ?? throw new InvalidOperationException("Record not found.");

            dbEntity.StatusName = entity.StatusName;
            dbEntity.StatusCode = entity.StatusCode;
            dbEntity.EditedBy = editedBy;
            dbEntity.EditedAt = DateTime.UtcNow;
            dbEntity.IsActive = entity.IsActive;

            _db.Entry(dbEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                "AttendanceStatusMaster",
                dbEntity.StatusId.ToString(),
                oldSnapshot,
                dbEntity,
                reasonText,
                editedBy,
                ct);

            await tx.CommitAsync(ct);
            return dbEntity;
        }

        public async Task ActivateAsync(int id, bool active, string reasonText, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.AttendanceStatusMasters.FindAsync(new object[] { id }, ct)
                ?? throw new InvalidOperationException("Record not found.");

            var old = new { e.IsActive };

            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("AttendanceStatusMaster", e.StatusId.ToString(), old, e, reasonText, editedBy, ct);

            await tx.CommitAsync(ct);
        }
    }
}
