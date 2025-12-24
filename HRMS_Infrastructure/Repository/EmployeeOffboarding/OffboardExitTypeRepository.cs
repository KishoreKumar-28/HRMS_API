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
    public class OffboardExitTypeRepository : IOffboardExitTypeRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardExitTypeRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<OffboardExitTypeDto> CreateOffboardExitTypeAsync(OffboardExitTypeDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = new OffboardExitType
                {
                    ExitTypeName = dto.ExitTypeName.Trim(),
                    ShortCode = dto.ShortCode.Trim(),
                    CompanyId = dto.CompanyId,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                _context.OffboardExitTypes.Add(entity);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardExitType))?.GetTableName(),
                    RecordId = entity.ExitTypeId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(dto),
                    AuditInfo = $"Created Offboard Exit Type: {dto.ExitTypeName}",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                entity.AuditId = auditLog.AuditId;
                _context.OffboardExitTypes.Update(entity);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetOffboardExitTypeAsync(entity.ExitTypeId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteOffboardExitTypeAsync(int exitTypeId, int deletedBy)
        {
            if (exitTypeId <= 0) throw new ArgumentException("Valid exit type ID must be provided", nameof(exitTypeId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.OffboardExitTypes.FindAsync(exitTypeId);
                if (entity == null) return false;
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.EditedBy = deletedBy;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardExitType))?.GetTableName(),
                    RecordId = entity.ExitTypeId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = $"Deleted Offboard Exit Type: {entity.ExitTypeName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.OffboardExitTypes.Update(entity);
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

        public async Task<IEnumerable<OffboardExitTypeDto>> GetAllOffboardExitTypesAsync()
        {
            return await _context.OffboardExitTypes
                .Select(e => new OffboardExitTypeDto
                {
                    ExitTypeId = e.ExitTypeId,
                    ExitTypeName = e.ExitTypeName,
                    ShortCode = e.ShortCode,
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

        public async Task<OffboardExitTypeDto> GetOffboardExitTypeAsync(int exitTypeId)
        {
            if (exitTypeId <= 0)
                throw new ArgumentException("Valid exit type ID must be provided.", nameof(exitTypeId));
            var e = await _context.OffboardExitTypes
                .Where(x => x.ExitTypeId == exitTypeId)
                .Select(x => new OffboardExitTypeDto
                {
                    ExitTypeId = x.ExitTypeId,
                    ExitTypeName = x.ExitTypeName,
                    ShortCode = x.ShortCode,
                    CompanyId = x.CompanyId,
                    IsActive = x.IsActive,
                    CreatedBy = x.CreatedBy,
                    EditedBy = x.EditedBy,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    AuditId = x.AuditId
                })
                .FirstOrDefaultAsync();
            if (e == null) throw new KeyNotFoundException($"Offboard exit type with ID {exitTypeId} not found.");

            return e;
        }

        public async Task<OffboardExitTypeDto> UpdateOffboardExitTypeAsync(OffboardExitTypeDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.ExitTypeId <= 0) throw new ArgumentException("Valid exit type ID must be provided", nameof(dto.ExitTypeId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.OffboardExitTypes.FindAsync(dto.ExitTypeId);
                if (entity == null) throw new KeyNotFoundException($"Offboard exit type with ID {dto.ExitTypeId} not found.");
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.ExitTypeName = dto.ExitTypeName.Trim();
                entity.ShortCode = dto.ShortCode.Trim();
                entity.IsActive = dto.IsActive;
                entity.EditedBy = dto.EditedBy;
                entity.UpdatedAt = DateTime.UtcNow;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardExitType))?.GetTableName(),
                    RecordId = entity.ExitTypeId.ToString(),
                    AuditInfo = $"Updated Offboard Exit Type: {entity.ExitTypeName}",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.OffboardExitTypes.Update(entity);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.OffboardExitTypes.Update(entity);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetOffboardExitTypeAsync(entity.ExitTypeId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> IsOffboardExitTypeInUseAsync(int exitTypeId, CancellationToken ct = default)
        {
            // Check if any EmployeeOffboard uses this exit type
            var isInUse = await _context.EmployeeOffboards.AnyAsync(
                eo => eo.ExitTypeId == exitTypeId && eo.IsActive, ct);
            return isInUse;
        }

        public async Task<IEnumerable<OffboardExitTypeWithReasonsDto>> GetExitTypesWithReasonsAsync(Guid? companyId = null)
        {
            var query = _context.OffboardExitTypes
                .Include(et => et.OffboardExitReasons)
                .Where(et => et.IsActive);

            if (companyId.HasValue)
            {
                query = query.Where(et => et.CompanyId == companyId.Value);
            }

            var exitTypes = await query
                .OrderBy(et => et.ExitTypeName)
                .Select(et => new OffboardExitTypeWithReasonsDto
                {
                    ExitTypeId = et.ExitTypeId,
                    ExitTypeName = et.ExitTypeName,
                    ShortCode = et.ShortCode,
                    Reasons = et.OffboardExitReasons
                        .Where(r => r.IsActive)
                        .OrderBy(r => r.ExitReasonName)
                        .Select(r => new ExitReasonSummaryDto
                        {
                            ExitReasonId = r.ExitReasonId,
                            ExitReasonName = r.ExitReasonName
                        })
                        .ToList()
                })
                .ToListAsync();

            return exitTypes;
        }
    }
}
