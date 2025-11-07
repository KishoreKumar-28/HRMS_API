using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Application.Services.Masters
{
    /// <inheritdoc />
    public class EmployeeGradeService : IEmployeeGradeService
    {
        private readonly IEmployeeGradeRepository _repository;

        public EmployeeGradeService(IEmployeeGradeRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<EmployeeGradeDto> CreateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            ArgumentNullException.ThrowIfNull(employeeGradeDto);
            if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeName))
                throw new ArgumentException("Employee grade name cannot be empty or whitespace.", nameof(employeeGradeDto));
            if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeCode))
                throw new ArgumentException("Employee grade code cannot be empty or whitespace.", nameof(employeeGradeDto));
            // Grade Code cannot be more than 10 characters
            if (employeeGradeDto.GradeCode.Length > 10)
                throw new ArgumentException("Employee grade code cannot be more than 10 characters.", nameof(employeeGradeDto));

            var existing = await _repository.GetAllEmployeeGradesAsync();
            bool isNameDuplicate = existing.Any(x => x.GradeName.Equals(employeeGradeDto.GradeName, StringComparison.OrdinalIgnoreCase));
            bool isCodeDuplicate = existing.Any(x => x.GradeCode.Equals(employeeGradeDto.GradeCode, StringComparison.OrdinalIgnoreCase));
            if (isNameDuplicate)
                throw new ArgumentException("Employee grade name already exists.");
            if (isCodeDuplicate)
                throw new ArgumentException("Employee grade code already exists.");

            employeeGradeDto.IsActive = true;
            var created = await _repository.CreateEmployeeGradeAsync(employeeGradeDto);
            return created;
        }

        public async Task<bool> DeleteEmployeeGradeAsync(int employeeGradeId, int deletedBy)
        {
            if (employeeGradeId <= 0)
                throw new ArgumentException("Employee grade ID must be provided.", nameof(employeeGradeId));
            bool isInUse = await _repository.IsEmployeeGradeInUseAsync(employeeGradeId);
            if (isInUse)
                throw new InvalidOperationException("Cannot delete employee grade that is currently in use.");
            return await _repository.DeleteEmployeeGradeAsync(employeeGradeId, deletedBy);
        }

        public async Task<IEnumerable<EmployeeGradeDto>> GetAllEmployeeGradesAsync()
        {
            var all = await _repository.GetAllEmployeeGradesAsync();
            return all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
        }

        public async Task<EmployeeGradeDto> GetEmployeeGradeAsync(int? employeeGradeId = null)
        {
            if (!employeeGradeId.HasValue || employeeGradeId <= 0)
                throw new ArgumentException("Valid employee grade ID must be provided.", nameof(employeeGradeId));
            return await _repository.GetEmployeeGradeAsync(employeeGradeId);
        }

        public async Task<EmployeeGradeDto> UpdateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            ArgumentNullException.ThrowIfNull(employeeGradeDto);
            if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeName))
                throw new ArgumentException("Employee grade name cannot be empty or whitespace.", nameof(employeeGradeDto));
            if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeCode))
                throw new ArgumentException("Employee grade code cannot be empty or whitespace.", nameof(employeeGradeDto));
            
            if (employeeGradeDto.GradeCode.Length > 10)
                throw new ArgumentException("Employee grade code cannot be more than 10 characters.", nameof(employeeGradeDto));

            var existingGrade = await _repository.GetEmployeeGradeAsync((int)employeeGradeDto.GradeId);
            if (existingGrade == null)
                throw new ArgumentException($"Employee grade with ID {employeeGradeDto.GradeId} not found.");

            var allGrades = await _repository.GetAllEmployeeGradesAsync();
            bool isNameDuplicate = !string.Equals(existingGrade.GradeName, employeeGradeDto.GradeName, StringComparison.OrdinalIgnoreCase) &&
                allGrades.Any(x => x.GradeId != employeeGradeDto.GradeId && x.GradeName.Equals(employeeGradeDto.GradeName, StringComparison.OrdinalIgnoreCase));
            bool isCodeDuplicate = !string.Equals(existingGrade.GradeCode, employeeGradeDto.GradeCode, StringComparison.OrdinalIgnoreCase) &&
                allGrades.Any(x => x.GradeId != employeeGradeDto.GradeId && x.GradeCode.Equals(employeeGradeDto.GradeCode, StringComparison.OrdinalIgnoreCase));
            if (isNameDuplicate)
                throw new ArgumentException("Employee grade name already exists.");
            if (isCodeDuplicate)
                throw new ArgumentException("Employee grade code already exists.");

            var updated = await _repository.UpdateEmployeeGradeAsync(employeeGradeDto);
            return updated;
        }

        public async Task<IEnumerable<EmployeeGradeDto>> GetByCompanyIdAsync(Guid companyId)
        {
            var all = await _repository.GetAllEmployeeGradesAsync();
            return all.Where(x => x.IsActive && x.CompanyId == companyId).OrderByDescending(x => x.CreatedAt);
        }
    }
}
