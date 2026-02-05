using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public sealed class EmployeeOffboardingChecklistRepository : EmployeeOffboardingRepositoryBase, IEmployeeOffboardingChecklistRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeOffboardingChecklistRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<EmployeeOffboardingChecklistDto> GetByIdAsync(long checklistId)
        {
            return await _context.EmployeeOffboardingChecklists
                .Where(c => c.ChecklistId == checklistId)
                .Select(c => new EmployeeOffboardingChecklistDto
                {
                    ChecklistId = c.ChecklistId,
                    EmployeeClearanceId = c.EmployeeClearanceId,
                    ItemLabel = c.ItemLabel,
                    IsChecked = c.IsChecked,
                    UpdatedBy = c.UpdatedBy,
                    UpdatedAt = c.UpdatedAt,
                    IsActive = c.IsActive
                })
                .FirstOrDefaultAsync() ?? new();
        }

        public async Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetAllAsync(long? employeeClearanceId)
        {
            var query = _context.EmployeeOffboardingChecklists.AsQueryable();

            if (employeeClearanceId.HasValue)
                query = query.Where(c => c.EmployeeClearanceId == employeeClearanceId.Value);

            return await query
                .OrderByDescending(c => c.ChecklistId)
                .Select(c => new EmployeeOffboardingChecklistDto
                {
                    ChecklistId = c.ChecklistId,
                    EmployeeClearanceId = c.EmployeeClearanceId,
                    ItemLabel = c.ItemLabel,
                    IsChecked = c.IsChecked,
                    UpdatedBy = c.UpdatedBy,
                    UpdatedAt = c.UpdatedAt,
                    IsActive = c.IsActive
                })
                .ToListAsync();
        }

        public async Task<EmployeeOffboardingChecklistDto> CreateAsync(EmployeeOffboardingChecklistDto employeeOffboardingChecklistDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var checklist = new EmployeeOffboardingChecklist
                {
                    EmployeeClearanceId = employeeOffboardingChecklistDto.EmployeeClearanceId,
                    ItemLabel = employeeOffboardingChecklistDto.ItemLabel,
                    IsChecked = employeeOffboardingChecklistDto.IsChecked,
                    UpdatedBy = employeeOffboardingChecklistDto.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = employeeOffboardingChecklistDto.IsActive,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboardingChecklist))?.GetTableName(),
                    RecordId = checklist.ChecklistId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeOffboardingChecklistDto, AuditSerializerOptions),
                    AuditInfo = "Created Employee Offboarding Checklist",
                    EditBy = employeeOffboardingChecklistDto.UpdatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeOffboardingChecklists.Add(checklist);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                auditLog.RecordId = checklist.ChecklistId.ToString();

                _context.EmployeeOffboardingChecklists.Update(checklist);
                _context.AuditLogs.Update(auditLog);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetByIdAsync(checklist.ChecklistId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<EmployeeOffboardingChecklistDto> UpdateAsync(EmployeeOffboardingChecklistDto employeeOffboardingChecklistDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var checklist = await _context.EmployeeOffboardingChecklists
                    .FirstOrDefaultAsync(c => c.ChecklistId == employeeOffboardingChecklistDto.ChecklistId);

                if (checklist == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(checklist, AuditSerializerOptions);
                var newValue = JsonSerializer.Serialize(employeeOffboardingChecklistDto, AuditSerializerOptions);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboardingChecklist))?.GetTableName(),
                    RecordId = checklist.ChecklistId.ToString(),
                    AuditInfo = "Updated Employee Offboarding Checklist",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = employeeOffboardingChecklistDto.UpdatedBy,
                    EditedAt = DateTime.UtcNow
                };

                checklist.ItemLabel = employeeOffboardingChecklistDto.ItemLabel;
                checklist.IsChecked = employeeOffboardingChecklistDto.IsChecked;
                checklist.UpdatedBy = employeeOffboardingChecklistDto.UpdatedBy;
                checklist.UpdatedAt = DateTime.UtcNow;
                checklist.IsActive = employeeOffboardingChecklistDto.IsActive;

                _context.EmployeeOffboardingChecklists.Update(checklist);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetByIdAsync(checklist.ChecklistId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(long checklistId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var checklist = await _context.EmployeeOffboardingChecklists.FindAsync(checklistId);
                if (checklist == null)
                    return false;

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboardingChecklist))?.GetTableName(),
                    RecordId = checklistId.ToString(),
                    OldValue = JsonSerializer.Serialize(checklist, AuditSerializerOptions),
                    NewValue = null,
                    AuditInfo = "Deleted Employee Offboarding Checklist",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                checklist.IsActive = false;
                checklist.UpdatedBy = deletedBy;
                checklist.UpdatedAt = DateTime.UtcNow;

				auditLog.NewValue = JsonSerializer.Serialize(checklist, AuditSerializerOptions);

                _context.AuditLogs.Add(auditLog);
                _context.EmployeeOffboardingChecklists.Update(checklist);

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
