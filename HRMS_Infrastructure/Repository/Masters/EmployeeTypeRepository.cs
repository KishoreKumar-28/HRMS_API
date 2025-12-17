using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.Masters
{
    /// <summary>
    /// Repository implementation for employee type data access operations.
    /// </summary>
    public class EmployeeTypeRepository : IEmployeeTypeRepository
    {
        private readonly HRMSDbContext _context;

        /// <summary>
        /// Initializes a new instance of the EmployeeTypeRepository class.
        /// </summary>
        /// <param name="context">Database context for employee type data operations.</param>
        public EmployeeTypeRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <inheritdoc />
        public async Task<EmployeeTypeDto> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            if (employeeTypeDto == null)
                throw new ArgumentNullException(nameof(employeeTypeDto));

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var empType = new EmployeeType
                {
                    EmpTypeName = !string.IsNullOrWhiteSpace(employeeTypeDto.EmpTypeName)
                        ? employeeTypeDto.EmpTypeName.Trim()
                        : throw new ArgumentException("Employee type name is required"),
                    CompanyId = employeeTypeDto.CompanyId,
                    IsActive = employeeTypeDto.IsActive,
                    CreatedBy = employeeTypeDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                _context.EmployeeTypes.Add(empType);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeType))?.GetTableName(),
                    RecordId = empType.EmpTypeId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeTypeDto),
                    AuditInfo = $"Created Employee Type: {employeeTypeDto.EmpTypeName}",
                    EditBy = employeeTypeDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                // Update Audit Log with the generated AuditId
                empType.AuditId = auditLog.AuditId;
                _context.EmployeeTypes.Update(empType);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdEntity = await GetEmployeeTypeAsync(empType.EmpTypeId);
                return createdEntity;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw new InvalidOperationException($"Failed to create employee type: {ex.Message}", ex);
            }
        }

        /// <inheritdoc />
        public async Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy)
        {
            if (employeeTypeId <= 0)
                throw new ArgumentException("Valid employee type ID must be provided", nameof(employeeTypeId));

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var empType = await _context.EmployeeTypes.FindAsync(employeeTypeId);
                if (empType == null)
                    return false;

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                var oldValue = JsonSerializer.Serialize(empType, options);

                // Soft delete
                empType.IsActive = false;
                empType.UpdatedAt = DateTime.UtcNow;
                empType.EditedBy = deletedBy;

                var newValue = JsonSerializer.Serialize(empType, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeType))?.GetTableName(),
                    RecordId = employeeTypeId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = $"Deleted Employee Type: {empType.EmpTypeName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                // Update Audit Log with the generated AuditId
                empType.AuditId = auditLog.AuditId;
                _context.EmployeeTypes.Update(empType);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw new InvalidOperationException($"Failed to delete employee type: {ex.Message}", ex);
            }
        }

        /// <inheritdoc />
        public async Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync()
        {
            return await _context.EmployeeTypes
                      .Select(et => new EmployeeTypeDto
                      {
                          EmpTypeId = et.EmpTypeId,
                          EmpTypeName = et.EmpTypeName,
                          CompanyId = et.CompanyId,
                          IsActive = et.IsActive,
                          CreatedBy = et.CreatedBy,
                          EditedBy = et.EditedBy,
                          CreatedAt = et.CreatedAt,
                          UpdatedAt = et.UpdatedAt,
                          AuditId = et.AuditId
                      })
                      .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null)
        {
            if (!employeeTypeId.HasValue || employeeTypeId <= 0)
                throw new ArgumentException("Valid employee type ID must be provided", nameof(employeeTypeId));

            return await _context.EmployeeTypes
                                   .Where(et => et.EmpTypeId == employeeTypeId.Value)
                                   .Select(et => new EmployeeTypeDto
                                   {
                                       EmpTypeId = et.EmpTypeId,
                                       EmpTypeName = et.EmpTypeName,
                                       CompanyId = et.CompanyId,
                                       IsActive = et.IsActive,
                                       CreatedBy = et.CreatedBy,
                                       EditedBy = et.EditedBy,
                                       CreatedAt = et.CreatedAt,
                                       UpdatedAt = et.UpdatedAt,
                                       AuditId = et.AuditId
                                   })
                                   .FirstOrDefaultAsync() ?? throw new KeyNotFoundException($"Employee type with ID {employeeTypeId} not found.");
        }

        /// <inheritdoc />
        public async Task<EmployeeTypeDto> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            if (employeeTypeDto == null)
                throw new ArgumentNullException(nameof(employeeTypeDto));

            if (employeeTypeDto.EmpTypeId <= 0)
                throw new ArgumentException("Valid employee type ID must be provided", nameof(employeeTypeDto));

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var empType = await _context.EmployeeTypes.FindAsync(employeeTypeDto.EmpTypeId);
                if (empType == null)
                    throw new KeyNotFoundException($"Employee type with ID {employeeTypeDto.EmpTypeId} not found.");

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(empType, options);

                // Apply updates
                empType.EmpTypeName = !string.IsNullOrWhiteSpace(employeeTypeDto.EmpTypeName)
                    ? employeeTypeDto.EmpTypeName.Trim()
                    : throw new ArgumentException("Employee type name is required");

                empType.CompanyId = employeeTypeDto.CompanyId;
                empType.IsActive = employeeTypeDto.IsActive;
                empType.EditedBy = employeeTypeDto.EditedBy;
                empType.UpdatedAt = DateTime.UtcNow;

                var newValue = JsonSerializer.Serialize(empType);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeType))?.GetTableName(),
                    RecordId = empType.EmpTypeId.ToString(),
                    AuditInfo = $"Updated Employee Type: {empType.EmpTypeName}",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = employeeTypeDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeTypes.Update(empType);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update Audit Log with the generated AuditId
                empType.AuditId = auditLog.AuditId;
                _context.EmployeeTypes.Update(empType);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedEntity = await GetEmployeeTypeAsync(empType.EmpTypeId);

                return updatedEntity;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw new InvalidOperationException($"Failed to update employee type: {ex.Message}", ex);
            }
        }

        public async Task<bool> IsEmployeeTypeInUseAsync(int employeeTypeId, CancellationToken ct = default)
        {
            return await _context.EmployeePrefixMasters
               .AnyAsync(a => a.EmpTypeId == employeeTypeId && a.IsActive == true, ct);
          
        }

        public Task<bool> IsEmployeeTypeInUseByLeavePoliciesAsync(int employeeTypeId, CancellationToken ct = default)
        {
            /// Check if any leave policies are associated with the given employee type ID
            return _context.LeavePolicies
               .AnyAsync(a => a.EmpTypeId == employeeTypeId && a.IsActive == true, ct);
        }
    }
}
