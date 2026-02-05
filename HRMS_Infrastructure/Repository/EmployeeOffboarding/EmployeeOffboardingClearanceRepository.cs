using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class EmployeeOffboardingClearanceRepository : EmployeeOffboardingRepositoryBase, IEmployeeOffboardingClearanceRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeOffboardingClearanceRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<EmployeeOffboardingClearanceDto> GetByIdAsync(long employeeClearanceId)
        {
            return await _context.EmployeeOffboardingClearances
                .Include(c => c.ClearanceType)
                .Where(c => c.EmployeeClearanceId == employeeClearanceId)
                .Select(c => new EmployeeOffboardingClearanceDto
                {
                    EmployeeClearanceId = c.EmployeeClearanceId,
                    OffboardId = c.OffboardId,
                    ClearanceTypeId = c.ClearanceTypeId,
                    CompanyId = c.ClearanceType.CompanyId,
                    ClearanceTypeName = c.ClearanceType.ClearanceName,
                    Status = c.Status,
                    CompletedAt = c.CompletedAt,
                    CompletedBy = c.CompletedBy,
                    IsActive = c.IsActive,
                    CreatedBy = c.CreatedBy,
                    EditedBy = c.EditedBy,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    AuditId = c.AuditId
                })
                .FirstOrDefaultAsync() ?? new();
        }

        public async Task<IEnumerable<EmployeeOffboardingClearanceDto>> GetAllAsync(long? offboardId)
        {
            var query = _context.EmployeeOffboardingClearances
                .Include(c => c.ClearanceType)
                .AsQueryable();

            if (offboardId.HasValue)
                query = query.Where(c => c.OffboardId == offboardId.Value);

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new EmployeeOffboardingClearanceDto
                {
                    EmployeeClearanceId = c.EmployeeClearanceId,
                    OffboardId = c.OffboardId,
                    ClearanceTypeId = c.ClearanceTypeId,
                    CompanyId = c.ClearanceType.CompanyId,
                    ClearanceTypeName = c.ClearanceType.ClearanceName,
                    Status = c.Status,
                    CompletedAt = c.CompletedAt,
                    CompletedBy = c.CompletedBy,
                    IsActive = c.IsActive,
                    CreatedBy = c.CreatedBy,
                    EditedBy = c.EditedBy,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    AuditId = c.AuditId
                })
                .ToListAsync();
        }

        public async Task<EmployeeOffboardingClearanceDto> CreateAsync(EmployeeOffboardingClearanceDto employeeOffboardingClearanceDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var clearance = new EmployeeOffboardingClearance
                {
                    OffboardId = employeeOffboardingClearanceDto.OffboardId,
                    ClearanceTypeId = employeeOffboardingClearanceDto.ClearanceTypeId,
                    Status = employeeOffboardingClearanceDto.Status,
                    CompletedAt = employeeOffboardingClearanceDto.CompletedAt,
                    CompletedBy = employeeOffboardingClearanceDto.CompletedBy,
                    IsActive = employeeOffboardingClearanceDto.IsActive,
                    CreatedBy = employeeOffboardingClearanceDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboardingClearance))?.GetTableName(),
                    RecordId = clearance.EmployeeClearanceId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeOffboardingClearanceDto, AuditSerializerOptions),
                    AuditInfo = "Created Employee Offboarding Clearance",
                    EditBy = employeeOffboardingClearanceDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeOffboardingClearances.Add(clearance);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                auditLog.RecordId = clearance.EmployeeClearanceId.ToString();
                clearance.AuditId = auditLog.AuditId;

                _context.EmployeeOffboardingClearances.Update(clearance);
                _context.AuditLogs.Update(auditLog);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetByIdAsync(clearance.EmployeeClearanceId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<EmployeeOffboardingClearanceDto> UpdateAsync(EmployeeOffboardingClearanceDto employeeOffboardingClearanceDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var clearance = await _context.EmployeeOffboardingClearances
                    .FirstOrDefaultAsync(c => c.EmployeeClearanceId == employeeOffboardingClearanceDto.EmployeeClearanceId);

                if (clearance == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(clearance, AuditSerializerOptions);
                var newValue = JsonSerializer.Serialize(employeeOffboardingClearanceDto, AuditSerializerOptions);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboardingClearance))?.GetTableName(),
                    RecordId = clearance.EmployeeClearanceId.ToString(),
                    AuditInfo = "Updated Employee Offboarding Clearance",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = employeeOffboardingClearanceDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                clearance.ClearanceTypeId = employeeOffboardingClearanceDto.ClearanceTypeId;
                clearance.Status = employeeOffboardingClearanceDto.Status;
                clearance.CompletedAt = employeeOffboardingClearanceDto.CompletedAt;
                clearance.CompletedBy = employeeOffboardingClearanceDto.CompletedBy;
                clearance.IsActive = employeeOffboardingClearanceDto.IsActive;
                clearance.EditedBy = employeeOffboardingClearanceDto.EditedBy;
                clearance.UpdatedAt = DateTime.UtcNow;

                _context.EmployeeOffboardingClearances.Update(clearance);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                clearance.AuditId = auditLog.AuditId;
                _context.EmployeeOffboardingClearances.Update(clearance);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetByIdAsync(clearance.EmployeeClearanceId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(long employeeClearanceId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var clearance = await _context.EmployeeOffboardingClearances.FindAsync(employeeClearanceId);
                if (clearance == null)
                    return false;

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboardingClearance))?.GetTableName(),
                    RecordId = employeeClearanceId.ToString(),
                    OldValue = JsonSerializer.Serialize(clearance, AuditSerializerOptions),
                    NewValue = null,
                    AuditInfo = "Deleted Employee Offboarding Clearance",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                clearance.IsActive = false;
                clearance.EditedBy = deletedBy;
                clearance.UpdatedAt = DateTime.UtcNow;

				auditLog.NewValue = JsonSerializer.Serialize(clearance, AuditSerializerOptions);

                _context.AuditLogs.Add(auditLog);
                _context.EmployeeOffboardingClearances.Update(clearance);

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
    }
}
