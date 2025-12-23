using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    /// <inheritdoc />
    public class OffboardExitReasonRepository : IOffboardExitReasonRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardExitReasonRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<OffboardExitReasonDto> CreateOffboardExitReasonAsync(OffboardExitReasonDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = new OffboardExitReason
                {
                    ExitReasonName = dto.ExitReasonName.Trim(),
                    ExitTypeId = dto.ExitTypeId,
                    CompanyId = dto.CompanyId,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                _context.OffboardExitReasons.Add(entity);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardExitReason))?.GetTableName(),
                    RecordId = entity.ExitReasonId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(dto),
                    AuditInfo = $"Created Offboard Exit Reason: {dto.ExitReasonName}",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                entity.AuditId = auditLog.AuditId;
                _context.OffboardExitReasons.Update(entity);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetOffboardExitReasonAsync(entity.ExitReasonId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteOffboardExitReasonAsync(int exitReasonId, int deletedBy)
        {
            if (exitReasonId <= 0) throw new ArgumentException("Valid exit reason ID must be provided", nameof(exitReasonId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.OffboardExitReasons.FindAsync(exitReasonId);
                if (entity == null) return false;
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.EditedBy = deletedBy;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardExitReason))?.GetTableName(),
                    RecordId = entity.ExitReasonId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = $"Deleted Offboard Exit Reason: {entity.ExitReasonName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.OffboardExitReasons.Update(entity);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<OffboardExitReasonDto>> GetAllOffboardExitReasonsAsync()
        {
            return await _context.OffboardExitReasons
                .Include(r => r.ExitType)
                .Select(e => new OffboardExitReasonDto
                {
                    ExitReasonId = e.ExitReasonId,
                    ExitReasonName = e.ExitReasonName,
                    ExitTypeId = e.ExitTypeId,
                    CompanyId = e.CompanyId,
                    IsActive = e.IsActive,
                    CreatedBy = e.CreatedBy,
                    EditedBy = e.EditedBy,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt,
                    AuditId = e.AuditId
                })
                .ToListAsync();
        }

        public async Task<OffboardExitReasonDto> GetOffboardExitReasonAsync(int exitReasonId)
        {
            if (exitReasonId <= 0)
                throw new ArgumentException("Valid exit reason ID must be provided.", nameof(exitReasonId));
            var e = await _context.OffboardExitReasons
                .Include(r => r.ExitType)
                .Where(x => x.ExitReasonId == exitReasonId)
                .Select(x => new OffboardExitReasonDto
                {
                    ExitReasonId = x.ExitReasonId,
                    ExitReasonName = x.ExitReasonName,
                    ExitTypeId = x.ExitTypeId,
                    CompanyId = x.CompanyId,
                    IsActive = x.IsActive,
                    CreatedBy = x.CreatedBy,
                    EditedBy = x.EditedBy,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    AuditId = x.AuditId
                })
                .FirstOrDefaultAsync();
            if (e == null) throw new KeyNotFoundException($"Offboard exit reason with ID {exitReasonId} not found.");

            return e;
        }

        public async Task<OffboardExitReasonDto> UpdateOffboardExitReasonAsync(OffboardExitReasonDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.ExitReasonId <= 0) throw new ArgumentException("Valid exit reason ID must be provided", nameof(dto.ExitReasonId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.OffboardExitReasons.FindAsync(dto.ExitReasonId);
                if (entity == null) throw new KeyNotFoundException($"Offboard exit reason with ID {dto.ExitReasonId} not found.");
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.ExitReasonName = dto.ExitReasonName.Trim();
                entity.ExitTypeId = dto.ExitTypeId;
                entity.IsActive = dto.IsActive;
                entity.EditedBy = dto.EditedBy;
                entity.UpdatedAt = DateTime.UtcNow;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardExitReason))?.GetTableName(),
                    RecordId = entity.ExitReasonId.ToString(),
                    AuditInfo = $"Updated Offboard Exit Reason: {entity.ExitReasonName}",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.OffboardExitReasons.Update(entity);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.OffboardExitReasons.Update(entity);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetOffboardExitReasonAsync(entity.ExitReasonId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> IsOffboardExitReasonInUseAsync(int exitReasonId, CancellationToken ct = default)
        {
            // Check if any EmployeeOffboard uses this exit reason
            var isInUse = await _context.EmployeeOffboards.AnyAsync(
                eo => eo.ExitReasonId == exitReasonId && eo.IsActive, ct);
            return isInUse;
        }

        public async Task<IEnumerable<OffboardExitReasonDto>> GetByExitTypeIdAsync(int exitTypeId)
        {
            return await _context.OffboardExitReasons
                .Include(r => r.ExitType)
                .Where(x => x.ExitTypeId == exitTypeId)
                .Select(e => new OffboardExitReasonDto
                {
                    ExitReasonId = e.ExitReasonId,
                    ExitReasonName = e.ExitReasonName,
                    ExitTypeId = e.ExitTypeId,
                    CompanyId = e.CompanyId,
                    IsActive = e.IsActive,
                    CreatedBy = e.CreatedBy,
                    EditedBy = e.EditedBy,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt,
                    AuditId = e.AuditId
                })
                .ToListAsync();
        }
    }
}
