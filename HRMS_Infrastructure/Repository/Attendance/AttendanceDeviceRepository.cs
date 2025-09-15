using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceDeviceRepository : IAttendanceDeviceRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _reason;
        public AttendanceDeviceRepository(HRMSDbContext db, IAuditRepository reason)
        {
            _db = db;
            _reason = reason;
        }

        public async Task<IReadOnlyList<AttendanceDeviceOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendanceDeviceRepository.ListAsync | IsActive={isActive} Query={q}");
            var qry = _db.AttendanceDevices.AsNoTracking().AsQueryable();
            if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.DeviceName.Contains(q));
            return await qry.OrderBy(x => x.DeviceId)
                .Select(e => new AttendanceDeviceOutDto(e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive))
                .ToListAsync(ct);
        }

        public async Task<AttendanceDeviceOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendanceDeviceRepository.GetAsync | Id={id}");
            var e = await _db.AttendanceDevices.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceId == id, ct);
            return e is null ? null : new AttendanceDeviceOutDto(e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> CreateAsync(AttendanceDeviceCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.EnsureUnique(await _db.AttendanceDevices.AnyAsync(x => x.DeviceName == dto.DeviceName, ct), "Duplicate DeviceName.");

            var e = new AttendanceDevice
            {
                DeviceName = dto.DeviceName,
                DeviceTypeId = dto.DeviceTypeId,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.AttendanceDevices.Add(e);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceDevice", e.DeviceId.ToString(), null, e, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new AttendanceDeviceOutDto(e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> UpdateAsync(int id, AttendanceDeviceUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            var e = Guard.EnsureFound(await _db.AttendanceDevices.FirstOrDefaultAsync(x => x.DeviceId == id, ct), "Device not found.");
            var old = new { e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive };

            e.DeviceName = dto.DeviceName;
            e.DeviceTypeId = dto.DeviceTypeId;
            e.IsActive = dto.IsActive;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceDevice", e.DeviceId.ToString(), old, e, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new AttendanceDeviceOutDto(e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            var e = Guard.EnsureFound(await _db.AttendanceDevices.FirstOrDefaultAsync(x => x.DeviceId == id, ct), "Device not found.");
            var old = new { e.DeviceId, e.IsActive };

            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceDevice", e.DeviceId.ToString(), old, new { e.DeviceId, e.IsActive }, $"[ACTIVATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            var e = Guard.EnsureFound(await _db.AttendanceDevices.FirstOrDefaultAsync(x => x.DeviceId == id, ct), "Device not found.");
            if (!e.IsActive) return;

            var old = new { e.DeviceId, e.IsActive };
            e.IsActive = false;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceDevice", e.DeviceId.ToString(), old, new { e.DeviceId, e.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
