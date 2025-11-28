using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.DTOs.Masters;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Masters
{
    /// <inheritdoc />
    public class EmployeeBandRepository : IEmployeeBandRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeBandRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<EmployeeBandDto> CreateEmployeeBandAsync(EmployeeBandDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = new EmployeeBand
                {
                    BandCode = dto.BandCode.Trim(),
                    BandName = dto.BandName.Trim(),
                    Description = dto.Description,
                    MinSalary = dto.MinSalary,
                    MaxSalary = dto.MaxSalary,
                    CompanyId = dto.CompanyId,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                _context.EmployeeBands.Add(entity);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeBand))?.GetTableName(),
                    RecordId = entity.BandId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(dto),
                    AuditInfo = $"Created Employee Band: {dto.BandName}",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                entity.AuditId = auditLog.AuditId;
                _context.EmployeeBands.Update(entity);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return await GetEmployeeBandAsync(entity.BandId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeBandAsync(int bandId, int deletedBy)
        {
            if (bandId <= 0) throw new ArgumentException("Valid band ID must be provided", nameof(bandId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.EmployeeBands.FindAsync((long)bandId);
                if (entity == null) return false;
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.EditedBy = deletedBy;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeBand))?.GetTableName(),
                    RecordId = entity.BandId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = $"Deleted Employee Band: {entity.BandName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.EmployeeBands.Update(entity);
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

        public async Task<IEnumerable<EmployeeBandDto>> GetAllEmployeeBandsAsync()
        {
            return await _context.EmployeeBands
                .Select(b => new EmployeeBandDto
                {
                    BandId = b.BandId,
                    BandCode = b.BandCode,
                    BandName = b.BandName,
                    Description = b.Description,
                    MinSalary = b.MinSalary,
                    MaxSalary = b.MaxSalary,
                    CompanyId = b.CompanyId,
                    IsActive = b.IsActive,
                    CreatedBy = b.CreatedBy,
                    EditedBy = b.EditedBy,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt,
                    AuditId = b.AuditId
                })
                .ToListAsync();
        }

        public async Task<EmployeeBandDto> GetEmployeeBandAsync(long? bandId = null)
        {
            if (!bandId.HasValue || bandId <= 0)
                throw new ArgumentException("Valid band ID must be provided.", nameof(bandId));
            var b = await _context.EmployeeBands
                .Where(x => x.BandId == bandId.Value)
                .Select(x => new EmployeeBandDto
                {
                    BandId = x.BandId,
                    BandCode = x.BandCode,
                    BandName = x.BandName,
                    Description = x.Description,
                    MinSalary = x.MinSalary,
                    MaxSalary = x.MaxSalary,
                    CompanyId = x.CompanyId,
                    IsActive = x.IsActive,
                    CreatedBy = x.CreatedBy,
                    EditedBy = x.EditedBy,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    AuditId = x.AuditId
                })
                .FirstOrDefaultAsync();
            if (b == null) throw new KeyNotFoundException($"Employee band with ID {bandId} not found.");
            return b;
        }

        public async Task<EmployeeBandDto> UpdateEmployeeBandAsync(EmployeeBandDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.BandId <= 0) throw new ArgumentException("Valid band ID must be provided", nameof(dto.BandId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.EmployeeBands.FindAsync(dto.BandId);
                if (entity == null) throw new KeyNotFoundException($"Employee band with ID {dto.BandId} not found.");
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.BandCode = dto.BandCode.Trim();
                entity.BandName = dto.BandName.Trim();
                entity.Description = dto.Description;
                entity.MinSalary = dto.MinSalary;
                entity.MaxSalary = dto.MaxSalary;
                entity.IsActive = dto.IsActive;
                entity.EditedBy = dto.EditedBy;
                entity.UpdatedAt = DateTime.UtcNow;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeBand))?.GetTableName(),
                    RecordId = entity.BandId.ToString(),
                    AuditInfo = $"Updated Employee Band: {entity.BandName}",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };
                _context.EmployeeBands.Update(entity);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.EmployeeBands.Update(entity);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return await GetEmployeeBandAsync(entity.BandId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> IsEmployeeBandInUseAsync(int bandId, CancellationToken ct = default)
        {
            // Checks if any active EmployeeGrade uses this band
            return await _context.EmployeeGrades.AnyAsync(
                g => g.BandId == bandId && g.IsActive, ct);
        }
    }
}
