using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.Masters
{
    public class EmployeeTypeRepository : IEmployeeTypeRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeTypeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeType> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var empType = new EmployeeType
                {
                    EmpTypeName = employeeTypeDto.EmpTypeName?.Trim()
                          ?? throw new ArgumentException("Employee type name is required"),

                    IsActive = employeeTypeDto.IsActive,
                    CreatedBy = employeeTypeDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeType))?.GetTableName(),
                    RecordId = empType.EmpTypeId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeTypeDto),
                    AuditInfo = $"Created Employee Type: {employeeTypeDto.EmpTypeName}",
                    EditBy = employeeTypeDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeTypes.Add(empType);
                _context.AuditLogs.Add(reason);

                await _context.SaveChangesAsync();

                // Now that EmpTypeId is generated, update RecordId
                reason.RecordId = empType.EmpTypeId.ToString();
                empType.AuditId = reason.AuditId;

                _context.EmployeeTypes.Update(empType);
                _context.AuditLogs.Update(reason);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return empType;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var empType = await _context.EmployeeTypes.FindAsync((short)employeeTypeId);
                if (empType == null)
                    return false;

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeType))?.GetTableName(),
                    RecordId = employeeTypeId.ToString(),
                    OldValue = JsonSerializer.Serialize(empType),
                    NewValue = null,
                    AuditInfo = $"Deleted Employee Type: {empType.EmpTypeName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                empType.IsActive = false;
                empType.UpdatedAt = DateTime.UtcNow;
                empType.EditedBy = deletedBy;

                // Update Audit Log with new value
                auditLog.NewValue = JsonSerializer.Serialize(empType);

                _context.AuditLogs.Add(auditLog);
                _context.EmployeeTypes.Update(empType);

                await _context.SaveChangesAsync();

                // Update Audit Log with the generated AuditId
                empType.AuditId = auditLog.AuditId;
                _context.EmployeeTypes.Update(empType);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync()
        {
            return await _context.EmployeeTypes
                      .Select(lt => new EmployeeTypeDto
                      {
                          EmpTypeId = lt.EmpTypeId,
                          EmpTypeName = lt.EmpTypeName,
                          IsActive = lt.IsActive,
                          CreatedBy = lt.CreatedBy,
                          EditedBy = lt.EditedBy,
                          CreatedAt = lt.CreatedAt,
                          UpdatedAt = lt.UpdatedAt,
                          AuditId = lt.AuditId
                      })
                      .ToListAsync();
        }

        public async Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null)
        {
            return await _context.EmployeeTypes
                                   .Where(lt => !employeeTypeId.HasValue || lt.EmpTypeId == employeeTypeId.Value)
                                   .Select(lt => new EmployeeTypeDto
                                   {
                                       EmpTypeId = lt.EmpTypeId,
                                       EmpTypeName = lt.EmpTypeName,
                                       IsActive = lt.IsActive,
                                       CreatedBy = lt.CreatedBy,
                                       EditedBy = lt.EditedBy,
                                       CreatedAt = lt.CreatedAt,
                                       UpdatedAt = lt.UpdatedAt,
                                       AuditId = lt.AuditId
                                   })
                                   .FirstOrDefaultAsync() ?? new();
        }

        public async Task<EmployeeType> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var empType = await _context.EmployeeTypes.FindAsync(employeeTypeDto.EmpTypeId);
                if (empType == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(empType);
                var newValue = JsonSerializer.Serialize(employeeTypeDto);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeType))?.GetTableName(),
                    RecordId = empType.EmpTypeId.ToString(),
                    AuditInfo = $"Updated Employee Type",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = employeeTypeDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                empType.EmpTypeName = employeeTypeDto.EmpTypeName.Trim();
                empType.IsActive = employeeTypeDto.IsActive;
                empType.EditedBy = employeeTypeDto.EditedBy;
                empType.UpdatedAt = DateTime.UtcNow;

                _context.EmployeeTypes.Update(empType);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update Audit Log with the generated AuditId
                empType.AuditId = auditLog.AuditId;
                _context.EmployeeTypes.Update(empType);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return empType;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }
    }
}
