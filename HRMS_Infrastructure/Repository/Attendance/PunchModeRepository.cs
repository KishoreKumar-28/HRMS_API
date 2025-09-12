using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchModeRepository : IPunchModeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _reason;
        public PunchModeRepository(HRMSDbContext db, IAuditRepository reason) { _db = db; _reason = reason; }

        public async Task<IReadOnlyList<PunchModeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchModeRepository.ListAsync | IsActive={isActive} Query={q}");
            var qry = _db.PunchModeMasters.AsNoTracking().AsQueryable();
            if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.PunchModeCode.Contains(q) || x.PunchModeName.Contains(q));
            return await qry.OrderBy(x => x.PunchModeId)
                .Select(e => new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive))
                .ToListAsync(ct);
        }

        public async Task<PunchModeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchModeRepository.GetAsync | Id={id}");
            var e = await _db.PunchModeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.PunchModeId == id, ct);
            return e is null ? null : new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive);
        }

        public async Task<PunchModeOutDto> CreateAsync(PunchModeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.EnsureUnique(await _db.PunchModeMasters.AnyAsync(x => x.PunchModeCode == dto.PunchModeCode, ct), "Duplicate PunchModeCode.");

            var e = new PunchModeMaster
            {
                PunchModeCode = dto.PunchModeCode,
                PunchModeName = dto.PunchModeName,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"PunchModeRepository.CreateAsync | Code={dto.PunchModeCode} Name={dto.PunchModeName} User={createdBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.PunchModeMasters.Add(e);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchModeMaster", e.PunchModeId.ToString(), null, e, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive);
        }

        public async Task<PunchModeOutDto> UpdateAsync(int id, PunchModeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchModeRepository.UpdateAsync | Id={id} Name={dto.PunchModeName} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.PunchModeMasters.FirstOrDefaultAsync(x => x.PunchModeId == id, ct),
                "PunchMode not found.");

            var old = new { e.PunchModeId, e.PunchModeName, e.IsActive };
            e.PunchModeName = dto.PunchModeName;
            e.IsActive = dto.IsActive;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchModeMaster", e.PunchModeId.ToString(), old, e, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchModeRepository.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.PunchModeMasters.FirstOrDefaultAsync(x => x.PunchModeId == id, ct),
                "PunchMode not found.");

            var old = new { e.PunchModeId, e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchModeMaster", e.PunchModeId.ToString(), old, new { e.PunchModeId, e.IsActive }, $"[ACTIVATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Warn($"PunchModeRepository.SoftDeleteAsync | Id={id} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.PunchModeMasters.FirstOrDefaultAsync(x => x.PunchModeId == id, ct),
                "PunchMode not found.");

            if (!e.IsActive) return;

            var old = new { e.PunchModeId, e.IsActive };
            e.IsActive = false;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchModeMaster", e.PunchModeId.ToString(), old, new { e.PunchModeId, e.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
