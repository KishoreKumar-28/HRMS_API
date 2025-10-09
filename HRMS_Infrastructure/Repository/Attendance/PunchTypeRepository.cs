using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchTypeRepository : IPunchTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;
        public PunchTypeRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<IReadOnlyList<PunchTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var query = _db.PunchTypeMasters.AsNoTracking();
            if (isActive is not null) query = query.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.PunchTypeName, $"%{q.Trim()}%"));
            return await query.OrderBy(x => x.PunchTypeName).ToListAsync(ct);
        }

        public Task<PunchTypeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.PunchTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.PunchTypeId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.PunchTypeMasters.AsNoTracking()
                .AnyAsync(x => x.IsActive && x.PunchTypeName.ToUpper() == upper &&
                               (!excludeId.HasValue || x.PunchTypeId != excludeId), ct);
        }

        public async Task<PunchTypeMaster> CreateAsync(PunchTypeMaster entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                _db.PunchTypeMasters.Add(entity);
                await _db.SaveChangesAsync(ct);
                await _auditRepo.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(), null, entity, reason, createdBy, ct);
                await tx.CommitAsync(ct);
                return entity;
            }
            catch { await tx.RollbackAsync(ct); throw; }
        }

        public async Task<PunchTypeMaster> UpdateAsync(PunchTypeMaster entity, object oldSnapshot, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                _db.PunchTypeMasters.Update(entity);
                await _db.SaveChangesAsync(ct);
                await _auditRepo.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(), oldSnapshot, entity, reason, editedBy, ct);
                await tx.CommitAsync(ct);
                return entity;
            }
            catch { await tx.RollbackAsync(ct); throw; }
        }

        public async Task ActivateAsync(int id, bool active, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var e = await _db.PunchTypeMasters.FindAsync(new object[] { id }, ct)
                    ?? throw new InvalidOperationException("Record not found.");
                var old = new { e.IsActive };
                e.IsActive = active;
                e.EditedBy = editedBy;
                e.EditedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync(ct);
                await _auditRepo.AddAsync("PunchTypeMaster", e.PunchTypeId.ToString(), old, e, reason, editedBy, ct);
                await tx.CommitAsync(ct);
            }
            catch { await tx.RollbackAsync(ct); throw; }
        }

        public async Task DeleteAsync(int id, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var e = await _db.PunchTypeMasters.FindAsync(new object[] { id }, ct)
                    ?? throw new InvalidOperationException("Record not found.");
                var old = new { e.PunchTypeCode, e.PunchTypeName, e.IsActive };
                _db.PunchTypeMasters.Remove(e);
                await _db.SaveChangesAsync(ct);
                await _auditRepo.AddAsync("PunchTypeMaster", id.ToString(), old, null, reason, editedBy, ct);
                await tx.CommitAsync(ct);
            }
            catch { await tx.RollbackAsync(ct); throw; }
        }
    }
}
