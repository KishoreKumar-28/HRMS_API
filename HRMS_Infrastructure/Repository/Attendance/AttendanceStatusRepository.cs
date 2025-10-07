using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceStatusRepository : IAttendanceStatusRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public AttendanceStatusRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<IReadOnlyList<AttendanceStatusMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var query = _db.AttendanceStatusMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(x =>
                    EF.Functions.ILike(x.StatusCode, $"%{term}%") ||
                    EF.Functions.ILike(x.StatusName, $"%{term}%"));
            }

            return await query.OrderBy(x => x.StatusName).ToListAsync(ct);
        }

        public Task<AttendanceStatusMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.AttendanceStatusMasters.AsNoTracking().FirstOrDefaultAsync(x => x.StatusId == id, ct);

        public async Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default)
        {
            code = code.Trim().ToUpperInvariant();
            name = name.Trim().ToUpperInvariant();

            return await _db.AttendanceStatusMasters
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    (x.StatusCode.ToUpper() == code || x.StatusName.ToUpper() == name) &&
                    (!excludeId.HasValue || x.StatusId != excludeId.Value),
                    ct);
        }

        public async Task<AttendanceStatusMaster> CreateAsync(AttendanceStatusMaster entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceStatusMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(), null, entity, $"[CREATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<AttendanceStatusMaster> UpdateAsync(AttendanceStatusMaster oldEntity, AttendanceStatusMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceStatusMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceStatusMaster", newEntity.StatusId.ToString(), oldEntity, newEntity, $"[UPDATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(AttendanceStatusMaster oldEntity, AttendanceStatusMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceStatusMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceStatusMaster", newEntity.StatusId.ToString(), oldEntity,
                new { newEntity.StatusId, newEntity.IsActive }, $"[ACTIVATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(AttendanceStatusMaster oldEntity, AttendanceStatusMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceStatusMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceStatusMaster", newEntity.StatusId.ToString(), oldEntity,
                new { newEntity.StatusId, newEntity.IsActive }, $"[DELETE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
