using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.Masters
{
    public class EmployeeTypeService : IEmployeeTypeService
    {
        private readonly IEmployeeTypeRepository _repository;
        private readonly HRMSDbContext _context;

        public EmployeeTypeService(IEmployeeTypeRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<EmployeeTypeDto> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            var existing = await _repository.GetAllEmployeeTypesAsync();
            if (existing.Any(x => x.EmpTypeName.Equals(employeeTypeDto.EmpTypeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Employee type name already exists.");

            employeeTypeDto.IsActive = true;

            var createdEntity = await _repository.CreateEmployeeTypeAsync(employeeTypeDto);

            return new EmployeeTypeDto
            {
                EmpTypeId = createdEntity.EmpTypeId,
                EmpTypeName = createdEntity.EmpTypeName,
                IsActive = createdEntity.IsActive,
                CreatedBy = createdEntity.CreatedBy,
                EditedBy = createdEntity.EditedBy,
                CreatedAt = createdEntity.CreatedAt,
                UpdatedAt = createdEntity.UpdatedAt,
                AuditId = createdEntity.AuditId
            };
        }

        public async Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy)
        {
            // TODO: Allow delete only if employee type is not in use
            return await _repository.DeleteEmployeeTypeAsync(employeeTypeId, deletedBy);
        }

        public async Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync()
        {
            var all = await _repository.GetAllEmployeeTypesAsync();
            return all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
        }

        public async Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null)
        {
            var empType = await _repository.GetEmployeeTypeAsync(employeeTypeId);
            return empType;
        }

        public async Task<EmployeeTypeDto> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            var existing = await _context.EmployeeTypes
                                .AnyAsync(et => et.EmpTypeName.ToLower() == employeeTypeDto.EmpTypeName.ToLower()
                   && et.EmpTypeId != employeeTypeDto.EmpTypeId);

            if (existing)
                throw new InvalidOperationException("Employee type name already exists.");


            var updatedEntity = await _repository.UpdateEmployeeTypeAsync(employeeTypeDto);

            return new EmployeeTypeDto
            {
                EmpTypeId = updatedEntity.EmpTypeId,
                EmpTypeName = updatedEntity.EmpTypeName,
                IsActive = updatedEntity.IsActive,
                CreatedBy = updatedEntity.CreatedBy,
                EditedBy = updatedEntity.EditedBy,
                CreatedAt = updatedEntity.CreatedAt,
                UpdatedAt = updatedEntity.UpdatedAt,
                AuditId = updatedEntity.AuditId
            };
        }
    }
}
