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
    public sealed class RegTypeRepository : IRegTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _reason;
        public RegTypeRepository(HRMSDbContext db, IAuditRepository reason) { _db = db; _reason = reason; }

        public async Task<IReadOnlyList<RegTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"RegTypeRepository.ListAsync | IsActive={isActive} Query={q}");
            var qry = _db.RegularizationTypeMasters.AsNoTracking().AsQueryable();
            if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.RegularizationTypeCode.Contains(q) || x.RegularizationTypeName.Contains(q));
            return await qry.OrderBy(x => x.RegularizationTypeId)
                .Select(e => new RegTypeOutDto(e.RegularizationTypeId, e.RegularizationTypeCode, e.RegularizationTypeName, e.RequiresManagerApproval, e.IsActive))
                .ToListAsync(ct);
        }

        public async Task<RegTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"RegTypeRepository.GetAsync | Id={id}");
            var e = await _db.RegularizationTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.RegularizationTypeId == id, ct);
            return e is null ? null : new RegTypeOutDto(e.RegularizationTypeId, e.RegularizationTypeCode, e.RegularizationTypeName, e.RequiresManagerApproval, e.IsActive);
        }

        public async Task<RegTypeOutDto> CreateAsync(RegTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.EnsureUnique(await _db.RegularizationTypeMasters.AnyAsync(x => x.RegularizationTypeCode == dto.RegularizationTypeCode, ct), "Duplicate RegularizationTypeCode.");

            var e = new RegularizationTypeMaster
            {
                RegularizationTypeCode = dto.RegularizationTypeCode,
                RegularizationTypeName = dto.RegularizationTypeName,
                RequiresManagerApproval = dto.RequiresApproval,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"RegTypeRepository.CreateAsync | Code={dto.RegularizationTypeCode} Name={dto.RegularizationTypeName} User={createdBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.RegularizationTypeMasters.Add(e);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("RegularizationTypeMaster", e.RegularizationTypeId.ToString(), null, e, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new RegTypeOutDto(e.RegularizationTypeId, e.RegularizationTypeCode, e.RegularizationTypeName, e.RequiresManagerApproval, e.IsActive);
        }

        public async Task<RegTypeOutDto> UpdateAsync(int id, RegTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"RegTypeRepository.UpdateAsync | Id={id} Name={dto.RegularizationTypeName} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.RegularizationTypeMasters.FirstOrDefaultAsync(x => x.RegularizationTypeId == id, ct),
                "RegularizationType not found.");

            var old = new { e.RegularizationTypeId, e.RegularizationTypeName, e.RequiresManagerApproval, e.IsActive };
            e.RegularizationTypeName = dto.RegularizationTypeName;
            e.RequiresManagerApproval = dto.RequiresApproval;
            e.IsActive = dto.IsActive;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("RegularizationTypeMaster", e.RegularizationTypeId.ToString(), old, e, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new RegTypeOutDto(e.RegularizationTypeId, e.RegularizationTypeCode, e.RegularizationTypeName, e.RequiresManagerApproval, e.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"RegTypeRepository.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.RegularizationTypeMasters.FirstOrDefaultAsync(x => x.RegularizationTypeId == id, ct),
                "RegularizationType not found.");

            var old = new { e.RegularizationTypeId, e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("RegularizationTypeMaster", e.RegularizationTypeId.ToString(), old, new { e.RegularizationTypeId, e.IsActive }, $"[ACTIVATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Warn($"RegTypeRepository.SoftDeleteAsync | Id={id} User={editedBy}");

            var e = Guard.EnsureFound(
                await _db.RegularizationTypeMasters.FirstOrDefaultAsync(x => x.RegularizationTypeId == id, ct),
                "RegularizationType not found.");

            if (!e.IsActive) return;

            var old = new { e.RegularizationTypeId, e.IsActive };
            e.IsActive = false;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("RegularizationTypeMaster", e.RegularizationTypeId.ToString(), old, new { e.RegularizationTypeId, e.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
