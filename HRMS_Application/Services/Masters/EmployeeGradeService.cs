using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Application.Services.Masters
{
    /// <inheritdoc />
    public class EmployeeGradeService : IEmployeeGradeService
    {
        private readonly IEmployeeGradeRepository _repository;
        private readonly ICompanyService _companyService;

        public EmployeeGradeService(IEmployeeGradeRepository repository, ICompanyService companyService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
        }

        public async Task<EmployeeGradeDto> CreateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            ArgumentNullException.ThrowIfNull(employeeGradeDto);
            if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeName))
                throw new ArgumentException("Employee grade name cannot be empty or whitespace.", nameof(employeeGradeDto));
            if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeCode))
                throw new ArgumentException("Employee grade code cannot be empty or whitespace.", nameof(employeeGradeDto));

            // Validation: Validate Company exists in the system
            var companyExists = await _companyService.GetCompanies(employeeGradeDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
            var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == employeeGradeDto.CompanyId) ?? null;
            if (company == null)
                throw new KeyNotFoundException("The specified company does not exist.");

            var allGradesCompany = await GetByCompanyIdAsync(company.CompanyId);
            bool isNameDuplicate = allGradesCompany.Any(x => x.GradeName.Equals(employeeGradeDto.GradeName, StringComparison.OrdinalIgnoreCase));
            bool isCodeDuplicate = allGradesCompany.Any(x => x.GradeCode.Equals(employeeGradeDto.GradeCode, StringComparison.OrdinalIgnoreCase));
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
            
            // Validation: Validate Company exists in the system
            var companyExists = await _companyService.GetCompanies(employeeGradeDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
            var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == employeeGradeDto.CompanyId) ?? null;
            if (company == null)
                throw new KeyNotFoundException("The specified company does not exist.");

            var existingGrade = await _repository.GetEmployeeGradeAsync((int)employeeGradeDto.GradeId);
            if (existingGrade == null)
                throw new ArgumentException($"Employee grade not found.");

            var allGradesCompany = await GetByCompanyIdAsync(company.CompanyId);
            bool isNameDuplicate = !string.Equals(existingGrade.GradeName, employeeGradeDto.GradeName, StringComparison.OrdinalIgnoreCase) &&
                allGradesCompany.Any(x => x.GradeId != employeeGradeDto.GradeId && x.GradeName.Equals(employeeGradeDto.GradeName, StringComparison.OrdinalIgnoreCase));
            bool isCodeDuplicate = !string.Equals(existingGrade.GradeCode, employeeGradeDto.GradeCode, StringComparison.OrdinalIgnoreCase) &&
                allGradesCompany.Any(x => x.GradeId != employeeGradeDto.GradeId && x.GradeCode.Equals(employeeGradeDto.GradeCode, StringComparison.OrdinalIgnoreCase));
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
