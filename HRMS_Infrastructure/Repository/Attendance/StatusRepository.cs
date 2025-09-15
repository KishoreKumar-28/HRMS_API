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
    public sealed class StatusRepository : IStatusRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _reason;
        public StatusRepository(HRMSDbContext db, IAuditRepository reason) { _db = db; _reason = reason; }

        public async Task<IReadOnlyList<StatusOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"StatusRepository.ListAsync | IsActive={isActive} Query={q}");
            var qry = _db.AttendanceStatusMasters.AsNoTracking().AsQueryable();
            if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.StatusCode.Contains(q) || x.StatusName.Contains(q));
            return await qry
                .OrderBy(x => x.StatusName)
                .Select(e => new StatusOutDto(e.StatusId, e.StatusCode, e.StatusName, e.IsCountedAsPresent, e.IsDeductible, e.IsActive))
                .ToListAsync(ct);
        }

        public async Task<StatusOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"StatusRepository.GetAsync | Id={id}");
            var e = await _db.AttendanceStatusMasters.AsNoTracking().FirstOrDefaultAsync(x => x.StatusId == id, ct);
            return e is null ? null : new StatusOutDto(e.StatusId, e.StatusCode, e.StatusName, e.IsCountedAsPresent, e.IsDeductible, e.IsActive);
        }

        public async Task<StatusOutDto> CreateAsync(StatusCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.EnsureUnique(await _db.AttendanceStatusMasters.AnyAsync(x => x.StatusCode == dto.StatusCode, ct), "Duplicate StatusCode.");

            var e = new AttendanceStatusMaster
            {
                StatusCode = dto.StatusCode,
                StatusName = dto.StatusName,
                IsCountedAsPresent = dto.IsCountedAsPresent,
                IsDeductible = dto.IsDeductible,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"StatusRepository.CreateAsync | Code={dto.StatusCode} Name={dto.StatusName} User={createdBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.AttendanceStatusMasters.Add(e);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceStatusMaster", e.StatusId.ToString(), null, e, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new StatusOutDto(e.StatusId, e.StatusCode, e.StatusName, e.IsCountedAsPresent, e.IsDeductible, e.IsActive);
        }

        public async Task<StatusOutDto> UpdateAsync(int id, StatusUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"StatusRepository.UpdateAsync | Id={id} Name={dto.StatusName} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.AttendanceStatusMasters.FirstOrDefaultAsync(x => x.StatusId == id, ct),
                "Status not found.");

            var old = new { e.StatusId, e.StatusName, e.IsCountedAsPresent, e.IsDeductible, e.IsActive };
            e.StatusName = dto.StatusName;
            e.IsCountedAsPresent = dto.IsCountedAsPresent;
            e.IsDeductible = dto.IsDeductible;
            e.IsActive = dto.IsActive;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceStatusMaster", e.StatusId.ToString(), old, e, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new StatusOutDto(e.StatusId, e.StatusCode, e.StatusName, e.IsCountedAsPresent, e.IsDeductible, e.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"StatusRepository.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.AttendanceStatusMasters.FirstOrDefaultAsync(x => x.StatusId == id, ct),
                "Status not found.");

            var old = new { e.StatusId, e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceStatusMaster", e.StatusId.ToString(), old, new { e.StatusId, e.IsActive }, $"[ACTIVATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Warn($"StatusRepository.SoftDeleteAsync | Id={id} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.AttendanceStatusMasters.FirstOrDefaultAsync(x => x.StatusId == id, ct),
                "Status not found.");

            if (!e.IsActive) return;

            var old = new { e.StatusId, e.IsActive };
            e.IsActive = false;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceStatusMaster", e.StatusId.ToString(), old, new { e.StatusId, e.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
