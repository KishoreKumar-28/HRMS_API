using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Application.Services.Masters
{
    /// <inheritdoc />
    public class EmployeeGradeService : IEmployeeGradeService
    {
        private readonly IEmployeeGradeRepository _repository;
        private readonly ICompanyService _companyService;
        private readonly IEmployeeBandService _employeeBandService;
        private readonly CurrentUserAccessor _user;

        public EmployeeGradeService(IEmployeeGradeRepository repository, ICompanyService companyService, IEmployeeBandService employeeBandService, CurrentUserAccessor currentUserAccessor)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
            _employeeBandService = employeeBandService ?? throw new ArgumentNullException(nameof(employeeBandService));
            _user = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        public async Task<EmployeeGradeDto> CreateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            AppLogger.Info($"CreateEmployeeGradeAsync started for GradeName: {employeeGradeDto?.GradeName}");
            try
            {
                ArgumentNullException.ThrowIfNull(employeeGradeDto);
                if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeName))
                    throw new ArgumentException("Employee grade name cannot be empty or whitespace.", nameof(employeeGradeDto));
                if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeCode))
                    throw new ArgumentException("Employee grade code cannot be empty or whitespace.", nameof(employeeGradeDto));

                var userCompanyId = _user.CompanyId();

                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only create employee grades for their own company
                    // If CompanyId is null, it means it's a global employee grade
                    if (!employeeGradeDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot create global employee grade.");
                    // If CompanyId is provided, validate it matches user's company
                    if (employeeGradeDto.CompanyId.HasValue && employeeGradeDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot create employee grade for another company.");

                    // Ensure CompanyId is set to user's company
                    employeeGradeDto.CompanyId = userCompanyId;
                }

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

                // Validate Band exists if BandId is provided
                var bandExists = await _employeeBandService.GetByCompanyIdAsync(company.CompanyId);
                if (employeeGradeDto.BandId.HasValue)
                {
                    var band = bandExists.FirstOrDefault(b => b.BandId == employeeGradeDto.BandId.Value);
                    if (band == null)
                        throw new KeyNotFoundException("The specified employee band does not exist.");
                }

                employeeGradeDto.IsActive = true;
                var created = await _repository.CreateEmployeeGradeAsync(employeeGradeDto);
                AppLogger.Info($"Employee grade created: {created.GradeName} (ID: {created.GradeId})");
                return created;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CreateEmployeeGradeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeGradeAsync(int employeeGradeId, int deletedBy)
        {
            AppLogger.Info($"DeleteEmployeeGradeAsync started for GradeId: {employeeGradeId}");
            try
            {
                if (employeeGradeId <= 0)
                    throw new ArgumentException("Employee grade ID must be provided.", nameof(employeeGradeId));

                // Check If employee grade exists
                var existingGrade = await _repository.GetEmployeeGradeAsync(employeeGradeId) ?? throw new KeyNotFoundException("Employee grade not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only delete employee grades for their own company
                    // If CompanyId is null, it means it's a global employee grade
                    if (!existingGrade.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot delete global employee grade.");
                    // If CompanyId is provided, validate it matches user's company
                    if (existingGrade.CompanyId.HasValue && existingGrade.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot delete employee grade for another company.");
                }

                bool isInUse = await _repository.IsEmployeeGradeInUseAsync(employeeGradeId);
                if (isInUse)
                    throw new InvalidOperationException("Cannot delete employee grade that is currently in use.");

                var result = await _repository.DeleteEmployeeGradeAsync(employeeGradeId, deletedBy);
                AppLogger.Info($"Employee grade deleted: {employeeGradeId}, Success: {result}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in DeleteEmployeeGradeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeGradeDto>> GetAllEmployeeGradesAsync()
        {
            AppLogger.Info($"GetAllEmployeeGradesAsync started");
            try
            {
                var all = await _repository.GetAllEmployeeGradesAsync();
                var result = all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
                AppLogger.Info($"GetAllEmployeeGradesAsync completed. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetAllEmployeeGradesAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<EmployeeGradeDto> GetEmployeeGradeAsync(long? employeeGradeId = null)
        {
            AppLogger.Info($"GetEmployeeGradeAsync started for GradeId: {employeeGradeId}");
            try
            {
                if (!employeeGradeId.HasValue || employeeGradeId <= 0)
                    throw new ArgumentException("Valid employee grade ID must be provided.", nameof(employeeGradeId));
                var grade = await _repository.GetEmployeeGradeAsync(employeeGradeId);
                AppLogger.Info($"GetEmployeeGradeAsync completed for GradeId: {employeeGradeId}");
                return grade;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetEmployeeGradeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<EmployeeGradeDto> UpdateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            AppLogger.Info($"UpdateEmployeeGradeAsync started for GradeId: {employeeGradeDto?.GradeId}");
            try
            {
                ArgumentNullException.ThrowIfNull(employeeGradeDto);
                if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeName))
                    throw new ArgumentException("Employee grade name cannot be empty or whitespace.", nameof(employeeGradeDto));
                if (string.IsNullOrWhiteSpace(employeeGradeDto.GradeCode))
                    throw new ArgumentException("Employee grade code cannot be empty or whitespace.", nameof(employeeGradeDto));

                // Check If employee grade exists
                var existingGrade = await _repository.GetEmployeeGradeAsync((int)employeeGradeDto.GradeId);
                if (existingGrade == null)
                    throw new KeyNotFoundException("Employee grade not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only update employee grades for their own company
                    // If CompanyId is null, it means it's a global employee grade
                    if (!employeeGradeDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot update global employee grade.");
                    // If CompanyId is provided, validate it matches user's company
                    if (employeeGradeDto.CompanyId.HasValue && employeeGradeDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot update employee grade for another company.");

                    // Ensure CompanyId is set to user's company
                    employeeGradeDto.CompanyId = userCompanyId;
                }

                var companyExists = await _companyService.GetCompanies(employeeGradeDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
                var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == employeeGradeDto.CompanyId) ?? null;
                if (company == null)
                    throw new KeyNotFoundException("The specified company does not exist.");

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
                AppLogger.Info($"Employee grade updated: {updated.GradeName} (ID: {updated.GradeId})");
                return updated;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in UpdateEmployeeGradeAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeGradeDto>> GetByCompanyIdAsync(Guid companyId)
        {
            AppLogger.Info($"GetByCompanyIdAsync started for CompanyId: {companyId}");
            try
            {
                var all = await _repository.GetAllEmployeeGradesAsync();
                var result = all.Where(x => x.IsActive && x.CompanyId == companyId).OrderByDescending(x => x.CreatedAt);
                AppLogger.Info($"GetByCompanyIdAsync completed for CompanyId: {companyId}. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetByCompanyIdAsync: {ex.Message}", ex);
                throw;
            }
        }
    }
}
