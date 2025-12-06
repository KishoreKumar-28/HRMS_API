using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Application.Services.Masters
{
    /// <inheritdoc />
    public class EmployeeBandService : IEmployeeBandService
    {
        private readonly IEmployeeBandRepository _repository;
        private readonly ICompanyService _companyService;
        private readonly CurrentUserAccessor _user;

        public EmployeeBandService(IEmployeeBandRepository repository, ICompanyService companyService, CurrentUserAccessor currentUserAccessor)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
            _user = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        public async Task<EmployeeBandDto> CreateEmployeeBandAsync(EmployeeBandDto employeeBandDto)
        {
            AppLogger.Info($"CreateEmployeeBandAsync started for BandName: {employeeBandDto?.BandName}");
            try
            {
                ArgumentNullException.ThrowIfNull(employeeBandDto);
                if (string.IsNullOrWhiteSpace(employeeBandDto.BandName))
                    throw new ArgumentException("Employee band name cannot be empty or whitespace.", nameof(employeeBandDto));
                if (string.IsNullOrWhiteSpace(employeeBandDto.BandCode))
                    throw new ArgumentException("Employee band code cannot be empty or whitespace.", nameof(employeeBandDto));

                var userCompanyId = _user.CompanyId();

                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only create employee bands for their own company
                    // If CompanyId is null, it means it's a global employee band
                    if (!employeeBandDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot create global employee band.");
                    // If CompanyId is provided, validate it matches user's company
                    if (employeeBandDto.CompanyId.HasValue && employeeBandDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot create employee band for another company.");

                    // Ensure CompanyId is set to user's company
                    employeeBandDto.CompanyId = userCompanyId;
                }

                // Validation: Validate Company exists in the system
                var companyExists = await _companyService.GetCompanies(employeeBandDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
                var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == employeeBandDto.CompanyId) ?? null;
                if (company == null)
                    throw new KeyNotFoundException("The specified company does not exist.");

                var allBandsCompany = await GetByCompanyIdAsync(company.CompanyId);
                bool isNameDuplicate = allBandsCompany.Any(x => x.BandName.Equals(employeeBandDto.BandName, StringComparison.OrdinalIgnoreCase));
                bool isCodeDuplicate = allBandsCompany.Any(x => x.BandCode.Equals(employeeBandDto.BandCode, StringComparison.OrdinalIgnoreCase));
                if (isNameDuplicate)
                    throw new ArgumentException("Employee band name already exists.");
                if (isCodeDuplicate)
                    throw new ArgumentException("Employee band code already exists.");

                employeeBandDto.IsActive = true;
                var created = await _repository.CreateEmployeeBandAsync(employeeBandDto);
                AppLogger.Info($"Employee band created: {created.BandName} (ID: {created.BandId})");
                return created;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CreateEmployeeBandAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeBandAsync(int employeeBandId, int deletedBy)
        {
            AppLogger.Info($"DeleteEmployeeBandAsync started for BandId: {employeeBandId}");
            try
            {
                if (employeeBandId <= 0)
                    throw new ArgumentException("Employee band ID must be provided.", nameof(employeeBandId));

                // Check if employee band exists
                var existingBand = await _repository.GetEmployeeBandAsync(employeeBandId) ?? throw new KeyNotFoundException("Employee band not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only delete employee bands for their own company
                    // If CompanyId is null, it means it's a global employee band
                    if (!existingBand.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot delete global employee band.");
                    // If CompanyId is provided, validate it matches user's company
                    if (existingBand.CompanyId.HasValue && existingBand.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot delete employee band for another company.");
                }

                bool isInUse = await _repository.IsEmployeeBandInUseAsync(employeeBandId);
                if (isInUse)
                    throw new InvalidOperationException("Cannot delete employee band that is currently in use.");

                var result = await _repository.DeleteEmployeeBandAsync(employeeBandId, deletedBy);
                AppLogger.Info($"Employee band deleted: {employeeBandId}, Success: {result}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in DeleteEmployeeBandAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeBandDto>> GetAllEmployeeBandsAsync()
        {
            AppLogger.Info($"GetAllEmployeeBandsAsync started");
            try
            {
                var all = await _repository.GetAllEmployeeBandsAsync();
                var result = all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
                AppLogger.Info($"GetAllEmployeeBandsAsync completed. Count: {result.Count()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetAllEmployeeBandsAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<EmployeeBandDto> GetEmployeeBandAsync(long? employeeBandId = null)
        {
            AppLogger.Info($"GetEmployeeBandAsync started for BandId: {employeeBandId}");
            try
            {
                if (!employeeBandId.HasValue || employeeBandId <= 0)
                    throw new ArgumentException("Valid employee band ID must be provided.", nameof(employeeBandId));
                var band = await _repository.GetEmployeeBandAsync(employeeBandId);
                AppLogger.Info($"GetEmployeeBandAsync completed for BandId: {employeeBandId}");
                return band;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetEmployeeBandAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<EmployeeBandDto> UpdateEmployeeBandAsync(EmployeeBandDto employeeBandDto)
        {
            AppLogger.Info($"UpdateEmployeeBandAsync started for BandId: {employeeBandDto?.BandId}");
            try
            {
                ArgumentNullException.ThrowIfNull(employeeBandDto);
                if (string.IsNullOrWhiteSpace(employeeBandDto.BandName))
                    throw new ArgumentException("Employee band name cannot be empty or whitespace.", nameof(employeeBandDto));
                if (string.IsNullOrWhiteSpace(employeeBandDto.BandCode))
                    throw new ArgumentException("Employee band code cannot be empty or whitespace.", nameof(employeeBandDto));

                // Check if employee band exists
                var existingBand = await _repository.GetEmployeeBandAsync((int)employeeBandDto.BandId);
                if (existingBand == null)
                    throw new KeyNotFoundException("Employee band not found.");

                var userCompanyId = _user.CompanyId();
                if (!_user.IsSuperAdmin())
                {
                    // Non-SuperAdmin users can only update employee bands for their own company
                    // If CompanyId is null, it means it's a global employee band
                    if (!employeeBandDto.CompanyId.HasValue)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot update global employee band.");
                    // If CompanyId is provided, validate it matches user's company
                    if (employeeBandDto.CompanyId.HasValue && employeeBandDto.CompanyId.Value != userCompanyId)
                        throw new UnauthorizedAccessException("Permission Denied. Cannot update employee band for another company.");

                    // Ensure CompanyId is set to user's company
                    employeeBandDto.CompanyId = userCompanyId;
                }

                var companyExists = await _companyService.GetCompanies(employeeBandDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");
                var company = companyExists.Items.FirstOrDefault(c => c.CompanyId == employeeBandDto.CompanyId) ?? null;
                if (company == null)
                    throw new KeyNotFoundException("The specified company does not exist.");

                var allBandsCompany = await GetByCompanyIdAsync(company.CompanyId);
                bool isNameDuplicate = !string.Equals(existingBand.BandName, employeeBandDto.BandName, StringComparison.OrdinalIgnoreCase) &&
                    allBandsCompany.Any(x => x.BandId != employeeBandDto.BandId && x.BandName.Equals(employeeBandDto.BandName, StringComparison.OrdinalIgnoreCase));
                bool isCodeDuplicate = !string.Equals(existingBand.BandCode, employeeBandDto.BandCode, StringComparison.OrdinalIgnoreCase) &&
                    allBandsCompany.Any(x => x.BandId != employeeBandDto.BandId && x.BandCode.Equals(employeeBandDto.BandCode, StringComparison.OrdinalIgnoreCase));
                if (isNameDuplicate)
                    throw new ArgumentException("Employee band name already exists.");
                if (isCodeDuplicate)
                    throw new ArgumentException("Employee band code already exists.");

                var updated = await _repository.UpdateEmployeeBandAsync(employeeBandDto);
                AppLogger.Info($"Employee band updated: {updated.BandName} (ID: {updated.BandId})");
                return updated;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in UpdateEmployeeBandAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeBandDto>> GetByCompanyIdAsync(Guid companyId)
        {
            AppLogger.Info($"GetByCompanyIdAsync started for CompanyId: {companyId}");
            try
            {
                var all = await _repository.GetAllEmployeeBandsAsync();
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
