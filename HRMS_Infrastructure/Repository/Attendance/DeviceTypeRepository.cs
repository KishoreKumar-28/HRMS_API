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
    public sealed class DeviceTypeRepository : IDeviceTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _reason;
        public DeviceTypeRepository(HRMSDbContext db, IAuditRepository reason) { _db = db; _reason = reason; }

        public async Task<IReadOnlyList<DeviceTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"DeviceTypeRepository.ListAsync | IsActive={isActive} Query={q}");
            var qry = _db.DeviceTypeMasters.AsNoTracking().AsQueryable();
            if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.DeviceTypeCode.Contains(q) || x.DeviceTypeName.Contains(q));
            return await qry.OrderBy(x => x.DeviceTypeId)
                .Select(e => new DeviceTypeOutDto(e.DeviceTypeId, e.DeviceTypeCode, e.DeviceTypeName, e.IsActive))
                .ToListAsync(ct);
        }

        public async Task<DeviceTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"DeviceTypeRepository.GetAsync | Id={id}");
            var e = await _db.DeviceTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceTypeId == id, ct);
            return e is null ? null : new DeviceTypeOutDto(e.DeviceTypeId, e.DeviceTypeCode, e.DeviceTypeName, e.IsActive);
        }

        public async Task<DeviceTypeOutDto> CreateAsync(DeviceTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.EnsureUnique(await _db.DeviceTypeMasters.AnyAsync(x => x.DeviceTypeCode == dto.DeviceTypeCode, ct), "Duplicate DeviceTypeCode.");

            var e = new DeviceTypeMaster
            {
                DeviceTypeCode = dto.DeviceTypeCode,
                DeviceTypeName = dto.DeviceTypeName,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"DeviceTypeRepository.CreateAsync | Code={dto.DeviceTypeCode} Name={dto.DeviceTypeName} User={createdBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.DeviceTypeMasters.Add(e);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("DeviceTypeMaster", e.DeviceTypeId.ToString(), null, e, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new DeviceTypeOutDto(e.DeviceTypeId, e.DeviceTypeCode, e.DeviceTypeName, e.IsActive);
        }

        public async Task<DeviceTypeOutDto> UpdateAsync(int id, DeviceTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"DeviceTypeRepository.UpdateAsync | Id={id} Name={dto.DeviceTypeName} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.DeviceTypeMasters.FirstOrDefaultAsync(x => x.DeviceTypeId == id, ct),
                "DeviceType not found.");

            var old = new { e.DeviceTypeId, e.DeviceTypeName, e.IsActive };
            e.DeviceTypeName = dto.DeviceTypeName;
            e.IsActive = dto.IsActive;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("DeviceTypeMaster", e.DeviceTypeId.ToString(), old, e, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new DeviceTypeOutDto(e.DeviceTypeId, e.DeviceTypeCode, e.DeviceTypeName, e.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"DeviceTypeRepository.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.DeviceTypeMasters.FirstOrDefaultAsync(x => x.DeviceTypeId == id, ct),
                "DeviceType not found.");

            var old = new { e.DeviceTypeId, e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("DeviceTypeMaster", e.DeviceTypeId.ToString(), old, new { e.DeviceTypeId, e.IsActive }, $"[ACTIVATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Warn($"DeviceTypeRepository.SoftDeleteAsync | Id={id} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.DeviceTypeMasters.FirstOrDefaultAsync(x => x.DeviceTypeId == id, ct),
                "DeviceType not found.");

            if (!e.IsActive) return;

            var old = new { e.DeviceTypeId, e.IsActive };
            e.IsActive = false;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("DeviceTypeMaster", e.DeviceTypeId.ToString(), old, new { e.DeviceTypeId, e.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
