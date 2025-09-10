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
            using var transaction = await _context.Database.BeginTransactionAsync();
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

                var reason = new Reason
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeType))?.GetTableName(),
                    RecordId = empType.EmpTypeId,
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeTypeDto),
                    ReasonText = $"Created Employee Type: {employeeTypeDto.EmpTypeName}",
                    EditBy = employeeTypeDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeTypes.Add(empType);
                _context.Reasons.Add(reason);

                await _context.SaveChangesAsync();

                // Now that EmpTypeId is generated, update RecordId
                reason.RecordId = empType.EmpTypeId;
                empType.ReasonId = reason.ReasonId;

                _context.EmployeeTypes.Update(empType);
                _context.Reasons.Update(reason);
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

        public async Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null)
        {
            throw new NotImplementedException();
        }

        public async Task<EmployeeType> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            throw new NotImplementedException();
        }
    }
}
