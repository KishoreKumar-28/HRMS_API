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

        public async Task<IReadOnlyList<AttendanceStatusMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var query = _db.AttendanceStatusMasters.AsNoTracking();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.StatusName, $"%{q.Trim()}%"));

            return await query.OrderBy(x => x.StatusName).ToListAsync(ct);
        }

        public Task<AttendanceStatusMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.AttendanceStatusMasters.AsNoTracking().FirstOrDefaultAsync(x => x.StatusId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.AttendanceStatusMasters
                .AsNoTracking()
                .AnyAsync(x => x.IsActive && x.StatusName.ToUpper() == upper &&
                               (!excludeId.HasValue || x.StatusId != excludeId), ct);
        }

        public async Task<AttendanceStatusMaster> CreateAsync(
            AttendanceStatusMaster entity,
            string reasonText, int createdBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                _db.AttendanceStatusMasters.Add(entity);
                await _db.SaveChangesAsync(ct);

                await _auditRepo.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(), null, entity, reasonText, createdBy, ct);
                await tx.CommitAsync(ct);

                return entity;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<AttendanceStatusMaster> UpdateAsync(
            AttendanceStatusMaster entity, object oldSnapshot,
            string reasonText, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                _db.AttendanceStatusMasters.Update(entity);
                await _db.SaveChangesAsync(ct);

                await _auditRepo.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(), oldSnapshot, entity, reasonText, editedBy, ct);
                await tx.CommitAsync(ct);

                return entity;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task ActivateAsync(int id, bool active, string reasonText, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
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
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task DeleteAsync(int id, string reasonText, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var e = await _db.AttendanceStatusMasters.FindAsync(new object[] { id }, ct)
                    ?? throw new InvalidOperationException("Record not found.");

                var old = new { e.StatusCode, e.StatusName, e.IsActive };

                _db.AttendanceStatusMasters.Remove(e);
                await _db.SaveChangesAsync(ct);

                await _auditRepo.AddAsync("AttendanceStatusMaster", id.ToString(), old, null, reasonText, editedBy, ct);
                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
