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
    public sealed class PunchTypeRepository : IPunchTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _reason;
        public PunchTypeRepository(HRMSDbContext db, IAuditRepository reason) { _db = db; _reason = reason; }

        public async Task<IReadOnlyList<PunchTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchTypeRepository.ListAsync | IsActive={isActive} Query={q}");
            var qry = _db.PunchTypeMasters.AsNoTracking().AsQueryable();
            if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.PunchTypeCode.Contains(q) || x.PunchTypeName.Contains(q));
            return await qry.OrderBy(x => x.PunchTypeId)
                .Select(e => new PunchTypeOutDto(e.PunchTypeId, e.PunchTypeCode, e.PunchTypeName, e.IsEntry, e.IsActive))
                .ToListAsync(ct);
        }

        public async Task<PunchTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchTypeRepository.GetAsync | Id={id}");
            var e = await _db.PunchTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.PunchTypeId == id, ct);
            return e is null ? null : new PunchTypeOutDto(e.PunchTypeId, e.PunchTypeCode, e.PunchTypeName, e.IsEntry, e.IsActive);
        }

        public async Task<PunchTypeOutDto> CreateAsync(PunchTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.EnsureUnique(await _db.PunchTypeMasters.AnyAsync(x => x.PunchTypeCode == dto.PunchTypeCode, ct), "Duplicate PunchTypeCode.");

            var e = new PunchTypeMaster
            {
                PunchTypeCode = dto.PunchTypeCode,
                PunchTypeName = dto.PunchTypeName,
                IsEntry = dto.IsEntry,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"PunchTypeRepository.CreateAsync | Code={dto.PunchTypeCode} Name={dto.PunchTypeName} User={createdBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.PunchTypeMasters.Add(e);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchTypeMaster", e.PunchTypeId.ToString(), null, e, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new PunchTypeOutDto(e.PunchTypeId, e.PunchTypeCode, e.PunchTypeName, e.IsEntry, e.IsActive);
        }

        public async Task<PunchTypeOutDto> UpdateAsync(int id, PunchTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchTypeRepository.UpdateAsync | Id={id} Name={dto.PunchTypeName} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.PunchTypeMasters.FirstOrDefaultAsync(x => x.PunchTypeId == id, ct),
                "PunchType not found.");

            var old = new { e.PunchTypeId, e.PunchTypeName, e.IsEntry, e.IsActive };
            e.PunchTypeName = dto.PunchTypeName;
            e.IsEntry = dto.IsEntry;
            e.IsActive = dto.IsActive;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchTypeMaster", e.PunchTypeId.ToString(), old, e, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new PunchTypeOutDto(e.PunchTypeId, e.PunchTypeCode, e.PunchTypeName, e.IsEntry, e.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchTypeRepository.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.PunchTypeMasters.FirstOrDefaultAsync(x => x.PunchTypeId == id, ct),
                "PunchType not found.");

            var old = new { e.PunchTypeId, e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchTypeMaster", e.PunchTypeId.ToString(), old, new { e.PunchTypeId, e.IsActive }, $"[ACTIVATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Warn($"PunchTypeRepository.SoftDeleteAsync | Id={id} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.PunchTypeMasters.FirstOrDefaultAsync(x => x.PunchTypeId == id, ct),
                "PunchType not found.");

            if (!e.IsActive) return;

            var old = new { e.PunchTypeId, e.IsActive };
            e.IsActive = false;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("PunchTypeMaster", e.PunchTypeId.ToString(), old, new { e.PunchTypeId, e.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
